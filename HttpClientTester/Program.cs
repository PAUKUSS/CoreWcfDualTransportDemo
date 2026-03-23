using Contracts;
using System.ServiceModel;

BasicHttpBinding binding = new BasicHttpBinding();
EndpointAddress address = new EndpointAddress("http://localhost:8080/CalculatorService/basic");

ChannelFactory<ICalculatorService> factory = new ChannelFactory<ICalculatorService>(binding, address);
ICalculatorService? client = null;

try
{
    client = factory.CreateChannel();

    Console.WriteLine("HTTP client connected.");
    Console.WriteLine($"10 + 20 = {client.Add(10, 20)}");
    Console.WriteLine(client.Echo("Привет по HTTP"));

    ((IClientChannel)client).Close();
    factory.Close();
}
catch (Exception ex)
{
    Console.WriteLine("Ошибка HTTP-клиента:");
    Console.WriteLine(ex.Message);

    if (client is IClientChannel channel)
        channel.Abort();

    factory.Abort();
}

Console.WriteLine("Нажмите любую клавишу для выхода...");
Console.ReadKey();