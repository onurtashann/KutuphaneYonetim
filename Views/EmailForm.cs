using KutuphaneYonetim.Services;

namespace KutuphaneYonetim.Views;

public class EmailForm : Form
{
    private readonly TextBox host = Input("SMTP sunucusu"), port = Input("587"), account = Input("Gönderen e-posta"), secret = Input("Uygulama parolası"), recipient = Input("Alıcı e-posta");
    public EmailForm()
    {
        Text = "SMTP Ayarları ve E-posta Testi"; Width = 480; Height = 390; StartPosition = FormStartPosition.CenterParent;
        var t = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(18), ColumnCount = 2, RowCount = 7 }; t.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 145)); t.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        Add(t, "SMTP sunucusu", host, 0); Add(t, "Port", port, 1); Add(t, "Gmail hesabı", account, 2); Add(t, "Uygulama parolası", secret, 3); secret.UseSystemPasswordChar = true; Add(t, "Alıcı e-posta", recipient, 4);
        t.Controls.Add(new Label { Text = "Gmail: smtp.gmail.com / 587. Ayarlar yalnızca uygulama açıkken bellekte tutulur.", AutoSize = true }, 1, 5);
        var send = new Button { Text = "Test e-postası gönder", Dock = DockStyle.Fill }; t.Controls.Add(send, 1, 6); send.Click += async (_, _) => await Send(); Controls.Add(t);
    }
    private async Task Send()
    {
        try
        {
            if (!int.TryParse(port.Text, out int p) || !account.Text.Contains('@') || !recipient.Text.Contains('@') || string.IsNullOrWhiteSpace(secret.Text)) throw new ArgumentException("Sunucu, port, geçerli e-posta adresleri ve uygulama parolası gerekli.");
            EmailService.Configure(host.Text, p, account.Text, secret.Text);
            await EmailService.SendAsync(recipient.Text, "Kütüphane sistemi e-posta testi", "Kütüphane Yönetim Sistemi SMTP e-posta gönderimini başarıyla gerçekleştirdi.");
            MessageBox.Show("Test e-postası gönderildi. Ayarlar bu oturumda tutulacak; kayıt olan kullanıcıya hoş geldin e-postası da gönderilebilir.");
        }
        catch (Exception ex) { MessageBox.Show("E-posta gönderilemedi: " + ex.Message, "SMTP hatası"); }
    }
    private static TextBox Input(string placeholder) => new() { Dock = DockStyle.Fill, PlaceholderText = placeholder };

    private void InitializeComponent()
    {

    }

    private static void Add(TableLayoutPanel t, string label, TextBox box, int row) { t.Controls.Add(new Label { Text = label, AutoSize = true, Anchor = AnchorStyles.Left }, 0, row); t.Controls.Add(box, 1, row); }
}
