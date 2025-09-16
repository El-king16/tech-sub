namespace CloudMessengerApp
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.textBoxMessage = new System.Windows.Forms.TextBox();
            this.textBoxLog = new System.Windows.Forms.TextBox();
            this.buttonSend = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.buttonGetChatId = new System.Windows.Forms.Button();
            this.buttonStartMonitoring = new System.Windows.Forms.Button();
            this.buttonStopMonitoring = new System.Windows.Forms.Button();
            this.SuspendLayout();

            // textBoxMessage
            this.textBoxMessage.Location = new System.Drawing.Point(12, 32);
            this.textBoxMessage.Multiline = true;
            this.textBoxMessage.Name = "textBoxMessage";
            this.textBoxMessage.Size = new System.Drawing.Size(460, 60);
            this.textBoxMessage.TabIndex = 0;

            // textBoxLog
            this.textBoxLog.Location = new System.Drawing.Point(12, 158);
            this.textBoxLog.Multiline = true;
            this.textBoxLog.Name = "textBoxLog";
            this.textBoxLog.ReadOnly = true;
            this.textBoxLog.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.textBoxLog.Size = new System.Drawing.Size(460, 250);
            this.textBoxLog.TabIndex = 1;

            // buttonSend
            this.buttonSend.Location = new System.Drawing.Point(397, 98);
            this.buttonSend.Name = "buttonSend";
            this.buttonSend.Size = new System.Drawing.Size(75, 23);
            this.buttonSend.TabIndex = 2;
            this.buttonSend.Text = "Отправить";

            // buttonGetChatId
            this.buttonGetChatId.Location = new System.Drawing.Point(12, 98);
            this.buttonGetChatId.Name = "buttonGetChatId";
            this.buttonGetChatId.Size = new System.Drawing.Size(120, 23);
            this.buttonGetChatId.TabIndex = 3;
            this.buttonGetChatId.Text = "Обновить Chat ID";
            this.buttonGetChatId.Click += new System.EventHandler(this.ButtonGetChatId_Click);

            // buttonStartMonitoring
            this.buttonStartMonitoring.Location = new System.Drawing.Point(138, 98);
            this.buttonStartMonitoring.Name = "buttonStartMonitoring";
            this.buttonStartMonitoring.Size = new System.Drawing.Size(120, 23);
            this.buttonStartMonitoring.TabIndex = 4;
            this.buttonStartMonitoring.Text = "Старт мониторинг";

            // buttonStopMonitoring
            this.buttonStopMonitoring.Location = new System.Drawing.Point(264, 98);
            this.buttonStopMonitoring.Name = "buttonStopMonitoring";
            this.buttonStopMonitoring.Size = new System.Drawing.Size(120, 23);
            this.buttonStopMonitoring.TabIndex = 5;
            this.buttonStopMonitoring.Text = "Стоп мониторинг";

            // label1
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 16);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(68, 13);
            this.label1.TabIndex = 6;
            this.label1.Text = "Сообщение:";

            // label2
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(12, 142);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(33, 13);
            this.label2.TabIndex = 7;
            this.label2.Text = "Чат:";

            // Form1
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(484, 421);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.buttonStopMonitoring);
            this.Controls.Add(this.buttonStartMonitoring);
            this.Controls.Add(this.buttonGetChatId);
            this.Controls.Add(this.buttonSend);
            this.Controls.Add(this.textBoxLog);
            this.Controls.Add(this.textBoxMessage);
            this.Name = "Form1";
            this.Text = "Telegram Messenger";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Form1_FormClosing);
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Button buttonGetChatId;
        private System.Windows.Forms.Button buttonStartMonitoring;
        private System.Windows.Forms.Button buttonStopMonitoring;

        private System.Windows.Forms.TextBox textBoxMessage;
        private System.Windows.Forms.TextBox textBoxLog;
        private System.Windows.Forms.Button buttonSend;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
    }
}