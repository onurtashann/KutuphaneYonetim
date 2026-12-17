using KutuphaneYonetim.Controllers;
using KutuphaneYonetim.Services;

namespace KutuphaneYonetim.Views;

public class RegisterForm : Form
{
    private readonly AuthController auth=new();
    public RegisterForm()
    {
        Text="Kullanıcı Kaydı"; Width=380; Height=310; StartPosition=FormStartPosition.CenterParent;
        var layout=new TableLayoutPanel { Dock=DockStyle.Fill, Padding=new Padding(20), ColumnCount=2, RowCount=5 };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute,105)); layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100));
        var name=Field("Kullanıcı adı",layout,0); var email=Field("E-posta",layout,1); var pass=Field("Şifre",layout,2,true);
        var save=new Button { Text="Kayıt Ol", Dock=DockStyle.Fill }; layout.Controls.Add(save,1,4); Controls.Add(layout);
        save.Click+=async(_,_)=>
        {
            try
            {
                if(name.Text.Trim().Length<3 || !email.Text.Contains('@') || pass.Text.Length<6)
                    throw new ArgumentException("Kullanıcı adı en az 3, şifre en az 6 karakter olmalı; geçerli e-posta girin.");
                auth.Register(name.Text.Trim(),email.Text.Trim(),pass.Text);
                string result="Kayıt tamamlandı.";
                if(EmailService.IsConfigured)
                {
                    try
                    {
                        await EmailService.SendAsync(email.Text.Trim(),"Kütüphane hesabınız oluşturuldu",
                            $"Merhaba {name.Text.Trim()},\n\nKütüphane Yönetim Sistemi hesabınız başarıyla oluşturuldu. Artık giriş yapıp kitap kataloğunu görüntüleyebilirsiniz.");
                        result+=" Hoş geldin e-postası gönderildi.";
                    }
                    catch(Exception mailError) { result+=" Ancak hoş geldin e-postası gönderilemedi: "+mailError.Message; }
                }
                else result+=" Hoş geldin e-postası için önce giriş ekranından E-posta ayar/test işlemini tamamlayın.";
                MessageBox.Show(result);
                DialogResult=DialogResult.OK; Close();
            }
            catch(Exception ex){ MessageBox.Show("Kayıt yapılamadı: "+ex.Message); }
        };
    }
    private static TextBox Field(string label,TableLayoutPanel table,int row,bool secret=false){table.Controls.Add(new Label{Text=label,AutoSize=true,Anchor=AnchorStyles.Left},0,row); var box=new TextBox{Dock=DockStyle.Fill,UseSystemPasswordChar=secret}; table.Controls.Add(box,1,row); return box;}
}
