using MQTTnet;
using MQTTnet.Server;
using System.Collections.Concurrent;
using System.Text;

namespace MqttChat.Server;

public partial class Form1 : Form
{
    private MqttServer? _mqttServer;
    private readonly ConcurrentDictionary<string, ClientInfo> _connectedClients = new();

    public Form1()
    {
        InitializeComponent();
    }

    private async void BtnStartServer_Click(object? sender, EventArgs e)
    {
        try
        {
            var optionsBuilder = new MqttServerOptionsBuilder()
                .WithDefaultEndpoint()
                .WithDefaultEndpointPort(1883);

            _mqttServer = new MqttServerFactory().CreateMqttServer(optionsBuilder.Build());

            _mqttServer.ClientConnectedAsync += OnClientConnectedAsync;
            _mqttServer.ClientDisconnectedAsync += OnClientDisconnectedAsync;
            _mqttServer.InterceptingPublishAsync += OnInterceptingPublishAsync;

            await _mqttServer.StartAsync();

            UpdateUI(() =>
            {
                lblStatus.Text = "Status: Running on port 1883";
                btnStartServer.Enabled = false;
                btnStopServer.Enabled = true;
            });
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error starting server: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private async void BtnStopServer_Click(object? sender, EventArgs e)
    {
        try
        {
            if (_mqttServer != null)
            {
                await _mqttServer.StopAsync();
                _connectedClients.Clear();

                UpdateUI(() =>
                {
                    lblStatus.Text = "Status: Stopped";
                    btnStartServer.Enabled = true;
                    btnStopServer.Enabled = false;
                    listBoxConnectedUsers.Items.Clear();
                });
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error stopping server: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private Task OnClientConnectedAsync(ClientConnectedEventArgs e)
    {
        var clientInfo = new ClientInfo
        {
            ClientId = e.ClientId,
            ConnectedAt = DateTime.Now
        };

        _connectedClients[e.ClientId] = clientInfo;

        UpdateUI(() =>
        {
            UpdateClientList();
        });

        return Task.CompletedTask;
    }

    private Task OnClientDisconnectedAsync(ClientDisconnectedEventArgs e)
    {
        _connectedClients.TryRemove(e.ClientId, out _);

        UpdateUI(() =>
        {
            UpdateClientList();
        });

        return Task.CompletedTask;
    }

    private Task OnInterceptingPublishAsync(InterceptingPublishEventArgs e)
    {
        // Log messages if needed - could add message logging here if needed
        return Task.CompletedTask;
    }

    private void UpdateClientList()
    {
        listBoxConnectedUsers.Items.Clear();
        foreach (var client in _connectedClients.Values.OrderBy(c => c.ConnectedAt))
        {
            listBoxConnectedUsers.Items.Add($"{client.ClientId} - Connected at {client.ConnectedAt:HH:mm:ss}");
        }
    }

    private void UpdateUI(Action action)
    {
        if (InvokeRequired)
        {
            Invoke(action);
        }
        else
        {
            action();
        }
    }

    private async void Form1_FormClosing(object? sender, FormClosingEventArgs e)
    {
        if (_mqttServer != null)
        {
            await _mqttServer.StopAsync();
        }
    }

    private class ClientInfo
    {
        public string ClientId { get; set; } = string.Empty;
        public DateTime ConnectedAt { get; set; }
    }
}
