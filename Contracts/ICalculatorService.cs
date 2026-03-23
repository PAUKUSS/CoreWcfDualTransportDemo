using System.ServiceModel;

namespace Contracts;

[ServiceContract]
public interface ICalculatorService
{
    [OperationContract]
    int Add(int a, int b);

    [OperationContract]
    string Echo(string text);
}