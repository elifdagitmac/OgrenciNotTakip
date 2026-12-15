// Ana menü: diğer ekranlara buradan geçilir
public class Form1 : Form
{
    public Form1()
    {
        Stil.Pencere(this, "Öğrenci Not Takip Sistemi", 860, 460);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;

        Controls.Add(Stil.Etiket("Öğrenci Not Takip Sistemi", 22, true, Stil.Koyu, 48, 36));
        Controls.Add(Stil.Etiket("Piri Reis Üniversitesi · Görsel Programlama", 11, false, Stil.Gri, 50, 84));

        Controls.Add(Kart("Öğrenci Ekle", "Yeni öğrenci ve notlarını kaydet", 48, 140, () => Ac(new OgrenciForm(null))));
        Controls.Add(Kart("Öğrenci Listesi", "Tüm öğrencileri ve ortalamaları gör", 452, 140, () => Ac(new ListeForm())));
        Controls.Add(Kart("Not Oranları", "Vize, final ve proje yüzdelerini ayarla", 48, 284, () => Ac(new OranForm())));
        Controls.Add(Kart("Çıkış", "Uygulamayı kapat", 452, 284, () => Close()));
    }

    // Seçilen ekranı açar, menüyü gizler; ekran kapanınca menü geri gelir
    void Ac(Form ekran)
    {
        Hide();
        ekran.ShowDialog();
        ekran.Dispose();
        Show();
    }

    Panel Kart(string baslik, string aciklama, int x, int y, Action tikla)
    {
        var p = new Panel { Left = x, Top = y, Width = 360, Height = 120, BackColor = Color.White, Cursor = Cursors.Hand };
        p.Paint += (s, e) =>
        {
            using var kalem = new Pen(Stil.Kenar);
            e.Graphics.DrawRectangle(kalem, 0, 0, p.Width - 1, p.Height - 1);
        };
        var t = Stil.Etiket(baslik, 15, true, Stil.Koyu, 24, 28);
        var d = Stil.Etiket(aciklama, 10, false, Stil.Gri, 26, 68);
        p.Controls.Add(t);
        p.Controls.Add(d);
        foreach (Control c in new Control[] { p, t, d })
        {
            c.Cursor = Cursors.Hand;
            c.Click += (s, e) => tikla();
        }
        return p;
    }
}
