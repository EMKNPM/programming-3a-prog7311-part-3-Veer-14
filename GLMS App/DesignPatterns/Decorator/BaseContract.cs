namespace GLMS_App.DesignPatterns.Decorator
{
    public class BaseContract : IContractComponent
    {
        public decimal GetCost()
        {
            return 1000; 
        }
    }
}
