namespace udpSocket_hw_client
{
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
            label1 = new Label();
            txtGuess = new TextBox();
            btnSend = new Button();
            txtLog = new TextBox();
            btnConnect = new Button();
            label2 = new Label();
            txtServerIP = new TextBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(128, 25);
            label1.TabIndex = 0;
            label1.Text = "Введіть число:";
            // 
            // txtGuess
            // 
            txtGuess.Location = new Point(146, 9);
            txtGuess.Name = "txtGuess";
            txtGuess.Size = new Size(150, 31);
            txtGuess.TabIndex = 1;
            // 
            // btnSend
            // 
            btnSend.Location = new Point(302, 9);
            btnSend.Name = "btnSend";
            btnSend.Size = new Size(168, 34);
            btnSend.TabIndex = 2;
            btnSend.Text = "Надіслати спробу";
            btnSend.UseVisualStyleBackColor = true;
            btnSend.Click += btnSend_Click;
            // 
            // txtLog
            // 
            txtLog.Location = new Point(12, 47);
            txtLog.Multiline = true;
            txtLog.Name = "txtLog";
            txtLog.Size = new Size(458, 74);
            txtLog.TabIndex = 3;
            // 
            // btnConnect
            // 
            btnConnect.Location = new Point(12, 124);
            btnConnect.Name = "btnConnect";
            btnConnect.Size = new Size(139, 34);
            btnConnect.TabIndex = 4;
            btnConnect.Text = "Підключитися";
            btnConnect.UseVisualStyleBackColor = true;
            btnConnect.Click += btnConnect_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(211, 129);
            label2.Name = "label2";
            label2.Size = new Size(103, 25);
            label2.TabIndex = 5;
            label2.Text = "IP сервера:";
            // 
            // txtServerIP
            // 
            txtServerIP.Location = new Point(320, 127);
            txtServerIP.Name = "txtServerIP";
            txtServerIP.Size = new Size(150, 31);
            txtServerIP.TabIndex = 6;
            txtServerIP.Text = "127.0.0.1";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(476, 167);
            Controls.Add(txtServerIP);
            Controls.Add(label2);
            Controls.Add(btnConnect);
            Controls.Add(txtLog);
            Controls.Add(btnSend);
            Controls.Add(txtGuess);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Хто перший вгадає";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtGuess;
        private Button btnSend;
        private TextBox txtLog;
        private Button btnConnect;
        private Label label2;
        private TextBox txtServerIP;
    }
}
