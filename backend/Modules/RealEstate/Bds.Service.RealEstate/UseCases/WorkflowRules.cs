using Bds.BuildingBlocks.Application.Exceptions;
using Bds.Infrastructure.RealEstate.Results;

namespace Bds.Service.RealEstate.UseCases;

public static class WorkflowRules
{
    public static void EnsureSuccess(WorkflowWriteResult result)
    {
        if (result == WorkflowWriteResult.Success) return;
        throw result switch
        {
            WorkflowWriteResult.NotFound => AppException.NotFound("Không tìm thấy bản ghi hoặc hồ sơ cần thiết."),
            WorkflowWriteResult.Forbidden => AppException.Forbidden("Bạn không có quyền thực hiện thao tác này."),
            WorkflowWriteResult.VersionConflict => AppException.Conflict("Dữ liệu đã thay đổi. Vui lòng tải lại trước khi thao tác."),
            WorkflowWriteResult.Conflict => AppException.Conflict("Bản ghi bị trùng hoặc căn hộ đang có giao dịch khác."),
            WorkflowWriteResult.KycRequired => AppException.BusinessRule("Khách hàng cần có hồ sơ KYC mới nhất đạt trước khi gửi ký hoặc ký hợp đồng."),
            WorkflowWriteResult.PropertyUnavailable => AppException.Conflict("Căn hộ hoặc tin đăng không còn sẵn sàng cho giao dịch."),
            WorkflowWriteResult.InvalidOtp => AppException.BusinessRule("Mã OTP không hợp lệ hoặc đã được sử dụng."),
            WorkflowWriteResult.ExpiredOtp => AppException.BusinessRule("Mã OTP đã hết hạn."),
            WorkflowWriteResult.TooManyAttempts => AppException.BusinessRule("Đã nhập sai OTP 5 lần. Vui lòng chờ mã hết hạn trước khi yêu cầu mã mới."),
            WorkflowWriteResult.RateLimited => AppException.BusinessRule("Vui lòng chờ ít nhất 60 giây trước khi gửi lại."),
            WorkflowWriteResult.InvalidInput => AppException.BusinessRule("Dữ liệu hoặc thao tác không hợp lệ."),
            _ => AppException.BusinessRule("Trạng thái hiện tại không cho phép thao tác này."),
        };
    }
}
