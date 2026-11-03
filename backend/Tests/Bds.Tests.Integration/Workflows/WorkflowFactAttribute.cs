namespace Bds.Tests.Integration.Workflows;

public sealed class WorkflowFactAttribute : FactAttribute
{
    public WorkflowFactAttribute()
    {
        if (string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("BDS_TEST_CONNECTION")))
            Skip = "Cần BDS_TEST_CONNECTION trỏ tới PostgreSQL kiểm thử; mỗi test tạo database riêng.";
    }
}
