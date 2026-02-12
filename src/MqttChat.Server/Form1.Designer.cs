namespace MqttChat.Server;

partial class Form1
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    ///  Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    ///  Required method for Designer support - do not modify
    ///  the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        btnStartServer = new Button();
        btnStopServer = new Button();
        listBoxConnectedUsers = new ListBox();
        lblStatus = new Label();
        lblConnectedUsers = new Label();
        SuspendLayout();
        //
        // btnStartServer
        //
        btnStartServer.Location = new Point(12, 12);
        btnStartServer.Name = "btnStartServer";
        btnStartServer.Size = new Size(120, 30);
        btnStartServer.TabIndex = 0;
        btnStartServer.Text = "Start Server";
        btnStartServer.UseVisualStyleBackColor = true;
        btnStartServer.Click += BtnStartServer_Click;
        //
        // btnStopServer
        //
        btnStopServer.Enabled = false;
        btnStopServer.Location = new Point(138, 12);
        btnStopServer.Name = "btnStopServer";
        btnStopServer.Size = new Size(120, 30);
        btnStopServer.TabIndex = 1;
        btnStopServer.Text = "Stop Server";
        btnStopServer.UseVisualStyleBackColor = true;
        btnStopServer.Click += BtnStopServer_Click;
        //
        // listBoxConnectedUsers
        //
        listBoxConnectedUsers.FormattingEnabled = true;
        listBoxConnectedUsers.ItemHeight = 15;
        listBoxConnectedUsers.Location = new Point(12, 90);
        listBoxConnectedUsers.Name = "listBoxConnectedUsers";
        listBoxConnectedUsers.Size = new Size(776, 349);
        listBoxConnectedUsers.TabIndex = 2;
        //
        // lblStatus
        //
        lblStatus.AutoSize = true;
        lblStatus.Location = new Point(12, 50);
        lblStatus.Name = "lblStatus";
        lblStatus.Size = new Size(92, 15);
        lblStatus.TabIndex = 3;
        lblStatus.Text = "Status: Stopped";
        //
        // lblConnectedUsers
        //
        lblConnectedUsers.AutoSize = true;
        lblConnectedUsers.Location = new Point(12, 72);
        lblConnectedUsers.Name = "lblConnectedUsers";
        lblConnectedUsers.Size = new Size(100, 15);
        lblConnectedUsers.TabIndex = 4;
        lblConnectedUsers.Text = "Connected Users:";
        //
        // Form1
        //
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(800, 450);
        Controls.Add(lblConnectedUsers);
        Controls.Add(lblStatus);
        Controls.Add(listBoxConnectedUsers);
        Controls.Add(btnStopServer);
        Controls.Add(btnStartServer);
        Name = "Form1";
        Text = "MQTT Chat Server";
        FormClosing += Form1_FormClosing;
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Button btnStartServer;
    private Button btnStopServer;
    private ListBox listBoxConnectedUsers;
    private Label lblStatus;
    private Label lblConnectedUsers;
}
