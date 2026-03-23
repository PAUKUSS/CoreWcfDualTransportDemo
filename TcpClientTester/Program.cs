using Contracts;
using System.ServiceModel;

NetTcpBinding binding = new NetTcpBinding(SecurityMode.None);
EndpointAddress address = new EndpointAddress("net.tcp://localhost:8090/CalculatorService/nettcp");

ChannelFactory<ICalculatorService> factory = new ChannelFactory<ICalculatorService>(binding, address);
ICalculatorService? client = null;

try
{
    client = factory.CreateChannel();

    Console.WriteLine("TCP client connected.");
    Console.WriteLine($"7 + 8 = {client.Add(7, 8)}");
    Console.WriteLine(client.Echo("Привет по TCP"));

    ((IClientChannel)client).Close();
    factory.Close();
}
catch (Exception ex)
{
    Console.WriteLine("Ошибка TCP-клиента:");
    Console.WriteLine(ex.Message);

    if (client is IClientChannel channel)
        channel.Abort();

    factory.Abort();
}

Console.WriteLine("Нажмите любую клавишу для выхода...");
Console.ReadKey();