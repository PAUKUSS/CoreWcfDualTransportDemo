using CoreWCF;
using CoreWCF.Configuration;
using CoreWCF.Description;
using Contracts;
using CoreWcfService.Services;

var builder = WebApplication.CreateBuilder(args);

// HTTP
builder.WebHost.ConfigureKestrel(options =>
{
    options.ListenLocalhost(8080);
});

// TCP
builder.WebHost.UseNetTcp(options =>
{
    options.Listen("net.tcp://localhost:8090");
});

builder.Services.AddServiceModelServices();
builder.Services.AddServiceModelMetadata();
builder.Services.AddSingleton<IServiceBehavior, UseRequestHeadersForMetadataAddressBehavior>();

var app = builder.Build();

app.UseServiceModel(serviceBuilder =>
{
    serviceBuilder.AddService<CalculatorService>(serviceOptions =>
    {
        // ќ—“ј¬Ћя≈ћ только HTTP base address
        serviceOptions.BaseAddresses.Add(new Uri("http://localhost:8080/CalculatorService"));
    });

    // HTTP endpoint Ч относительный адрес
    serviceBuilder.AddServiceEndpoint<CalculatorService, ICalculatorService>(
        new BasicHttpBinding(),
        "/basic");

    // TCP endpoint Ч “ќЋ№ ќ абсолютный адрес
    serviceBuilder.AddServiceEndpoint<CalculatorService, ICalculatorService>(
        new NetTcpBinding(SecurityMode.None),
        new Uri("net.tcp://localhost:8090/CalculatorService/nettcp"));
});

var metadata = app.Services.GetRequiredService<ServiceMetadataBehavior>();
metadata.HttpGetEnabled = true;

app.MapGet("/", () => "CoreWCF service is running");

app.Run();