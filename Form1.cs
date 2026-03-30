using PlasticMes.MitsubishiSimulator.Application;
using PlasticMes.MitsubishiSimulator.Contracts;

namespace PlasticMesSolution;

public partial class Form1 : Form
{
    private readonly IMitsubishiSimulatorHost simulatorHost;

    public Form1(IMitsubishiSimulatorHost simulatorHost)
    {
        InitializeComponent();
        this.simulatorHost = simulatorHost;
        Shown += OnShown;
        FormClosed += OnFormClosed;
    }

    private async void OnShown(object? sender, EventArgs e)
    {
        try
        {
            await simulatorHost.StartAsync(Program.CreateDefaultConfig(), CancellationToken.None);
        }
        catch (Exception ex)
        {
            Text = $"Plastic MES Simulator - start failed: {ex.Message}";
            return;
        }

        UpdateTitle();
    }

    private async void OnFormClosed(object? sender, FormClosedEventArgs e)
    {
        try
        {
            await simulatorHost.StopAsync(CancellationToken.None);
        }
        catch
        {
        }
    }

    private void UpdateTitle()
    {
        var health = simulatorHost.GetHealth();
        Text = $"Plastic MES Simulator - {health.State} - Port {health.Port}";
    }
}
