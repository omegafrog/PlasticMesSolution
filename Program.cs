using System.Net;
using PlasticMes.MitsubishiSimulator.Adapters.Memory;
using PlasticMes.MitsubishiSimulator.Adapters.Tcp;
using PlasticMes.MitsubishiSimulator.Application;
using PlasticMes.MitsubishiSimulator.Contracts;
using PlasticMes.MitsubishiSimulator.Hosting;

namespace PlasticMesSolution;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        var host = CreateSimulatorHost();
        Application.Run(new Form1(host));
    }

    private static IMitsubishiSimulatorHost CreateSimulatorHost()
    {
        var memoryStore = new InMemoryDeviceMemoryStore();
        var frameCodec = new Slmp3EFrameCodec();
        var requestHandler = new SlmpRequestHandler(memoryStore);
        var sessionStore = new ConnectionSessionStore();
        return new MitsubishiSimulatorHost(frameCodec, requestHandler, sessionStore);
    }

    public static SimulatorHostConfig CreateDefaultConfig() =>
        new(IPAddress.Loopback, 5000, 0x00, 0xFF, 0x03FF, 0x00, TimeSpan.FromSeconds(1));
}
