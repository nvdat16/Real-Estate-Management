using Bds.Infrastructure.RealEstate.Interfaces;
using Hangfire;

namespace Bds.Service.RealEstate.BackgroundJobs;

public sealed class DispatchPendingJobsJob(IWorkflowDocumentRepository repository, IBackgroundJobClient jobs)
{
    [AutomaticRetry(Attempts = 3)]
    public async Task ExecuteAsync(CancellationToken ct)
    {
        foreach (var item in await repository.PendingAsync(ct))
        {
            if (!await repository.ClaimAsync(item.Id, ct)) continue;
            try { jobs.Enqueue<ProcessWorkflowJob>(job => job.ExecuteAsync(item.Id, CancellationToken.None)); }
            catch
            {
                await repository.CompleteAsync(item.Id, false, CancellationToken.None);
                throw;
            }
        }
    }
}
