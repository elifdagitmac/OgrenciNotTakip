// Öğrenci ekleme ve düzenleme ekranı (id boşsa ekleme, doluysa düzenleme)
public class OgrenciForm : Form
{
    long? duzenlenenId;
    TextBox txtAd = Stil.Kutu(180, 84, 300);
    TextBox txtSoyad = Stil.Kutu(180, 132, 300);
    TextBox txtNo = Stil.Kutu(180, 180, 300);
    TextBox txtVize = Stil.Kutu(180, 228, 300);
    TextBox txtFinal = Stil.Kutu(180, 276, 300);
    TextBox txtProje = Stil.Kutu(180, 324, 300);
    Label lblOrtalama = Stil.Etiket("", 12, true, Stil.Gri, 32, 380);

    public OgrenciForm(long? id)
    {
        duzenlenenId = id;
        Stil.Pencere(this, id == null ? "Öğrenci Ekle" : "Öğrenciyi Düzenle", 540, 520);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;

        Controls.Add(Stil.Etiket(id == null ? "Yeni öğrenci ekle" : "Öğrenciyi düzenle", 18, true, Stil.Koyu, 32, 24));

        string[] etiket = { "Ad", "Soyad", "Numara", "Vize", "Final", "Proje" };
        TextBox[] kutu = { txtAd, txtSoyad, txtNo, txtVize, txtFinal, txtProje };
        for (int i = 0; i < 6; i++)
        {
            Controls.Add(Stil.Etiket(etiket[i], 11, false, Stil.Koyu, 32, 88 + i * 48));
            Controls.Add(kutu[i]);
        }
        Controls.Add(lblOrtalama);

        var kaydet = Stil.Dugme(id == null ? "Kaydet" : "Güncelle", true, 180, 440, 140);
        var vazgec = Stil.Dugme("Vazgeç", false, 336, 440, 140);
        kaydet.Click += Kaydet;
        vazgec.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };
        Controls.Add(kaydet);
        Controls.Add(vazgec);
        AcceptButton = kaydet;
        CancelButton = vazgec;

        if (id != null)
        {
            var o = Veri.Getir(id.Value);
            if (o != null)
            {
                txtAd.Text = o.Ad;
                txtSoyad.Text = o.Soyad;
                txtNo.Text = o.Numara;
                txtVize.Text = o.Vize.ToString();
                txtFinal.Text = o.Final.ToString();
                txtProje.Text = o.Proje.ToString();
            }
        }

        // Notlar değişince ortalama anında hesaplanır
        txtVize.TextChanged += (s, e) => OrtalamaGoster();
        txtFinal.TextChanged += (s, e) => OrtalamaGoster();
        txtProje.TextChanged += (s, e) => OrtalamaGoster();
        OrtalamaGoster();
    }

    void OrtalamaGoster()
    {
        double.TryParse(txtVize.Text, out var v);
        double.TryParse(txtFinal.Text, out var f);
        double.TryParse(txtProje.Text, out var p);
        double ort = Veri.Ortalama(v, f, p);
        string durum = Veri.Durum(ort);
        lblOrtalama.Text = "Hesaplanan ortalama: " + ort.ToString("0.00") + "  (" + durum + ")";
        lblOrtalama.ForeColor = durum == "Geçti" ? Stil.Yesil : Stil.Kirmizi;
    }

    bool Kontrol(out double vize, out double fin, out double proje)
    {
        vize = fin = proje = 0;
        if (txtAd.Text.Trim() == "" || txtSoyad.Text.Trim() == "" || txtNo.Text.Trim() == "")
        { MessageBox.Show("Ad, soyad ve numara boş olamaz."); return false; }
        var harfler = new System.Text.RegularExpressions.Regex(@"^[\p{L} ]+$");
        if (!harfler.IsMatch(txtAd.Text.Trim()))
        { MessageBox.Show("Ad sadece harflerden oluşmalı."); return false; }
        if (!harfler.IsMatch(txtSoyad.Text.Trim()))
        { MessageBox.Show("Soyad sadece harflerden oluşmalı."); return false; }
        if (!double.TryParse(txtVize.Text, out vize) || !double.TryParse(txtFinal.Text, out fin)
            || !double.TryParse(txtProje.Text, out proje)
            || vize < 0 || vize > 100 || fin < 0 || fin > 100 || proje < 0 || proje > 100)
        { MessageBox.Show("Notlar 0 ile 100 arasında sayı olmalı."); return false; }
        return true;
    }

    void Kaydet(object? s, EventArgs e)
    {
        if (!Kontrol(out var v, out var f, out var p)) return;
        if (duzenlenenId == null)
            Veri.Ekle(txtAd.Text.Trim(), txtSoyad.Text.Trim(), txtNo.Text.Trim(), v, f, p);
        else
            Veri.Guncelle(duzenlenenId.Value, txtAd.Text.Trim(), txtSoyad.Text.Trim(), txtNo.Text.Trim(), v, f, p);
        DialogResult = DialogResult.OK;
        Close();
    }
}
