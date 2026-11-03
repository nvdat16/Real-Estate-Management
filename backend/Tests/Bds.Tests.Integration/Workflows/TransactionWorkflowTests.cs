using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace Bds.Tests.Integration.Workflows;

public sealed class TransactionWorkflowTests
{
    [WorkflowFact]
    public async Task Kyc_is_private_encrypted_and_demo_outcomes_are_distinct()
    {
        await using var host = await WorkflowTestHost.StartAsync();
        var (customer,_) = await host.CustomerAsync();
        var (other,_) = await host.CustomerAsync();
        var (agent,_) = await host.AgentAsync();
        var kyc = await host.SubmitKycAsync(customer);
        var id = kyc.GetProperty("id").GetGuid();
        Assert.True(kyc.GetProperty("isDemo").GetBoolean());
        Assert.Equal(HttpStatusCode.NotFound,(await other.GetAsync($"/api/v1/kyc/{id}/document")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound,(await agent.GetAsync($"/api/v1/kyc/{id}/document")).StatusCode);
        var download = await customer.GetByteArrayAsync($"/api/v1/kyc/{id}/document");
        Assert.Equal(WorkflowTestHost.Png, download);
        Assert.False(await host.ScalarAsync<bool>("SELECT encrypted_identity LIKE '%012345678123%' FROM realestate.kyc_verifications LIMIT 1"));
        await host.DrainAsync();
        var result = await WorkflowTestHost.JsonAsync(await customer.GetAsync($"/api/v1/kyc/{id}"));
        Assert.Equal("Approved",result.GetProperty("status").GetString());
        var (rejected,_) = await host.CustomerAsync();
        var failed = await host.SubmitKycAsync(rejected,"012345678000");
        var (errored,_) = await host.CustomerAsync();
        var error = await host.SubmitKycAsync(errored,"012345678999");
        await host.DrainAsync();
        Assert.Equal("Rejected",(await WorkflowTestHost.JsonAsync(await rejected.GetAsync($"/api/v1/kyc/{failed.GetProperty("id")}"))).GetProperty("status").GetString());
        Assert.Equal("Error",(await WorkflowTestHost.JsonAsync(await errored.GetAsync($"/api/v1/kyc/{error.GetProperty("id")}"))).GetProperty("status").GetString());
    }

    [WorkflowFact]
    public async Task Two_signatures_complete_sale_and_finance_pdf_is_private()
    {
        await using var host = await WorkflowTestHost.StartAsync();
        var (customer,customerId) = await host.CustomerAsync();
        var (other,_) = await host.CustomerAsync();
        var (agent,agentId) = await host.AgentAsync();
        var listing = await host.ListingAsync(agentId);
        await host.SubmitKycAsync(customer); await host.DrainAsync();
        var contract = await host.ContractAsync(agent,listing.ListingId,customerId);
        var id = contract.GetProperty("id").GetGuid();
        var sent = await WorkflowTestHost.JsonAsync(await agent.PostAsJsonAsync($"/api/v1/contracts/{id}/send",new { version = 1 }));
        var version = sent.GetProperty("version").GetInt32();
        var customerOtp = await host.OtpAsync(customer,id,version);
        var first = await WorkflowTestHost.JsonAsync(await customer.PostAsJsonAsync($"/api/v1/contracts/{id}/sign",new { version, otp = customerOtp }));
        Assert.Equal("PendingSigning",first.GetProperty("status").GetString());
        var adminOtp = await host.OtpAsync(host.Admin,id,version);
        var signed = await WorkflowTestHost.JsonAsync(await host.Admin.PostAsJsonAsync($"/api/v1/contracts/{id}/sign",new { version, otp = adminOtp }));
        Assert.Equal("Signed",signed.GetProperty("status").GetString());
        Assert.Equal("Sold",await host.ScalarAsync<string>($"SELECT status FROM realestate.properties WHERE id='{listing.PropertyId}'"));
        Assert.Equal("Closed",await host.ScalarAsync<string>($"SELECT status FROM realestate.listings WHERE id='{listing.ListingId}'"));
        Assert.Equal(1,await host.ScalarAsync<int>($"SELECT count(*)::int FROM realestate.commissions WHERE contract_id='{id}'"));
        Assert.Equal(25000000m,await host.ScalarAsync<decimal>($"SELECT amount FROM realestate.commissions WHERE contract_id='{id}'"));
        await host.DrainAsync();
        var pdf = await customer.GetByteArrayAsync($"/api/v1/contracts/{id}/pdf");
        Assert.Equal("%PDF",System.Text.Encoding.ASCII.GetString(pdf,0,4));
        Assert.Equal(HttpStatusCode.NotFound,(await other.GetAsync($"/api/v1/contracts/{id}/pdf")).StatusCode);
        SaveQa("sale-contract.pdf",pdf);
        Assert.Equal(HttpStatusCode.UnprocessableEntity,(await agent.PostAsJsonAsync($"/api/v1/contracts/{id}/cancel",new { version,reason="Không được hủy" })).StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity,(await customer.PostAsJsonAsync($"/api/v1/contracts/{id}/sign",new { version,otp=customerOtp })).StatusCode);
        var commissions = await WorkflowTestHost.JsonAsync(await agent.GetAsync("/api/v1/commissions"));
        var commission = commissions.GetProperty("items")[0];
        var commissionId = commission.GetProperty("id").GetGuid();
        Assert.Equal(HttpStatusCode.Forbidden,(await agent.PostAsJsonAsync($"/api/v1/commissions/{commissionId}/approve",new {version=1})).StatusCode);
        await WorkflowTestHost.JsonAsync(await host.Admin.PostAsJsonAsync($"/api/v1/commissions/{commissionId}/approve",new {version=1}));
        await WorkflowTestHost.JsonAsync(await host.Admin.PostAsJsonAsync($"/api/v1/commissions/{commissionId}/pay",new {version=2,reference="BANK-COMMISSION-001"}));
        var invoice = await WorkflowTestHost.JsonAsync(await host.Admin.PostAsJsonAsync("/api/v1/invoices",new { contractId=id,code="INV-001",amount=500000000,description="Thanh toán đợt 1" }));
        var invoiceId = invoice.GetProperty("id").GetGuid();
        await WorkflowTestHost.JsonAsync(await host.Admin.PostAsJsonAsync($"/api/v1/invoices/{invoiceId}/issue",new {version=1}));
        Assert.Equal(HttpStatusCode.UnprocessableEntity,(await host.Admin.PutAsJsonAsync($"/api/v1/invoices/{invoiceId}",new {version=2,amount=100000000,description="Không được sửa"})).StatusCode);
        await WorkflowTestHost.JsonAsync(await host.Admin.PostAsJsonAsync($"/api/v1/invoices/{invoiceId}/pay",new {version=2,reference="BANK-INVOICE-001"}));
        await host.DrainAsync();
        var invoicePdf = await customer.GetByteArrayAsync($"/api/v1/invoices/{invoiceId}/pdf");
        SaveQa("invoice.pdf",invoicePdf);
        Assert.Equal(HttpStatusCode.NotFound,(await other.GetAsync($"/api/v1/invoices/{invoiceId}/pdf")).StatusCode);
        Assert.Equal("Paid",await host.ScalarAsync<string>($"SELECT status FROM realestate.commissions WHERE id='{commissionId}'"));
        Assert.Equal(1,await host.ScalarAsync<int>($"SELECT count(*)::int FROM realestate.commissions WHERE contract_id='{id}'"));
    }

    [WorkflowFact]
    public async Task Only_one_concurrent_send_reserves_a_property_and_cancel_releases_it()
    {
        await using var host = await WorkflowTestHost.StartAsync();
        var (customer,customerId) = await host.CustomerAsync(); var (agent,agentId) = await host.AgentAsync();
        var listing = await host.ListingAsync(agentId);
        var draft = await host.ContractAsync(agent,listing.ListingId,customerId);
        var firstId = draft.GetProperty("id").GetGuid();
        Assert.Equal(HttpStatusCode.UnprocessableEntity,(await agent.PostAsJsonAsync($"/api/v1/contracts/{firstId}/send",new {version=1})).StatusCode);
        await host.SubmitKycAsync(customer); await host.DrainAsync();
        var other = await host.ContractAsync(agent,listing.ListingId,customerId);
        var secondId = other.GetProperty("id").GetGuid();
        var responses = await Task.WhenAll(
            agent.PostAsJsonAsync($"/api/v1/contracts/{firstId}/send",new {version=1}),
            agent.PostAsJsonAsync($"/api/v1/contracts/{secondId}/send",new {version=1}));
        Assert.Equal(1,responses.Count(x => x.IsSuccessStatusCode));
        Assert.Equal(1,responses.Count(x => x.StatusCode==HttpStatusCode.Conflict));
        var active = responses[0].IsSuccessStatusCode ? firstId : secondId;
        await WorkflowTestHost.JsonAsync(await agent.PostAsJsonAsync($"/api/v1/contracts/{active}/cancel",new {version=2,reason="Khách chưa tiếp tục"}));
        Assert.Equal("Available",await host.ScalarAsync<string>($"SELECT status FROM realestate.properties WHERE id='{listing.PropertyId}'"));
        Assert.Equal(0,await host.ScalarAsync<int>("SELECT count(*)::int FROM realestate.commissions"));
    }

    [WorkflowFact]
    public async Task Otp_attempt_limit_resend_and_expiry_are_enforced()
    {
        await using var host = await WorkflowTestHost.StartAsync();
        var (customer,customerId) = await host.CustomerAsync(); var (agent,agentId) = await host.AgentAsync();
        var listing = await host.ListingAsync(agentId);
        await host.SubmitKycAsync(customer); await host.DrainAsync();
        var contract=await host.ContractAsync(agent,listing.ListingId,customerId); var id=contract.GetProperty("id").GetGuid();
        await WorkflowTestHost.JsonAsync(await agent.PostAsJsonAsync($"/api/v1/contracts/{id}/send",new {version=1}));
        var otp=await host.OtpAsync(customer,id,2);
        Assert.Equal(HttpStatusCode.UnprocessableEntity,(await customer.PostAsJsonAsync($"/api/v1/contracts/{id}/otp",new {version=2})).StatusCode);
        var wrong = otp=="000000" ? "000001" : "000000";
        for(var i=0;i<5;i++)
            Assert.Equal(HttpStatusCode.UnprocessableEntity,(await customer.PostAsJsonAsync($"/api/v1/contracts/{id}/sign",new {version=2,otp=wrong})).StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity,(await customer.PostAsJsonAsync($"/api/v1/contracts/{id}/sign",new {version=2,otp})).StatusCode);
        Assert.Equal(5,await host.ScalarAsync<int>("SELECT attempts FROM realestate.contract_otps LIMIT 1"));
        Assert.Equal(0,await host.ScalarAsync<int>("SELECT count(*)::int FROM realestate.contract_signatures"));
        var adminOtp = await host.OtpAsync(host.Admin,id,2);
        await host.ExecuteAsync($"UPDATE realestate.contract_otps SET expires_at=now()-interval '1 second' WHERE contract_id='{id}'");
        Assert.Equal(HttpStatusCode.UnprocessableEntity,(await host.Admin.PostAsJsonAsync($"/api/v1/contracts/{id}/sign",new {version=2,otp=adminOtp})).StatusCode);
        Assert.Equal(HttpStatusCode.Conflict,(await customer.PostAsJsonAsync($"/api/v1/contracts/{id}/sign",new {version=1,otp})).StatusCode);
    }

    [WorkflowFact]
    public async Task Rent_uses_monthly_price_and_months_for_commission()
    {
        await using var host = await WorkflowTestHost.StartAsync();
        var (customer,customerId) = await host.CustomerAsync(); var (agent,agentId) = await host.AgentAsync();
        var listing = await host.ListingAsync(agentId,"Rent");
        await host.SubmitKycAsync(customer); await host.DrainAsync();
        var contract=await host.ContractAsync(agent,listing.ListingId,customerId,true); var id=contract.GetProperty("id").GetGuid();
        await WorkflowTestHost.JsonAsync(await agent.PostAsJsonAsync($"/api/v1/contracts/{id}/send",new {version=1}));
        var otp=await host.OtpAsync(customer,id,2);
        await WorkflowTestHost.JsonAsync(await customer.PostAsJsonAsync($"/api/v1/contracts/{id}/sign",new {version=2,otp}));
        otp=await host.OtpAsync(host.Admin,id,2);
        await WorkflowTestHost.JsonAsync(await host.Admin.PostAsJsonAsync($"/api/v1/contracts/{id}/sign",new {version=2,otp}));
        await host.DrainAsync();
        Assert.Equal("Rented",await host.ScalarAsync<string>($"SELECT status FROM realestate.properties WHERE id='{listing.PropertyId}'"));
        Assert.Equal(120000000m,await host.ScalarAsync<decimal>($"SELECT transaction_value FROM realestate.commissions WHERE contract_id='{id}'"));
        Assert.Equal(3000000m,await host.ScalarAsync<decimal>($"SELECT amount FROM realestate.commissions WHERE contract_id='{id}'"));
        SaveQa("rent-contract.pdf",await customer.GetByteArrayAsync($"/api/v1/contracts/{id}/pdf"));
        Assert.Equal(HttpStatusCode.Forbidden,(await agent.PostAsJsonAsync($"/api/v1/contracts/{id}/release-rental",new {version=2})).StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity,(await host.Admin.PostAsJsonAsync($"/api/v1/contracts/{id}/release-rental",new {version=2})).StatusCode);
        await host.ExecuteAsync($"UPDATE realestate.contracts SET start_date=now()-interval '13 months' WHERE id='{id}'");
        var released=await WorkflowTestHost.JsonAsync(await host.Admin.PostAsJsonAsync($"/api/v1/contracts/{id}/release-rental",new {version=2}));
        Assert.Equal("Signed",released.GetProperty("status").GetString());
        Assert.NotEqual(JsonValueKind.Null,released.GetProperty("rentalReleasedAt").ValueKind);
        Assert.Equal("Available",await host.ScalarAsync<string>($"SELECT status FROM realestate.properties WHERE id='{listing.PropertyId}'"));
    }


    [WorkflowFact]
    public async Task Finance_failure_rolls_back_second_signature_and_all_finalization_changes()
    {
        await using var host = await WorkflowTestHost.StartAsync();
        var (customer,customerId)=await host.CustomerAsync(); var (agent,agentId)=await host.AgentAsync();
        var listing=await host.ListingAsync(agentId);
        await host.SubmitKycAsync(customer); await host.DrainAsync();
        var draft=await host.ContractAsync(agent,listing.ListingId,customerId); var id=draft.GetProperty("id").GetGuid();
        await WorkflowTestHost.JsonAsync(await agent.PostAsJsonAsync($"/api/v1/contracts/{id}/send",new {version=1}));
        var otp=await host.OtpAsync(customer,id,2);
        await WorkflowTestHost.JsonAsync(await customer.PostAsJsonAsync($"/api/v1/contracts/{id}/sign",new {version=2,otp}));
        otp=await host.OtpAsync(host.Admin,id,2);
        await host.ExecuteAsync("""
            CREATE FUNCTION realestate.test_fail_commission() RETURNS trigger LANGUAGE plpgsql AS $$
            BEGIN RAISE EXCEPTION 'Simulated storage failure'; END; $$;
            CREATE TRIGGER test_fail_commission BEFORE INSERT ON realestate.commissions FOR EACH ROW EXECUTE FUNCTION realestate.test_fail_commission();
            """);
        Assert.Equal(HttpStatusCode.InternalServerError,(await host.Admin.PostAsJsonAsync($"/api/v1/contracts/{id}/sign",new {version=2,otp})).StatusCode);
        Assert.Equal("Reserved",await host.ScalarAsync<string>($"SELECT status FROM realestate.properties WHERE id='{listing.PropertyId}'"));
        Assert.Equal("Approved",await host.ScalarAsync<string>($"SELECT status FROM realestate.listings WHERE id='{listing.ListingId}'"));
        Assert.Equal("PendingSigning",await host.ScalarAsync<string>($"SELECT status FROM realestate.contracts WHERE id='{id}'"));
        Assert.Equal(1,await host.ScalarAsync<int>("SELECT count(*)::int FROM realestate.contract_signatures"));
        Assert.Equal(0,await host.ScalarAsync<int>("SELECT count(*)::int FROM realestate.commissions"));
        await host.ExecuteAsync("DROP TRIGGER test_fail_commission ON realestate.commissions; DROP FUNCTION realestate.test_fail_commission();");
        var signed=await WorkflowTestHost.JsonAsync(await host.Admin.PostAsJsonAsync($"/api/v1/contracts/{id}/sign",new {version=2,otp}));
        Assert.Equal("Signed",signed.GetProperty("status").GetString());
        Assert.Equal(1,await host.ScalarAsync<int>("SELECT count(*)::int FROM realestate.commissions"));
    }

    [WorkflowFact]
    public async Task Kyc_callback_is_authenticated_idempotent_and_latest_pending_kyc_blocks_signing()
    {
        await using var host=await WorkflowTestHost.StartAsync();
        var (customer,customerId)=await host.CustomerAsync(); var (agent,agentId)=await host.AgentAsync();
        var listing=await host.ListingAsync(agentId);
        var kyc=await host.SubmitKycAsync(customer); var kycId=kyc.GetProperty("id").GetGuid();
        var timestamp=DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        using var callbackClient=host.CreateClient();
        async Task<HttpResponseMessage> Callback(string signature)
        {
            using var request=new HttpRequestMessage(HttpMethod.Post,"/api/v1/kyc/callback");
            request.Headers.Add("X-Kyc-Signature",signature);
            request.Content=JsonContent.Create(new {id=kycId,timestamp,status="Approved",reason="Demo callback"});
            return await callbackClient.SendAsync(request);
        }
        Assert.Equal(HttpStatusCode.Unauthorized,(await Callback("00")).StatusCode);
        var canonical=$"{kycId:N}|{timestamp}|Approved|Demo callback";
        var signature=Convert.ToHexStringLower(System.Security.Cryptography.HMACSHA256.HashData(
            System.Text.Encoding.UTF8.GetBytes("test-only-kyc-callback-key-0123456789"),System.Text.Encoding.UTF8.GetBytes(canonical)));
        Assert.Equal(HttpStatusCode.NoContent,(await Callback(signature)).StatusCode);
        Assert.Equal(HttpStatusCode.NoContent,(await Callback(signature)).StatusCode);
        var draft=await host.ContractAsync(agent,listing.ListingId,customerId); var id=draft.GetProperty("id").GetGuid();
        await WorkflowTestHost.JsonAsync(await agent.PostAsJsonAsync($"/api/v1/contracts/{id}/send",new {version=1}));
        await host.ExecuteAsync($"UPDATE realestate.kyc_verifications SET created_at=now()-interval '2 minutes' WHERE id='{kycId}'");
        await host.SubmitKycAsync(customer,"012345678000");
        Assert.Equal(HttpStatusCode.UnprocessableEntity,(await customer.PostAsJsonAsync($"/api/v1/contracts/{id}/otp",new {version=2})).StatusCode);
        await host.DrainAsync();
        Assert.Equal(HttpStatusCode.UnprocessableEntity,(await customer.PostAsJsonAsync($"/api/v1/contracts/{id}/otp",new {version=2})).StatusCode);
    }

    [WorkflowFact]
    public async Task Failed_delivery_has_three_retries_and_can_be_manually_recovered()
    {
        await using var host=await WorkflowTestHost.StartAsync();
        var (customer,_)=await host.CustomerAsync();
        await host.SubmitKycAsync(customer);
        using var scope=Microsoft.Extensions.DependencyInjection.ServiceProviderServiceExtensions.CreateScope(host.Services);
        var repository=Microsoft.Extensions.DependencyInjection.ServiceProviderServiceExtensions.GetRequiredService<Bds.Infrastructure.RealEstate.Interfaces.IWorkflowDocumentRepository>(scope.ServiceProvider);
        var worker=Microsoft.Extensions.DependencyInjection.ServiceProviderServiceExtensions.GetRequiredService<Bds.Service.RealEstate.BackgroundJobs.ProcessWorkflowJob>(scope.ServiceProvider);
        var verification=(await repository.PendingAsync(default)).Single(x => x.Kind=="Kyc");
        Assert.True(await repository.ClaimAsync(verification.Id,default));
        await worker.ExecuteAsync(verification.Id,default);
        var resultJob=(await repository.PendingAsync(default)).Single(x => x.Kind=="KycResult");
        host.FailEmail=true;
        for(var attempt=0;attempt<4;attempt++)
        {
            Assert.True(await repository.ClaimAsync(resultJob.Id,default));
            await Assert.ThrowsAsync<InvalidOperationException>(() => worker.ExecuteAsync(resultJob.Id,default));
            await host.ExecuteAsync($"UPDATE realestate.workflow_jobs SET next_attempt_at=now()-interval '1 second' WHERE id='{resultJob.Id}'");
        }
        Assert.Equal("Failed",await host.ScalarAsync<string>($"SELECT status FROM realestate.workflow_jobs WHERE id='{resultJob.Id}'"));
        Assert.Equal(4,await host.ScalarAsync<int>($"SELECT attempts FROM realestate.workflow_jobs WHERE id='{resultJob.Id}'"));
        Assert.DoesNotContain(await repository.PendingAsync(default),x => x.Id==resultJob.Id);
        host.FailEmail=false;
        await worker.ExecuteAsync(resultJob.Id,default);
        Assert.Equal("Completed",await host.ScalarAsync<string>($"SELECT status FROM realestate.workflow_jobs WHERE id='{resultJob.Id}'"));
    }

    private static void SaveQa(string name,byte[] bytes)
    {
        var directory=Environment.GetEnvironmentVariable("BDS_PDF_QA_DIR");
        if(directory is null)return;
        Directory.CreateDirectory(directory);
        File.WriteAllBytes(Path.Combine(directory,name),bytes);
    }
}
