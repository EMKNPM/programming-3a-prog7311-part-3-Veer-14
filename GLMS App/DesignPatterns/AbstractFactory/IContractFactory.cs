using GLMS_App.Models;

namespace GLMS_App.DesignPatterns.AbstractFactory
{
    public interface IContractFactory
    {
        Contract CreateContract();
    }
}
