using GLMS_API.Models;

namespace GLMS_API.DesignPatterns.AbstractFactory
{
    public interface IContractFactory
    {
        Contract CreateContract();
    }
}
