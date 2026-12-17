using KutuphaneYonetim.Controllers;
using KutuphaneYonetim.Models;

namespace KutuphaneYonetim.Views;

public class MainForm : Form
{
    private readonly AppUser user; private readonly BookController controller=new();
    private readonly DataGridView grid=new() { Dock=DockStyle.Fill, ReadOnly=true, AllowUserToAddRows=false, AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.Fill, SelectionMode=DataGridViewSelectionMode.FullRowSelect, MultiSelect=false };
    private readonly TextBox title=new(){Width=180,PlaceholderText="Kitap adı"}; private readonly TextBox author=new(){Width=160,PlaceholderText="Yazar"};
    private readonly TextBox isbn=new(){Width=140,PlaceholderText="ISBN"}; private readonly NumericUpDown stock=new(){Width=75,Minimum=0,Maximum=100000}; private readonly TextBox search=new(){Width=210,PlaceholderText="Kitap veya yazar ara"};
    private int selectedId;
    public MainForm(AppUser appUser)
    {
        user=appUser; Text=$"Kütüphane Yönetimi - {user.Username} ({user.Role})"; Width=1000; Height=650; StartPosition=FormStartPosition.CenterScreen;
        var top=new FlowLayoutPanel{Dock=DockStyle.Top,Height=76,Padding=new Padding(10,18,10,10),WrapContents=false,AutoScroll=true};
        top.Controls.Add(new Label{Text="Merhaba, "+user.Username,AutoSize=false,Width=165,Height=36,TextAlign=ContentAlignment.MiddleLeft,Margin=new Padding(0,0,8,0)});
        search.AutoSize=false; search.Height=36; search.Margin=new Padding(3,0,8,0); top.Controls.Add(search);
        var find=new Button{Text="Ara",Width=75,Height=36,AutoSize=false,Margin=new Padding(3,0,8,0)}; find.Click+=(_,_)=>LoadBooks(); top.Controls.Add(find);
        var email=new Button{Text="E-posta testi",Width=145,Height=36,AutoSize=false,Margin=new Padding(3,0,8,0)}; email.Click+=(_,_)=>SendEmail(); top.Controls.Add(email);
        var form=new TableLayoutPanel{Dock=DockStyle.Bottom,Height=100,Padding=new Padding(8),ColumnCount=1,RowCount=2};
        form.RowStyles.Add(new RowStyle(SizeType.Absolute,42)); form.RowStyles.Add(new RowStyle(SizeType.Absolute,42));
        var fields=new FlowLayoutPanel{Dock=DockStyle.Fill,WrapContents=false,AutoScroll=true};
        fields.Controls.Add(title);fields.Controls.Add(author);fields.Controls.Add(isbn);fields.Controls.Add(stock);
        var actions=new FlowLayoutPanel{Dock=DockStyle.Fill,WrapContents=false};
        var fresh=new Button{Text="Yeni kitap",Width=105,Height=32}; fresh.Click+=(_,_)=>ClearForm(); actions.Controls.Add(fresh);
        var add=new Button{Text="Kaydet",Width=105,Height=32}; add.Click+=(_,_)=>Save(); actions.Controls.Add(add);
        var del=new Button{Text="Seçileni Sil",Width=120,Height=32}; del.Click+=(_,_)=>Delete(); actions.Controls.Add(del);
        form.Controls.Add(fields,0,0); form.Controls.Add(actions,0,1);
        if(user.Role!="Admin"){form.Visible=false; email.Visible=false;}
        Controls.Add(grid);Controls.Add(form);Controls.Add(top); grid.SelectionChanged+=(_,_)=>SelectRow(); Load+=(_,_)=>LoadBooks();
    }
    private void LoadBooks()
    {
        try
        {
            grid.DataSource=controller.List(search.Text.Trim());
            SetHeader("Id","No"); SetHeader("Title","Kitap"); SetHeader("Author","Yazar"); SetHeader("Isbn","ISBN"); SetHeader("Stock","Stok");
        }
        catch(Exception ex){MessageBox.Show("Kitaplar yüklenemedi: "+ex.Message);}
    }
    private void SetHeader(string columnName,string headerText)
    {
        if(grid.Columns[columnName] is DataGridViewColumn column) column.HeaderText=headerText;
    }
    private void SelectRow(){if(grid.CurrentRow?.DataBoundItem is not Book b)return; selectedId=b.Id;title.Text=b.Title;author.Text=b.Author;isbn.Text=b.Isbn;stock.Value=Math.Clamp(b.Stock,0,(int)stock.Maximum);}
    private void Save(){try{controller.Save(new Book{Id=selectedId,Title=title.Text.Trim(),Author=author.Text.Trim(),Isbn=isbn.Text.Trim(),Stock=(int)stock.Value},user);ClearForm();LoadBooks();MessageBox.Show("Kitap kaydedildi.");}catch(Exception ex){MessageBox.Show("Kaydedilemedi: "+ex.Message);}}
    private void Delete(){try{if(MessageBox.Show("Seçilen kitabı silmek istiyor musunuz?","Onay",MessageBoxButtons.YesNo)!=DialogResult.Yes)return;controller.Delete(selectedId,user);ClearForm();LoadBooks();}catch(Exception ex){MessageBox.Show("Silinemedi: "+ex.Message);}}
    private void ClearForm(){selectedId=0;title.Clear();author.Clear();isbn.Clear();stock.Value=0;}
    private void SendEmail(){using var form=new EmailForm();form.ShowDialog(this);}
}
