using AutoMapper;
using Microsoft.EntityFrameworkCore;
using PaymentService.Database_Context;
using PaymentService.Return_Data;

namespace PaymentService.Common_Repository
{
    public class CommonRepoImplementation<Tentity, TDTO> : CommonRepoInterface<Tentity, TDTO>
        where Tentity : class
        where TDTO : class
    {
        private readonly DatabaseContext context;
        private readonly IMapper mapper;
        private readonly DbSet<Tentity> entities;

        public CommonRepoImplementation(DatabaseContext _context, IMapper _mapper)
        {
            context = _context;
            mapper = _mapper;
            entities = context.Set<Tentity>();
        }

        // ✅ Marked as async
        public async Task<CommonReturn> AddPayment(TDTO dto)
        {
            try
            {
                if (dto == null)
                {
                    return new CommonReturn
                    {
                        errormessage = "Data cannot be empty",
                        result = false
                    };
                }

                var data = mapper.Map<Tentity>(dto);
                await entities.AddAsync(data);
                await context.SaveChangesAsync();

                return new CommonReturn
                {
                    Data = data,
                    result = true
                };
            }
            catch (Exception ex)
            {
                return new CommonReturn
                {
                    errormessage = ex.Message,
                    result = false
                };
            }
        }

        public async Task<CommonReturn> GetAllPayement()
        {
            try
            {
                var data = await entities.ToListAsync();
                var returndata = mapper.Map<List<TDTO>>(data);

                return new CommonReturn
                {
                    result = true,
                    Data = returndata
                };
            }
            catch (Exception ex)
            {
                return new CommonReturn
                {
                    errormessage = ex.Message,
                    result = false
                };
            }
        }
    }
}
