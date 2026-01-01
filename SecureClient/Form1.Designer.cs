namespace SecureClient
{
    partial class Form1
    {
        /// <summary>
        /// Gerekli tasarımcı değişkeni.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Kullanılan tüm kaynakları temizler.
        /// </summary>
        /// <param name="disposing">Yönetilen kaynaklar atılmalıysa true; aksi takdirde false.</param>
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
        /// Tasarımcı desteği için gerekli metot - içeriğini kod düzenleyici ile değiştirmeyin.
        /// </summary>
        private void InitializeComponent()
        {
            groupBoxRegistration = new GroupBox();
            pictureBoxCarrier = new PictureBox();
            btnSelectImage = new Button();
            btnRegister = new Button();
            txtPassword = new TextBox();
            label2 = new Label();
            txtUsername = new TextBox();
            label1 = new Label();
            groupBoxMessaging = new GroupBox();
            btnSendMessage = new Button();
            txtMessageContent = new TextBox();
            label4 = new Label();
            txtReceiver = new TextBox();
            label3 = new Label();
            richTextBoxLog = new RichTextBox();
            label5 = new Label();
            groupBoxRegistration.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxCarrier).BeginInit();
            groupBoxMessaging.SuspendLayout();
            SuspendLayout();
            // 
            // groupBoxRegistration
            // 
            groupBoxRegistration.Controls.Add(pictureBoxCarrier);
            groupBoxRegistration.Controls.Add(btnSelectImage);
            groupBoxRegistration.Controls.Add(btnRegister);
            groupBoxRegistration.Controls.Add(txtPassword);
            groupBoxRegistration.Controls.Add(label2);
            groupBoxRegistration.Controls.Add(txtUsername);
            groupBoxRegistration.Controls.Add(label1);
            groupBoxRegistration.Location = new Point(11, 15);
            groupBoxRegistration.Margin = new Padding(3, 4, 3, 4);
            groupBoxRegistration.Name = "groupBoxRegistration";
            groupBoxRegistration.Padding = new Padding(3, 4, 3, 4);
            groupBoxRegistration.Size = new Size(261, 363);
            groupBoxRegistration.TabIndex = 0;
            groupBoxRegistration.TabStop = false;
            groupBoxRegistration.Text = "Kayıt İşlemleri";
            // 
            // pictureBoxCarrier
            // 
            pictureBoxCarrier.BorderStyle = BorderStyle.FixedSingle;
            pictureBoxCarrier.Location = new Point(9, 164);
            pictureBoxCarrier.Margin = new Padding(3, 4, 3, 4);
            pictureBoxCarrier.Name = "pictureBoxCarrier";
            pictureBoxCarrier.Size = new Size(109, 137);
            pictureBoxCarrier.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBoxCarrier.TabIndex = 6;
            pictureBoxCarrier.TabStop = false;
            // 
            // btnSelectImage
            // 
            btnSelectImage.Location = new Point(125, 164);
            btnSelectImage.Margin = new Padding(3, 4, 3, 4);
            btnSelectImage.Name = "btnSelectImage";
            btnSelectImage.Size = new Size(120, 37);
            btnSelectImage.TabIndex = 5;
            btnSelectImage.Text = "Resim Seç";
            btnSelectImage.UseVisualStyleBackColor = true;
            btnSelectImage.Click += btnSelectImage_Click;
            // 
            // btnRegister
            // 
            btnRegister.Location = new Point(9, 309);
            btnRegister.Margin = new Padding(3, 4, 3, 4);
            btnRegister.Name = "btnRegister";
            btnRegister.Size = new Size(235, 44);
            btnRegister.TabIndex = 4;
            btnRegister.Text = "Kayıt Ol";
            btnRegister.UseVisualStyleBackColor = true;
            btnRegister.Click += btnRegister_Click;
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(9, 119);
            txtPassword.Margin = new Padding(3, 4, 3, 4);
            txtPassword.Name = "txtPassword";
            txtPassword.PasswordChar = '*';
            txtPassword.Size = new Size(236, 27);
            txtPassword.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(6, 95);
            label2.Name = "label2";
            label2.Size = new Size(42, 20);
            label2.TabIndex = 2;
            label2.Text = "Şifre:";
            // 
            // txtUsername
            // 
            txtUsername.Location = new Point(9, 59);
            txtUsername.Margin = new Padding(3, 4, 3, 4);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(236, 27);
            txtUsername.TabIndex = 1;
            txtUsername.TextChanged += txtUsername_TextChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(6, 35);
            label1.Name = "label1";
            label1.Size = new Size(95, 20);
            label1.TabIndex = 0;
            label1.Text = "Kullanıcı Adı:";
            // 
            // groupBoxMessaging
            // 
            groupBoxMessaging.Controls.Add(btnSendMessage);
            groupBoxMessaging.Controls.Add(txtMessageContent);
            groupBoxMessaging.Controls.Add(label4);
            groupBoxMessaging.Controls.Add(txtReceiver);
            groupBoxMessaging.Controls.Add(label3);
            groupBoxMessaging.Location = new Point(278, 15);
            groupBoxMessaging.Margin = new Padding(3, 4, 3, 4);
            groupBoxMessaging.Name = "groupBoxMessaging";
            groupBoxMessaging.Padding = new Padding(3, 4, 3, 4);
            groupBoxMessaging.Size = new Size(350, 363);
            groupBoxMessaging.TabIndex = 1;
            groupBoxMessaging.TabStop = false;
            groupBoxMessaging.Text = "Mesajlaşma İşlemleri";
            // 
            // btnSendMessage
            // 
            btnSendMessage.Location = new Point(84, 309);
            btnSendMessage.Margin = new Padding(3, 4, 3, 4);
            btnSendMessage.Name = "btnSendMessage";
            btnSendMessage.Size = new Size(165, 44);
            btnSendMessage.TabIndex = 4;
            btnSendMessage.Text = "Mesaj Gönder";
            btnSendMessage.UseVisualStyleBackColor = true;
            btnSendMessage.Click += btnSendMessage_Click;
            // 
            // txtMessageContent
            // 
            txtMessageContent.Location = new Point(8, 123);
            txtMessageContent.Margin = new Padding(3, 4, 3, 4);
            txtMessageContent.Multiline = true;
            txtMessageContent.Name = "txtMessageContent";
            txtMessageContent.Size = new Size(335, 183);
            txtMessageContent.TabIndex = 3;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(5, 95);
            label4.Name = "label4";
            label4.Size = new Size(96, 20);
            label4.TabIndex = 2;
            label4.Text = "Mesaj İçeriği:";
            // 
            // txtReceiver
            // 
            txtReceiver.Location = new Point(8, 60);
            txtReceiver.Margin = new Padding(3, 4, 3, 4);
            txtReceiver.Name = "txtReceiver";
            txtReceiver.Size = new Size(335, 27);
            txtReceiver.TabIndex = 1;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(5, 35);
            label3.Name = "label3";
            label3.Size = new Size(68, 20);
            label3.TabIndex = 0;
            label3.Text = "Alıcı Adı:";
            // 
            // richTextBoxLog
            // 
            richTextBoxLog.BackColor = SystemColors.ControlLightLight;
            richTextBoxLog.Location = new Point(11, 415);
            richTextBoxLog.Margin = new Padding(3, 4, 3, 4);
            richTextBoxLog.Name = "richTextBoxLog";
            richTextBoxLog.ReadOnly = true;
            richTextBoxLog.Size = new Size(617, 199);
            richTextBoxLog.TabIndex = 2;
            richTextBoxLog.Text = "";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(11, 391);
            label5.Name = "label5";
            label5.Size = new Size(96, 20);
            label5.TabIndex = 3;
            label5.Text = "Durum / Log:";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(907, 629);
            Controls.Add(label5);
            Controls.Add(richTextBoxLog);
            Controls.Add(groupBoxMessaging);
            Controls.Add(groupBoxRegistration);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(3, 4, 3, 4);
            MaximizeBox = false;
            Name = "Form1";
            Text = "Secure Client";
            groupBoxRegistration.ResumeLayout(false);
            groupBoxRegistration.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxCarrier).EndInit();
            groupBoxMessaging.ResumeLayout(false);
            groupBoxMessaging.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.GroupBox groupBoxRegistration;
        private System.Windows.Forms.GroupBox groupBoxMessaging;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtUsername;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnRegister;
        private System.Windows.Forms.PictureBox pictureBoxCarrier;
        private System.Windows.Forms.Button btnSelectImage;
        private System.Windows.Forms.Button btnSendMessage;
        private System.Windows.Forms.TextBox txtMessageContent;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtReceiver;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.RichTextBox richTextBoxLog;
        private System.Windows.Forms.Label label5;
    }
}