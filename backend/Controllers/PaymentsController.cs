using System.Threading;
using System.Threading.Tasks;
using backend.Interfaces.Service;
using backend.Models.DTOs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace backend.Controllers
{
    [ApiController]
    public class PaymentsController : ControllerBase
    {
        private readonly IPaymentService _paymentService;

        public PaymentsController(IPaymentService paymentService)
        {
            _paymentService = paymentService;
        }

        [HttpPost("students/{studentId:long}/payments")]
        [ProducesResponseType(typeof(StudentPaymentDto), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status422UnprocessableEntity)]
        public async Task<IActionResult> CollectPayment(
            long studentId,
            [FromBody] CollectPaymentRequest request,
            [FromHeader(Name = "Idempotency-Key")] string? idempotencyKey,
            CancellationToken cancellationToken)
        {
            var result = await _paymentService.CollectPaymentAsync(studentId, request, idempotencyKey, cancellationToken);
            if (result.CachedBodyJson is not null)
            {
                return new ContentResult
                {
                    StatusCode = result.StatusCode,
                    Content = result.CachedBodyJson,
                    ContentType = "application/json"
                };
            }

            return StatusCode(result.StatusCode, result.Payload);
        }

        [HttpPost("payments/{paymentId:long}/reversal")]
        [ProducesResponseType(typeof(PaymentReversalDto), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
        public async Task<IActionResult> ReversePayment(
            long paymentId,
            [FromBody] ReversePaymentRequest request,
            [FromHeader(Name = "Idempotency-Key")] string? idempotencyKey,
            CancellationToken cancellationToken)
        {
            var result = await _paymentService.ReversePaymentAsync(paymentId, request, idempotencyKey, cancellationToken);
            if (result.CachedBodyJson is not null)
            {
                return new ContentResult
                {
                    StatusCode = result.StatusCode,
                    Content = result.CachedBodyJson,
                    ContentType = "application/json"
                };
            }

            return StatusCode(result.StatusCode, result.Payload);
        }
    }
}
