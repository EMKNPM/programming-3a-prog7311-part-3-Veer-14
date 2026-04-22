using GLMS_App.DesignPatterns.Decorator;

namespace GLMS_App.Services
{
    public class ContractPricingService
    {
        public decimal CalculateCost(bool insurance, bool express)
        {
            IContractComponent contract = new BaseContract();

            if (insurance)
                contract = new InsuranceDecorator(contract);

            if (express)
                contract = new ExpressDeliveryDecorator(contract);

            return contract.GetCost();
        }
    }
}