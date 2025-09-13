using PaymentService.Return_Data;

namespace PaymentService.Common_Repository
{
    public interface CommonRepoInterface<Tentity, TDTO>
    {
        Task<CommonReturn> AddPayment(TDTO dto);
        Task<CommonReturn> GetAllPayement();
    }
 
}
