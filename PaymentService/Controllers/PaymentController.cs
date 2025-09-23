using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PaymentService.Common_Repository;
using PaymentService.DTO;
using PaymentService.Model;
using PaymentService.Return_Data;

namespace PaymentService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PaymentController : ControllerBase
    {
        private readonly CommonRepoInterface<Payment, PayamentDTO> orderinterface;
        public PaymentController(CommonRepoInterface<Payment, PayamentDTO> _orderinterface)
        {
            orderinterface = _orderinterface;
        }
        [HttpPost("InsertPayment")]
        public async Task<CommonReturn> InsertPayment(PayamentDTO userDTO)
        {
            var data = await orderinterface.AddPayment(userDTO);
            return data;
        }
        [HttpGet("AllPayment")]
        public async Task<CommonReturn> GetAllPayment()
        {
            var data = await orderinterface.GetAllPayement();
            return data;
        }
    }
}
