using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PaymentService.Service;

namespace PaymentService.Controllers
{
    [Route("api/Payment")]
    [ApiController]
    public class PaymenrOrderController : ControllerBase
    {
        private readonly OrderService _orderservice;

        public PaymenrOrderController(OrderService orderservice)
        {
            _orderservice = orderservice;
        }
        [HttpGet("CheckOrder")]
        public async Task<IActionResult> CheckUsers()
        {
            var users = await _orderservice.GetAllOrderFromGateway();
            return Ok(users);
        }
    }
}
