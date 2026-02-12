namespace MqttChat.Client;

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
        components = new System.ComponentModel.Container();
        notifyIcon = new NotifyIcon(components);
        contextMenuStrip = new ContextMenuStrip(components);
        showToolStripMenuItem = new ToolStripMenuItem();
        toolStripSeparator1 = new ToolStripSeparator();
        exitToolStripMenuItem = new ToolStripMenuItem();
        txtUsername = new TextBox();
        btnConnect = new Button();
        btnDisconnect = new Button();
        txtServerAddress = new TextBox();
        lblUsername = new Label();
        lblServerAddress = new Label();
        lblStatus = new Label();
        listBoxMessages = new ListBox();
        txtMessage = new TextBox();
        btnSend = new Button();
        contextMenuStrip.SuspendLayout();
        SuspendLayout();
        //
        // notifyIcon
        //
        notifyIcon.ContextMenuStrip = contextMenuStrip;
        notifyIcon.Text = "MQTT Chat Client";
        notifyIcon.Visible = true;
        notifyIcon.DoubleClick += NotifyIcon_DoubleClick;
        //
        // contextMenuStrip
        //
        contextMenuStrip.Items.AddRange(new ToolStripItem[] { showToolStripMenuItem, toolStripSeparator1, exitToolStripMenuItem });
        contextMenuStrip.Name = "contextMenuStrip";
        contextMenuStrip.Size = new Size(104, 54);
        //
        // showToolStripMenuItem
        //
        showToolStripMenuItem.Name = "showToolStripMenuItem";
        showToolStripMenuItem.Size = new Size(103, 22);
        showToolStripMenuItem.Text = "Show";
        showToolStripMenuItem.Click += ShowToolStripMenuItem_Click;
        //
        // toolStripSeparator1
        //
        toolStripSeparator1.Name = "toolStripSeparator1";
        toolStripSeparator1.Size = new Size(100, 6);
        //
        // exitToolStripMenuItem
        //
        exitToolStripMenuItem.Name = "exitToolStripMenuItem";
        exitToolStripMenuItem.Size = new Size(103, 22);
        exitToolStripMenuItem.Text = "Exit";
        exitToolStripMenuItem.Click += ExitToolStripMenuItem_Click;
        //
        // txtUsername
        //
        txtUsername.Location = new Point(12, 27);
        txtUsername.Name = "txtUsername";
        txtUsername.Size = new Size(200, 23);
        txtUsername.TabIndex = 0;
        //
        // btnConnect
        //
        btnConnect.Location = new Point(12, 82);
        btnConnect.Name = "btnConnect";
        btnConnect.Size = new Size(100, 30);
        btnConnect.TabIndex = 1;
        btnConnect.Text = "Connect";
        btnConnect.UseVisualStyleBackColor = true;
        btnConnect.Click += BtnConnect_Click;
        //
        // btnDisconnect
        //
        btnDisconnect.Enabled = false;
        btnDisconnect.Location = new Point(118, 82);
        btnDisconnect.Name = "btnDisconnect";
        btnDisconnect.Size = new Size(100, 30);
        btnDisconnect.TabIndex = 2;
        btnDisconnect.Text = "Disconnect";
        btnDisconnect.UseVisualStyleBackColor = true;
        btnDisconnect.Click += BtnDisconnect_Click;
        //
        // txtServerAddress
        //
        txtServerAddress.Location = new Point(218, 27);
        txtServerAddress.Name = "txtServerAddress";
        txtServerAddress.Size = new Size(200, 23);
        txtServerAddress.TabIndex = 3;
        txtServerAddress.Text = "localhost";
        //
        // lblUsername
        //
        lblUsername.AutoSize = true;
        lblUsername.Location = new Point(12, 9);
        lblUsername.Name = "lblUsername";
        lblUsername.Size = new Size(63, 15);
        lblUsername.TabIndex = 4;
        lblUsername.Text = "Username:";
        //
        // lblServerAddress
        //
        lblServerAddress.AutoSize = true;
        lblServerAddress.Location = new Point(218, 9);
        lblServerAddress.Name = "lblServerAddress";
        lblServerAddress.Size = new Size(89, 15);
        lblServerAddress.TabIndex = 5;
        lblServerAddress.Text = "Server Address:";
        //
        // lblStatus
        //
        lblStatus.AutoSize = true;
        lblStatus.Location = new Point(12, 60);
        lblStatus.Name = "lblStatus";
        lblStatus.Size = new Size(111, 15);
        lblStatus.TabIndex = 6;
        lblStatus.Text = "Status: Disconnected";
        //
        // listBoxMessages
        //
        listBoxMessages.FormattingEnabled = true;
        listBoxMessages.ItemHeight = 15;
        listBoxMessages.Location = new Point(12, 118);
        listBoxMessages.Name = "listBoxMessages";
        listBoxMessages.Size = new Size(776, 259);
        listBoxMessages.TabIndex = 7;
        //
        // txtMessage
        //
        txtMessage.Enabled = false;
        txtMessage.Location = new Point(12, 383);
        txtMessage.Name = "txtMessage";
        txtMessage.Size = new Size(676, 23);
        txtMessage.TabIndex = 8;
        txtMessage.KeyDown += TxtMessage_KeyDown;
        //
        // btnSend
        //
        btnSend.Enabled = false;
        btnSend.Location = new Point(694, 381);
        btnSend.Name = "btnSend";
        btnSend.Size = new Size(94, 27);
        btnSend.TabIndex = 9;
        btnSend.Text = "Send";
        btnSend.UseVisualStyleBackColor = true;
        btnSend.Click += BtnSend_Click;
        //
        // Form1
        //
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(800, 450);
        Controls.Add(btnSend);
        Controls.Add(txtMessage);
        Controls.Add(listBoxMessages);
        Controls.Add(lblStatus);
        Controls.Add(lblServerAddress);
        Controls.Add(lblUsername);
        Controls.Add(txtServerAddress);
        Controls.Add(btnDisconnect);
        Controls.Add(btnConnect);
        Controls.Add(txtUsername);
        Name = "Form1";
        Text = "MQTT Chat Client";
        FormClosing += Form1_FormClosing;
        Resize += Form1_Resize;
        contextMenuStrip.ResumeLayout(false);
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private NotifyIcon notifyIcon;
    private ContextMenuStrip contextMenuStrip;
    private ToolStripMenuItem showToolStripMenuItem;
    private ToolStripSeparator toolStripSeparator1;
    private ToolStripMenuItem exitToolStripMenuItem;
    private TextBox txtUsername;
    private Button btnConnect;
    private Button btnDisconnect;
    private TextBox txtServerAddress;
    private Label lblUsername;
    private Label lblServerAddress;
    private Label lblStatus;
    private ListBox listBoxMessages;
    private TextBox txtMessage;
    private Button btnSend;
}
