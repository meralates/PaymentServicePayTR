using Microsoft.AspNetCore.Mvc;
using PaytrPaymentClient;
using PaytrPaymentClient0.Models;

namespace PackageCheck.Controller;

[ApiController]
[Route("api/[controller]")]
public class PaytrPaymentController : ControllerBase
{
    private readonly PaymentPaytrService _paymentService;

    public PaytrPaymentController(PaymentPaytrService paymentService)
    {
        _paymentService = paymentService;
    }
    [HttpPost("payment")]
    public async Task<IActionResult> ProcessPayment([FromBody] PaytrPaymentRequest request)
    {
        if (request == null)
            return BadRequest("Geçersiz ödeme isteği.");

           
        var paymentResult = await _paymentService.ProcessPaymentAsync(request);

        if (paymentResult.Result == "error")
            return BadRequest(paymentResult);

        return Ok(paymentResult);
    }
}