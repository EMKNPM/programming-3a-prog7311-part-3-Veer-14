namespace GLMS_API.DesignPatterns.Decorator
{
    public class BaseContract : IContractComponent
    {
        public decimal GetCost()
        {
            return 1000; 
        }
    }
}
