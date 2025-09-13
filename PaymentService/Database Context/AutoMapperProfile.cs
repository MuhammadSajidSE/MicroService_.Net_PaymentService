using AutoMapper;
using PaymentService.DTO;
using PaymentService.Model;

namespace PaymentService.Database_Context
{
    public class AutoMapperProfile:Profile
    {
        public AutoMapperProfile()
        {
            CreateMap<Payment, PayamentDTO>().ReverseMap();
        }
    }
}
