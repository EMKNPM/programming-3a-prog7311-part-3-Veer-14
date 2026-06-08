using GLMS_API.Data;
using GLMS_API.Models;
using GLMS_API.Services;
using System.Windows.Input;

namespace GLMS_API.DesignPatterns.Command
{
    public class CreateServiceRequestCommand : ICommand
    {
        private readonly GLMS_AppContext _context;
        private readonly ServiceRequest _request;
        private readonly CurrencyService _currencyService;

        public CreateServiceRequestCommand(GLMS_AppContext context,
            ServiceRequest request,
            CurrencyService currencyService)
        {
            _context = context;
            _request = request;
            _currencyService = currencyService;
        }

        public async Task Execute()
        {
            _request.CostZAR = await _currencyService
                .ConvertUsdToZar(_request.Cost.Value);

            _context.Add(_request);
            await _context.SaveChangesAsync();
        }
    }

}
