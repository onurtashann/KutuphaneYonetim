using KutuphaneYonetim.Controllers;
using KutuphaneYonetim.Models;

namespace KutuphaneYonetim.Views;

public class LoginForm : Form
{
    private readonly AuthController controller = new();
    private readonly TextBox username = new() { Width=230, PlaceholderText="Kullanıcı adı" };
    private readonly TextBox password = new() { Width=230, PlaceholderText="Şifre", UseSystemPasswordChar=true };

    public LoginForm()
    {
        Text="Kütüphane Yönetim Sistemi - Giriş"; Width=420; Height=360; StartPosition=FormStartPosition.CenterScreen;
        var panel = new FlowLayoutPanel { Dock=DockStyle.Fill, FlowDirection=FlowDirection.TopDown, Padding=new Padding(65,30,20,20), WrapContents=false };
        panel.Controls.Add(new Label { Text="KÜTÜPHANE SİSTEMİ", Font=new Font("Segoe UI",17,FontStyle.Bold), AutoSize=true, Margin=new Padding(0,0,0,18) });
        panel.Controls.Add(username); panel.Controls.Add(password);
        var login = new Button { Text="Giriş Yap", Width=230, Height=34 }; login.Click += (_,_) => DoLogin();
        var register = new Button { Text="Yeni kullanıcı kaydı", Width=230, Height=32 }; register.Click += (_,_) => DoRegister();
        var smtp = new Button { Text="E-posta ayar/test", Width=230, Height=32 }; smtp.Click += (_,_) => { using var form=new EmailForm(); form.ShowDialog(this); };
        panel.Controls.Add(login); panel.Controls.Add(register); panel.Controls.Add(smtp); Controls.Add(panel); AcceptButton=login;
        Shown += (_,_) => { try { controller.Prepare(); } catch(Exception ex) { MessageBox.Show("MySQL bağlantısı kurulamadı. Önce database.sql dosyasını çalıştırın ve Data/Database.cs bağlantı ayarlarını kontrol edin.\n\n"+ex.Message,"Bağlantı hatası"); } };
    }

    private void DoLogin()
    {
        try
        {
            if (string.IsNullOrWhiteSpace(username.Text) || string.IsNullOrWhiteSpace(password.Text)) { MessageBox.Show("Kullanıcı adı ve şifre girin."); return; }
            AppUser? user=controller.Login(username.Text.Trim(),password.Text);
            if(user is null) { MessageBox.Show("Kullanıcı adı veya şifre hatalı."); return; }
            Hide(); using var main=new MainForm(user); main.ShowDialog(); Close();
        }
        catch(Exception ex) { MessageBox.Show("Giriş sırasında hata oluştu: "+ex.Message,"Hata"); }
    }

    private void DoRegister()
    {
        using var form=new RegisterForm(); form.ShowDialog(this);
    }
}
