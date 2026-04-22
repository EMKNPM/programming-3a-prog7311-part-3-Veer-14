namespace GLMS_App.DesignPatterns.Decorator
{
    public class InsuranceDecorator : ContractDecorator
    {
        public InsuranceDecorator(IContractComponent contract)
            : base(contract) { }

        public override decimal GetCost()
        {
            return base.GetCost() + 200;
        }
    }

    public class ExpressDeliveryDecorator : ContractDecorator
    {
        public ExpressDeliveryDecorator(IContractComponent contract)
            : base(contract) { }

        public override decimal GetCost()
        {
            return base.GetCost() + 500;
        }
    }
}
