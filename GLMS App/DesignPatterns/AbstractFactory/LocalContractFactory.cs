using GLMS_App.Models;

namespace GLMS_App.DesignPatterns.AbstractFactory
{
    public class LocalContractFactory : IContractFactory
    {
        public Contract CreateContract()
        {
            return new Contract
            {
                Status = "Active",
                ServiceLevel = "Local"
            };
        }
    }

    public class InternationalContractFactory : IContractFactory
    {
        public Contract CreateContract()
        {
            return new Contract
            {
                Status = "Active",
                ServiceLevel = "International"
            };
        }
    }
}
