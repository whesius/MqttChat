using MQTTnet;
using System.Drawing;
using System.Text;

namespace MqttChat.Client;

public partial class Form1 : Form
{
    private IMqttClient? _mqttClient;
    private string _username = string.Empty;

    public Form1()
    {
        InitializeComponent();

        // Set the icon for the notify icon (using a default icon for now)
        notifyIcon.Icon = SystemIcons.Application;
    }

    private async void BtnConnect_Click(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtUsername.Text))
        {
            MessageBox.Show("Please enter a username.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        _username = txtUsername.Text.Trim();

        try
        {
            _mqttClient = new MqttClientFactory().CreateMqttClient();

            var options = new MqttClientOptionsBuilder()
                .WithTcpServer(txtServerAddress.Text, 1883)
                .WithClientId(_username)
                .Build();

            _mqttClient.ApplicationMessageReceivedAsync += OnMessageReceivedAsync;

            await _mqttClient.ConnectAsync(options);

            // Subscribe to the chat topic
            var subscribeOptions = new MqttClientSubscribeOptionsBuilder()
                .WithTopicFilter("chat/messages")
                .Build();

            await _mqttClient.SubscribeAsync(subscribeOptions);

            UpdateUI(() =>
            {
                lblStatus.Text = "Status: Connected";
                btnConnect.Enabled = false;
                btnDisconnect.Enabled = true;
                txtUsername.Enabled = false;
                txtServerAddress.Enabled = false;
                txtMessage.Enabled = true;
                btnSend.Enabled = true;
            });

            AddMessage("System", "Connected to server");
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error connecting: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private async void BtnDisconnect_Click(object? sender, EventArgs e)
    {
        try
        {
            if (_mqttClient != null && _mqttClient.IsConnected)
            {
                await _mqttClient.DisconnectAsync();
            }

            UpdateUI(() =>
            {
                lblStatus.Text = "Status: Disconnected";
                btnConnect.Enabled = true;
                btnDisconnect.Enabled = false;
                txtUsername.Enabled = true;
                txtServerAddress.Enabled = true;
                txtMessage.Enabled = false;
                btnSend.Enabled = false;
            });

            AddMessage("System", "Disconnected from server");
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error disconnecting: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private async void BtnSend_Click(object? sender, EventArgs e)
    {
        await SendMessageAsync();
    }

    private async void TxtMessage_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter && !e.Shift)
        {
            e.SuppressKeyPress = true;
            await SendMessageAsync();
        }
    }

    private async Task SendMessageAsync()
    {
        if (string.IsNullOrWhiteSpace(txtMessage.Text) || _mqttClient == null || !_mqttClient.IsConnected)
            return;

        try
        {
            var message = $"{_username}: {txtMessage.Text}";
            var applicationMessage = new MqttApplicationMessageBuilder()
                .WithTopic("chat/messages")
                .WithPayload(message)
                .WithQualityOfServiceLevel(MQTTnet.Protocol.MqttQualityOfServiceLevel.AtLeastOnce)
                .Build();

            await _mqttClient.PublishAsync(applicationMessage);

            txtMessage.Clear();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error sending message: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private Task OnMessageReceivedAsync(MqttApplicationMessageReceivedEventArgs e)
    {
        var payload = Encoding.UTF8.GetString(e.ApplicationMessage.Payload);

        UpdateUI(() =>
        {
            listBoxMessages.Items.Add($"[{DateTime.Now:HH:mm:ss}] {payload}");
            listBoxMessages.TopIndex = listBoxMessages.Items.Count - 1;
        });

        // Show notification if window is minimized
        if (WindowState == FormWindowState.Minimized)
        {
            notifyIcon.ShowBalloonTip(3000, "New Message", payload, ToolTipIcon.Info);
        }

        return Task.CompletedTask;
    }

    private void AddMessage(string sender, string message)
    {
        UpdateUI(() =>
        {
            listBoxMessages.Items.Add($"[{DateTime.Now:HH:mm:ss}] {sender}: {message}");
            listBoxMessages.TopIndex = listBoxMessages.Items.Count - 1;
        });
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

    private void Form1_Resize(object? sender, EventArgs e)
    {
        if (WindowState == FormWindowState.Minimized)
        {
            Hide();
            notifyIcon.Visible = true;
        }
    }

    private void NotifyIcon_DoubleClick(object? sender, EventArgs e)
    {
        Show();
        WindowState = FormWindowState.Normal;
    }

    private void ShowToolStripMenuItem_Click(object? sender, EventArgs e)
    {
        Show();
        WindowState = FormWindowState.Normal;
    }

    private void ExitToolStripMenuItem_Click(object? sender, EventArgs e)
    {
        Application.Exit();
    }

    private async void Form1_FormClosing(object? sender, FormClosingEventArgs e)
    {
        if (_mqttClient != null && _mqttClient.IsConnected)
        {
            await _mqttClient.DisconnectAsync();
        }
    }
}
