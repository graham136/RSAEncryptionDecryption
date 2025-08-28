namespace RSAEncryptionDecryption
{
    partial class MainForm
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
            PlainTextBox = new TextBox();
            EncryptionTextBoxLabel = new Label();
            EncryptButton = new Button();
            EncryptTextBox = new TextBox();
            EncryptedTextLabel = new Label();
            DecryptButton = new Button();
            DecryptedTextLabel = new Label();
            DecryptTextBox = new TextBox();
            PublicKeyLabel = new Label();
            PublicKeyTextBox = new TextBox();
            PrivateKeyLabel = new Label();
            PrivateKeyTextBox = new TextBox();
            SuspendLayout();
            // 
            // PlainTextBox
            // 
            PlainTextBox.Location = new Point(12, 89);
            PlainTextBox.Multiline = true;
            PlainTextBox.Name = "PlainTextBox";
            PlainTextBox.ScrollBars = ScrollBars.Both;
            PlainTextBox.Size = new Size(762, 148);
            PlainTextBox.TabIndex = 0;
            // 
            // EncryptionTextBoxLabel
            // 
            EncryptionTextBoxLabel.AutoSize = true;
            EncryptionTextBoxLabel.Location = new Point(12, 61);
            EncryptionTextBoxLabel.Name = "EncryptionTextBoxLabel";
            EncryptionTextBoxLabel.Size = new Size(132, 25);
            EncryptionTextBoxLabel.TabIndex = 1;
            EncryptionTextBoxLabel.Text = "Text to Encrypt:";
            // 
            // EncryptButton
            // 
            EncryptButton.Location = new Point(12, 12);
            EncryptButton.Name = "EncryptButton";
            EncryptButton.Size = new Size(94, 40);
            EncryptButton.TabIndex = 2;
            EncryptButton.Text = "Encrypt";
            EncryptButton.UseVisualStyleBackColor = true;
            EncryptButton.Click += EncryptButton_Click;
            // 
            // EncryptTextBox
            // 
            EncryptTextBox.Location = new Point(12, 268);
            EncryptTextBox.Multiline = true;
            EncryptTextBox.Name = "EncryptTextBox";
            EncryptTextBox.ScrollBars = ScrollBars.Both;
            EncryptTextBox.Size = new Size(762, 132);
            EncryptTextBox.TabIndex = 3;
            EncryptTextBox.TextChanged += EncryptTextBox_TextChanged;
            // 
            // EncryptedTextLabel
            // 
            EncryptedTextLabel.AutoSize = true;
            EncryptedTextLabel.Location = new Point(12, 240);
            EncryptedTextLabel.Name = "EncryptedTextLabel";
            EncryptedTextLabel.Size = new Size(125, 25);
            EncryptedTextLabel.TabIndex = 4;
            EncryptedTextLabel.Text = "EncryptedText:";
            // 
            // DecryptButton
            // 
            DecryptButton.Location = new Point(112, 12);
            DecryptButton.Name = "DecryptButton";
            DecryptButton.Size = new Size(94, 40);
            DecryptButton.TabIndex = 5;
            DecryptButton.Text = "Decrypt";
            DecryptButton.UseVisualStyleBackColor = true;
            DecryptButton.Click += DecryptButton_Click;
            // 
            // DecryptedTextLabel
            // 
            DecryptedTextLabel.AutoSize = true;
            DecryptedTextLabel.Location = new Point(12, 403);
            DecryptedTextLabel.Name = "DecryptedTextLabel";
            DecryptedTextLabel.Size = new Size(128, 25);
            DecryptedTextLabel.TabIndex = 6;
            DecryptedTextLabel.Text = "DecryptedText:";
            // 
            // DecryptTextBox
            // 
            DecryptTextBox.Location = new Point(12, 431);
            DecryptTextBox.Multiline = true;
            DecryptTextBox.Name = "DecryptTextBox";
            DecryptTextBox.ScrollBars = ScrollBars.Both;
            DecryptTextBox.Size = new Size(762, 143);
            DecryptTextBox.TabIndex = 7;
            // 
            // PublicKeyLabel
            // 
            PublicKeyLabel.AutoSize = true;
            PublicKeyLabel.Location = new Point(12, 577);
            PublicKeyLabel.Name = "PublicKeyLabel";
            PublicKeyLabel.Size = new Size(96, 25);
            PublicKeyLabel.TabIndex = 8;
            PublicKeyLabel.Text = "Public Key:";
            // 
            // PublicKeyTextBox
            // 
            PublicKeyTextBox.Location = new Point(12, 605);
            PublicKeyTextBox.Multiline = true;
            PublicKeyTextBox.Name = "PublicKeyTextBox";
            PublicKeyTextBox.ScrollBars = ScrollBars.Both;
            PublicKeyTextBox.Size = new Size(762, 131);
            PublicKeyTextBox.TabIndex = 9;
            // 
            // PrivateKeyLabel
            // 
            PrivateKeyLabel.AutoSize = true;
            PrivateKeyLabel.Location = new Point(12, 739);
            PrivateKeyLabel.Name = "PrivateKeyLabel";
            PrivateKeyLabel.Size = new Size(102, 25);
            PrivateKeyLabel.TabIndex = 10;
            PrivateKeyLabel.Text = "Private Key:";
            // 
            // PrivateKeyTextBox
            // 
            PrivateKeyTextBox.Location = new Point(12, 767);
            PrivateKeyTextBox.Multiline = true;
            PrivateKeyTextBox.Name = "PrivateKeyTextBox";
            PrivateKeyTextBox.ScrollBars = ScrollBars.Both;
            PrivateKeyTextBox.Size = new Size(762, 131);
            PrivateKeyTextBox.TabIndex = 11;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(786, 910);
            Controls.Add(PrivateKeyTextBox);
            Controls.Add(PrivateKeyLabel);
            Controls.Add(PublicKeyTextBox);
            Controls.Add(PublicKeyLabel);
            Controls.Add(DecryptTextBox);
            Controls.Add(DecryptedTextLabel);
            Controls.Add(DecryptButton);
            Controls.Add(EncryptedTextLabel);
            Controls.Add(EncryptTextBox);
            Controls.Add(EncryptButton);
            Controls.Add(EncryptionTextBoxLabel);
            Controls.Add(PlainTextBox);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "MainForm";
            Text = "RSA Encryption Decryption";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox PlainTextBox;
        private Label EncryptionTextBoxLabel;
        private Button EncryptButton;
        private TextBox EncryptTextBox;
        private Label EncryptedTextLabel;
        private Button DecryptButton;
        private Label DecryptedTextLabel;
        private TextBox DecryptTextBox;
        private Label PublicKeyLabel;
        private TextBox PublicKeyTextBox;
        private Label PrivateKeyLabel;
        private TextBox PrivateKeyTextBox;
    }
}
