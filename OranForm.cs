// Not oranlarını (vize / final / proje yüzdesi) ayarlama ekranı
public class OranForm : Form
{
    TextBox txtVize = Stil.Kutu(160, 100, 120);
    TextBox txtFinal = Stil.Kutu(160, 148, 120);
    TextBox txtProje = Stil.Kutu(160, 196, 120);
    Label lblToplam = Stil.Etiket("", 12, true, Stil.Gri, 32, 252);

    public OranForm()
    {
        Stil.Pencere(this, "Not Oranları", 520, 420);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;

        Controls.Add(Stil.Etiket("Not oranlarını ayarla", 18, true, Stil.Koyu, 32, 24));
        Controls.Add(Stil.Etiket("Üç oranın toplamı 100 olmalı", 10, false, Stil.Gri, 34, 60));

        string[] etiket = { "Vize %", "Final %", "Proje %" };
        TextBox[] kutu = { txtVize, txtFinal, txtProje };
        for (int i = 0; i < 3; i++)
        {
            Controls.Add(Stil.Etiket(etiket[i], 11, false, Stil.Koyu, 32, 104 + i * 48));
            Controls.Add(kutu[i]);
            kutu[i].TextChanged += (s, e) => ToplamGoster();
        }
        Controls.Add(lblToplam);
        Controls.Add(Stil.Etiket("Ortalama = (vize × vize% + final × final% + proje × proje%) ÷ 100", 9, false, Stil.Gri, 32, 292));

        var kaydet = Stil.Dugme("Oranları Kaydet", true, 32, 340, 180);
        var vazgec = Stil.Dugme("Vazgeç", false, 228, 340, 120);
        kaydet.Click += Kaydet;
        vazgec.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };
        Controls.Add(kaydet);
        Controls.Add(vazgec);
        AcceptButton = kaydet;
        CancelButton = vazgec;

        txtVize.Text = Veri.OVize.ToString();
        txtFinal.Text = Veri.OFinal.ToString();
        txtProje.Text = Veri.OProje.ToString();
        ToplamGoster();
    }

    void ToplamGoster()
    {
        double.TryParse(txtVize.Text, out var v);
        double.TryParse(txtFinal.Text, out var f);
        double.TryParse(txtProje.Text, out var p);
        double toplam = v + f + p;
        bool tamam = Math.Abs(toplam - 100) < 0.001;
        lblToplam.Text = tamam ? "Toplam 100, kaydedebilirsin" : "Toplam " + toplam + " (100 olmalı)";
        lblToplam.ForeColor = tamam ? Stil.Yesil : Stil.Kirmizi;
    }

    void Kaydet(object? s, EventArgs e)
    {
        if (!double.TryParse(txtVize.Text, out var v) || !double.TryParse(txtFinal.Text, out var f)
            || !double.TryParse(txtProje.Text, out var p) || v < 0 || f < 0 || p < 0)
        { MessageBox.Show("Oranlar 0 veya daha büyük sayı olmalı."); return; }
        if (Math.Abs(v + f + p - 100) > 0.001)
        { MessageBox.Show("Oranların toplamı 100 olmalı."); return; }
        Veri.OranKaydet(v, f, p);
        MessageBox.Show("Oranlar kaydedildi.");
        DialogResult = DialogResult.OK;
        Close();
    }
}
