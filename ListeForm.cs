// Öğrenci listesi ekranı: DataGridView burada, ayrı bir ekranda
public class ListeForm : Form
{
    DataGridView grid = new DataGridView();
    TextBox txtAra = Stil.Kutu(32, 168, 300);
    Button btnTum, btnGecti, btnKaldi;
    Label lblToplam, lblGecen, lblKalan, lblOrt, lblAlt;
    string durumFiltre = "";

    public ListeForm()
    {
        Stil.Pencere(this, "Öğrenci Listesi", 1000, 680);
        MinimumSize = new Size(1000, 600);

        Controls.Add(Stil.Etiket("Öğrenci Listesi", 20, true, Stil.Koyu, 32, 20));
        var geri = Stil.Dugme("Ana menü", false, 858, 20, 110);
        var yeni = Stil.Dugme("+ Yeni öğrenci", true, 696, 20, 150);
        geri.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        yeni.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        geri.Click += (s, e) => Close();
        yeni.Click += (s, e) => { using var f = new OgrenciForm(null); f.ShowDialog(); Yenile(); };
        Controls.Add(geri);
        Controls.Add(yeni);

        // Özet kartları
        lblToplam = OzetKarti("Toplam öğrenci", 32, Stil.Koyu);
        lblGecen = OzetKarti("Geçen", 270, Stil.Yesil);
        lblKalan = OzetKarti("Kalan", 508, Stil.Kirmizi);
        lblOrt = OzetKarti("Sınıf ortalaması", 746, Stil.Koyu);

        // Arama ve filtre
        txtAra.PlaceholderText = "Ad veya numara ara";
        txtAra.Height = 30;
        txtAra.TextChanged += (s, e) => Yenile();
        Controls.Add(txtAra);
        btnTum = Stil.Dugme("Tümü", false, 348, 164, 80, 34);
        btnGecti = Stil.Dugme("Geçti", false, 436, 164, 80, 34);
        btnKaldi = Stil.Dugme("Kaldı", false, 524, 164, 80, 34);
        btnTum.Click += (s, e) => { durumFiltre = ""; Yenile(); };
        btnGecti.Click += (s, e) => { durumFiltre = "Geçti"; Yenile(); };
        btnKaldi.Click += (s, e) => { durumFiltre = "Kaldı"; Yenile(); };
        Controls.Add(btnTum);
        Controls.Add(btnGecti);
        Controls.Add(btnKaldi);

        var duzenle = Stil.Dugme("Düzenle", false, 748, 164, 110, 34);
        var sil = Stil.Dugme("Sil", false, 868, 164, 100, 34);
        sil.ForeColor = Stil.Kirmizi;
        duzenle.Click += (s, e) => Duzenle();
        sil.Click += (s, e) => Sil();
        Controls.Add(duzenle);
        Controls.Add(sil);

        // Tablo
        grid.SetBounds(32, 214, 936, 406);
        grid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        grid.ReadOnly = true;
        grid.AllowUserToAddRows = false;
        grid.AllowUserToDeleteRows = false;
        grid.AllowUserToResizeRows = false;
        grid.MultiSelect = false;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.RowHeadersVisible = false;
        grid.BackgroundColor = Color.White;
        grid.BorderStyle = BorderStyle.FixedSingle;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        grid.EnableHeadersVisualStyles = false;
        grid.ColumnHeadersDefaultCellStyle.BackColor = ColorTranslator.FromHtml("#F1F5F9");
        grid.ColumnHeadersDefaultCellStyle.ForeColor = Stil.Koyu;
        grid.ColumnHeadersDefaultCellStyle.Font = Stil.Yazi(10, true);
        grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = ColorTranslator.FromHtml("#F1F5F9");
        grid.ColumnHeadersDefaultCellStyle.SelectionForeColor = Stil.Koyu;
        grid.ColumnHeadersHeight = 40;
        grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        grid.RowTemplate.Height = 36;
        grid.DefaultCellStyle.Font = Stil.Yazi(10);
        grid.DefaultCellStyle.SelectionBackColor = Stil.Secili;
        grid.DefaultCellStyle.SelectionForeColor = Stil.Koyu;
        grid.GridColor = ColorTranslator.FromHtml("#E2E8F0");
        grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        grid.CellFormatting += SatirRenkle;
        grid.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) Duzenle(); };
        Controls.Add(grid);

        lblAlt = Stil.Etiket("", 9, false, Stil.Gri, 32, 636);
        lblAlt.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        Controls.Add(lblAlt);

        Yenile();
    }

    Label OzetKarti(string baslik, int x, Color renk)
    {
        var p = new Panel { Left = x, Top = 72, Width = 222, Height = 80, BackColor = Color.White };
        p.Paint += (s, e) =>
        {
            using var kalem = new Pen(Stil.Kenar);
            e.Graphics.DrawRectangle(kalem, 0, 0, p.Width - 1, p.Height - 1);
        };
        p.Controls.Add(Stil.Etiket(baslik, 9, false, Stil.Gri, 16, 10));
        var deger = Stil.Etiket("0", 20, true, renk, 14, 32);
        p.Controls.Add(deger);
        Controls.Add(p);
        return deger;
    }

    // Geçen öğrenci satırı yeşil, kalan kırmızı görünür
    void SatirRenkle(object? s, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0 || e.CellStyle == null) return;
        var satir = grid.Rows[e.RowIndex];
        if (satir.Selected) return;
        string d = Convert.ToString(satir.Cells["Durum"].Value) ?? "";
        e.CellStyle.BackColor = d == "Geçti" ? Stil.YesilZemin : Stil.KirmiziZemin;
    }

    void Yenile()
    {
        // Özet kartları tüm öğrencilere göre hesaplanır
        var tum = Veri.Listele();
        int gecen = 0;
        double toplamOrt = 0;
        foreach (System.Data.DataRow r in tum.Rows)
        {
            if (Convert.ToString(r["Durum"]) == "Geçti") gecen++;
            toplamOrt += Convert.ToDouble(r["Ortalama"]);
        }
        lblToplam.Text = tum.Rows.Count.ToString();
        lblGecen.Text = gecen.ToString();
        lblKalan.Text = (tum.Rows.Count - gecen).ToString();
        lblOrt.Text = tum.Rows.Count == 0 ? "-" : (toplamOrt / tum.Rows.Count).ToString("0.00");

        // Tablo arama ve filtreye göre dolar
        var dt = Veri.Listele(txtAra.Text.Trim(), durumFiltre);
        grid.DataSource = dt;
        TabloAyarla();
        FiltreRenkleri();
        lblAlt.Text = dt.Rows.Count + " kayıt gösteriliyor · Oranlar: Vize %" + Veri.OVize + ", Final %" + Veri.OFinal + ", Proje %" + Veri.OProje;
    }

    void TabloAyarla()
    {
        if (grid.Columns.Count == 0) return;
        grid.Columns["Id"]!.Visible = false;
        grid.Columns["Vize"]!.DefaultCellStyle.Format = "0.##";
        grid.Columns["Final"]!.DefaultCellStyle.Format = "0.##";
        grid.Columns["Proje"]!.DefaultCellStyle.Format = "0.##";
        grid.Columns["Ortalama"]!.DefaultCellStyle.Format = "0.00";
        grid.Columns["Ortalama"]!.DefaultCellStyle.Font = Stil.Yazi(10, true);
        grid.Columns["Durum"]!.DefaultCellStyle.Font = Stil.Yazi(10, true);
        foreach (var ad in new[] { "Vize", "Final", "Proje", "Ortalama" })
        {
            grid.Columns[ad]!.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            grid.Columns[ad]!.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
        }
        grid.ClearSelection();
        grid.CurrentCell = null;
    }

    void FiltreRenkleri()
    {
        Ayarla(btnTum, durumFiltre == "");
        Ayarla(btnGecti, durumFiltre == "Geçti");
        Ayarla(btnKaldi, durumFiltre == "Kaldı");
    }

    void Ayarla(Button b, bool aktif)
    {
        b.BackColor = aktif ? Stil.Koyu : Color.White;
        b.ForeColor = aktif ? Color.White : Stil.Koyu;
    }

    long? SeciliId()
    {
        if (grid.SelectedRows.Count == 0) return null;
        return Convert.ToInt64(grid.SelectedRows[0].Cells["Id"].Value);
    }

    void Duzenle()
    {
        var id = SeciliId();
        if (id == null) { MessageBox.Show("Önce tablodan bir öğrenci seç."); return; }
        using var f = new OgrenciForm(id);
        f.ShowDialog();
        Yenile();
    }

    void Sil()
    {
        var id = SeciliId();
        if (id == null) { MessageBox.Show("Önce tablodan bir öğrenci seç."); return; }
        if (MessageBox.Show("Bu öğrenci silinsin mi?", "Onay", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
        Veri.Sil(id.Value);
        Yenile();
    }
}
