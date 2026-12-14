using Microsoft.Data.Sqlite;

public class Form1 : Form
{
    string cs = "Data Source=ogrenci.db";
    TextBox txtAd = new(), txtSoyad = new(), txtNo = new(), txtVize = new(), txtFinal = new(), txtProje = new();
    TextBox oranVize = new(), oranFinal = new(), oranProje = new();
    DataGridView grid = new();
    int seciliId = -1;
    double ovize = 40, ofinal = 60, oproje = 0;

    public Form1()
    {
        Text = "Öğrenci Not Takip Sistemi";
        Width = 930; Height = 660;
        StartPosition = FormStartPosition.CenterScreen;

        string[] etiket = { "Ad", "Soyad", "Numara", "Vize", "Final", "Proje" };
        TextBox[] kutu = { txtAd, txtSoyad, txtNo, txtVize, txtFinal, txtProje };
        for (int i = 0; i < 6; i++)
        {
            Controls.Add(new Label { Text = etiket[i], Left = 20, Top = 22 + i * 35, Width = 70 });
            kutu[i].SetBounds(100, 19 + i * 35, 150, 25);
            Controls.Add(kutu[i]);
        }

        Buton("Ekle", 240, Ekle);
        Buton("Güncelle", 275, Guncelle);
        Buton("Sil", 310, Sil);
        Buton("Temizle", 345, Temizle);

        Controls.Add(new Label { Text = "Not oranları (%) - toplam 100", Left = 20, Top = 395, Width = 255 });
        string[] oetiket = { "Vize %", "Final %", "Proje %" };
        TextBox[] okutu = { oranVize, oranFinal, oranProje };
        for (int i = 0; i < 3; i++)
        {
            Controls.Add(new Label { Text = oetiket[i], Left = 20, Top = 427 + i * 35, Width = 70 });
            okutu[i].SetBounds(100, 424 + i * 35, 150, 25);
            Controls.Add(okutu[i]);
        }
        Buton("Oranları Kaydet", 530, OranKaydet);

        grid.SetBounds(280, 20, 620, 580);
        grid.ReadOnly = true;
        grid.AllowUserToAddRows = false;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        grid.CellClick += GridTikla;
        Controls.Add(grid);

        Calistir("CREATE TABLE IF NOT EXISTS Ogrenciler(Id INTEGER PRIMARY KEY AUTOINCREMENT, Ad TEXT, Soyad TEXT, Numara TEXT, Vize REAL, Final REAL, Proje REAL DEFAULT 0)");
        ProjeSutunuEkle();
        Calistir("CREATE TABLE IF NOT EXISTS Ayarlar(Ad TEXT PRIMARY KEY, Deger REAL)");
        Calistir("INSERT OR IGNORE INTO Ayarlar(Ad,Deger) VALUES('Vize',40),('Final',60),('Proje',0)");
        OranlariOku();
        Listele();
    }

    // Eski veri tabanında Proje sütunu yoksa ekler
    void ProjeSutunuEkle()
    {
        bool bulundu = false;
        using (var con = new SqliteConnection(cs))
        {
            con.Open();
            using var cmd = new SqliteCommand("PRAGMA table_info(Ogrenciler)", con);
            using var r = cmd.ExecuteReader();
            while (r.Read()) if (r.GetString(1) == "Proje") bulundu = true;
        }
        if (!bulundu) Calistir("ALTER TABLE Ogrenciler ADD COLUMN Proje REAL DEFAULT 0");
    }

    void OranlariOku()
    {
        using var con = new SqliteConnection(cs);
        con.Open();
        using var cmd = new SqliteCommand("SELECT Ad, Deger FROM Ayarlar", con);
        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            string ad = r.GetString(0);
            double d = r.GetDouble(1);
            if (ad == "Vize") ovize = d;
            else if (ad == "Final") ofinal = d;
            else if (ad == "Proje") oproje = d;
        }
        oranVize.Text = ovize.ToString();
        oranFinal.Text = ofinal.ToString();
        oranProje.Text = oproje.ToString();
    }

    void OranKaydet(object? s, EventArgs e)
    {
        if (!double.TryParse(oranVize.Text, out var v) || !double.TryParse(oranFinal.Text, out var f)
            || !double.TryParse(oranProje.Text, out var p) || v < 0 || f < 0 || p < 0)
        { MessageBox.Show("Oranlar 0 veya daha büyük sayı olmalı."); return; }
        if (Math.Abs(v + f + p - 100) > 0.001)
        { MessageBox.Show("Oranların toplamı 100 olmalı."); return; }
        Calistir("UPDATE Ayarlar SET Deger=@d WHERE Ad='Vize'", ("@d", v));
        Calistir("UPDATE Ayarlar SET Deger=@d WHERE Ad='Final'", ("@d", f));
        Calistir("UPDATE Ayarlar SET Deger=@d WHERE Ad='Proje'", ("@d", p));
        ovize = v; ofinal = f; oproje = p;
        Listele();
        MessageBox.Show("Oranlar kaydedildi.");
    }

    void Buton(string yazi, int top, EventHandler olay)
    {
        var b = new Button { Text = yazi, Left = 100, Top = top, Width = 150, Height = 30 };
        b.Click += olay;
        Controls.Add(b);
    }

    void Calistir(string sql, params (string, object)[] p)
    {
        using var con = new SqliteConnection(cs);
        con.Open();
        using var cmd = new SqliteCommand(sql, con);
        foreach (var (ad, deger) in p) cmd.Parameters.AddWithValue(ad, deger);
        cmd.ExecuteNonQuery();
    }

    void Listele()
    {
        using var con = new SqliteConnection(cs);
        con.Open();
        string sql = @"SELECT Id, Ad, Soyad, Numara, Vize, Final, Proje,
                       ROUND((Vize*@ov+Final*@of+Proje*@op)/100.0,2) AS Ortalama,
                       CASE WHEN (Vize*@ov+Final*@of+Proje*@op)/100.0>=50 THEN 'Geçti' ELSE 'Kaldı' END AS Durum
                       FROM Ogrenciler";
        using var cmd = new SqliteCommand(sql, con);
        cmd.Parameters.AddWithValue("@ov", ovize);
        cmd.Parameters.AddWithValue("@of", ofinal);
        cmd.Parameters.AddWithValue("@op", oproje);
        var dt = new System.Data.DataTable();
        dt.Load(cmd.ExecuteReader());
        grid.DataSource = dt;
    }

    bool Kontrol(out double vize, out double fin, out double proje)
    {
        vize = fin = proje = 0;
        if (txtAd.Text == "" || txtSoyad.Text == "" || txtNo.Text == "")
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

    void Ekle(object? s, EventArgs e)
    {
        if (!Kontrol(out var v, out var f, out var p)) return;
        Calistir("INSERT INTO Ogrenciler(Ad,Soyad,Numara,Vize,Final,Proje) VALUES(@a,@s,@n,@v,@f,@p)",
            ("@a", txtAd.Text), ("@s", txtSoyad.Text), ("@n", txtNo.Text), ("@v", v), ("@f", f), ("@p", p));
        Listele(); Temizle(null, EventArgs.Empty);
    }

    void Guncelle(object? s, EventArgs e)
    {
        if (seciliId < 0) { MessageBox.Show("Önce tablodan bir öğrenci seç."); return; }
        if (!Kontrol(out var v, out var f, out var p)) return;
        Calistir("UPDATE Ogrenciler SET Ad=@a,Soyad=@s,Numara=@n,Vize=@v,Final=@f,Proje=@p WHERE Id=@id",
            ("@a", txtAd.Text), ("@s", txtSoyad.Text), ("@n", txtNo.Text), ("@v", v), ("@f", f), ("@p", p), ("@id", seciliId));
        Listele(); Temizle(null, EventArgs.Empty);
    }

    void Sil(object? s, EventArgs e)
    {
        if (seciliId < 0) { MessageBox.Show("Önce tablodan bir öğrenci seç."); return; }
        if (MessageBox.Show("Silinsin mi?", "Onay", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
        Calistir("DELETE FROM Ogrenciler WHERE Id=@id", ("@id", seciliId));
        Listele(); Temizle(null, EventArgs.Empty);
    }

    void Temizle(object? s, EventArgs e)
    {
        foreach (var k in new[] { txtAd, txtSoyad, txtNo, txtVize, txtFinal, txtProje }) k.Clear();
        seciliId = -1;
    }

    void GridTikla(object? s, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0) return;
        var r = grid.Rows[e.RowIndex];
        seciliId = Convert.ToInt32(r.Cells["Id"].Value);
        txtAd.Text = r.Cells["Ad"].Value?.ToString();
        txtSoyad.Text = r.Cells["Soyad"].Value?.ToString();
        txtNo.Text = r.Cells["Numara"].Value?.ToString();
        txtVize.Text = r.Cells["Vize"].Value?.ToString();
        txtFinal.Text = r.Cells["Final"].Value?.ToString();
        txtProje.Text = r.Cells["Proje"].Value?.ToString();
    }
}
