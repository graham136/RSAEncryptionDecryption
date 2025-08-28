using System.Security.Cryptography;

namespace RSAEncryptionDecryption
{
    public partial class MainForm : Form
    {
        public string PublicKey { get; private set; }
        public string PrivateKey { get; private set; }
        public byte[] EncryptedData { get; private set; }
        public byte[] DecryptedData { get; private set; }
        public string PlainText { get; private set; }
        public string EncryptedText { get; private set; }
        public string DecryptedText { get; private set; }
        public MainForm()
        {
            InitializeComponent();

            PlainText = "Hello, RSA Encryption!";
            EncryptedText = string.Empty;
            DecryptedText = string.Empty;

            PlainTextBox.Text = PlainText;
            EncryptTextBox.Text = string.Empty;
            DecryptTextBox.Text = string.Empty;

            PublicKey = string.Empty;
            PrivateKey = string.Empty;

            GenerateKeys();
        }

        private void EncryptButton_Click(object sender, EventArgs e)
        {
            using var rsa = RSA.Create();
            {
                rsa.ImportFromPem(PublicKey.ToCharArray());
                EncryptedText = Convert.ToBase64String(rsa.Encrypt(System.Text.Encoding.UTF8.GetBytes(PlainText), RSAEncryptionPadding.Pkcs1));
                EncryptTextBox.Text = EncryptedText;
            }
        }

        private void GenerateKeys()
        {
            var filepath = AppDomain.CurrentDomain.BaseDirectory;

            var publicFilepath = Path.Combine(filepath, "public.pem");
            PublicKey = File.ReadAllText(publicFilepath);
            PublicKeyTextBox.Text = PublicKey;

            var privateFilepath = Path.Combine(filepath, "private.pem");
            PrivateKey = File.ReadAllText(privateFilepath);
            PrivateKeyTextBox.Text = PrivateKey;
        }

        private void DecryptButton_Click(object sender, EventArgs e)
        {
            DecryptedText = string.Empty;

            using var rsa = RSA.Create();
            {
                rsa.ImportFromPem(PrivateKey.ToCharArray());
                DecryptedData = rsa.Decrypt(Convert.FromBase64String(EncryptedText), RSAEncryptionPadding.Pkcs1);
                DecryptedText = System.Text.Encoding.UTF8.GetString(DecryptedData);
                DecryptTextBox.Text = DecryptedText;
                MessageBox.Show("Decryption Successful!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void EncryptTextBox_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
