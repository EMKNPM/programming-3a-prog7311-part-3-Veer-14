namespace GLMS_App.DesignPatterns.Decorator
{
    public abstract class ContractDecorator : IContractComponent
    {
        protected IContractComponent _contract;

        public ContractDecorator(IContractComponent contract)
        {
            _contract = contract;
        }

        public virtual decimal GetCost()
        {
            return _contract.GetCost();
        }
    }

}
