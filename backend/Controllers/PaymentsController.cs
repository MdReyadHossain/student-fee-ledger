using System.Threading;
using System.Threading.Tasks;
using backend.Helpers.Constants;
using backend.Helpers.Utils;
using backend.Interfaces.Service;
using backend.Models.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace backend.Controllers
{
    [ApiController]
    public class PaymentsController : Controller
    {
        private readonly IPaymentService _paymentService;

        public PaymentsController(IPaymentService paymentService)
        {
            _paymentService = paymentService;
        }

        [HttpPost("students/{studentId:long}/payments")]
        public async Task<IActionResult> CollectPayment(
            long studentId,
            [FromBody] CollectPaymentRequest request,
            [FromHeader(Name = "Idempotency-Key")] string? idempotencyKey,
            CancellationToken cancellationToken)
        {
            try
            {
                var paymentService = await _paymentService.CollectPaymentAsync(studentId, request, idempotencyKey, cancellationToken);
                if (paymentService.Success)
                {
                    return StatusCode(paymentService.StatusCode, ApiResponse<StudentPaymentDto>.SuccessResponse(paymentService.StatusCode, paymentService.Message, paymentService.Data));
                }
                return StatusCode(paymentService.StatusCode, ApiResponse<StudentPaymentDto>.FailureResponse(paymentService.StatusCode, paymentService.Message));
            }
            catch
            {
                return StatusCode(CoreConstant.RESPONSE_INTERNAL_ERROR, ApiResponse<StudentPaymentDto>.FailureResponse());
            }
        }

        [HttpPost("payments/{paymentId:long}/reversal")]
        public async Task<IActionResult> ReversePayment(
            long paymentId,
            [FromBody] ReversePaymentRequest request,
            [FromHeader(Name = "Idempotency-Key")] string? idempotencyKey,
            CancellationToken cancellationToken)
        {
            try
            {
                var paymentService = await _paymentService.ReversePaymentAsync(paymentId, request, idempotencyKey, cancellationToken);
                if (paymentService.Success)
                {
                    return StatusCode(paymentService.StatusCode, ApiResponse<PaymentReversalDto>.SuccessResponse(paymentService.StatusCode, paymentService.Message, paymentService.Data));
                }
                return StatusCode(paymentService.StatusCode, ApiResponse<PaymentReversalDto>.FailureResponse(paymentService.StatusCode, paymentService.Message));
            }
            catch
            {
                return StatusCode(CoreConstant.RESPONSE_INTERNAL_ERROR, ApiResponse<PaymentReversalDto>.FailureResponse());
            }
        }
    }
}
