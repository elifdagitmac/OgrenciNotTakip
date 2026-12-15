// Tüm ekranların ortak renkleri ve hazır kontrol üreticileri
public static class Stil
{
    public static readonly Color Ana = ColorTranslator.FromHtml("#0F766E");
    public static readonly Color Koyu = ColorTranslator.FromHtml("#0F172A");
    public static readonly Color Gri = ColorTranslator.FromHtml("#475569");
    public static readonly Color Zemin = ColorTranslator.FromHtml("#F4F6F8");
    public static readonly Color Kenar = ColorTranslator.FromHtml("#CBD5E1");
    public static readonly Color YesilZemin = ColorTranslator.FromHtml("#DCFCE7");
    public static readonly Color KirmiziZemin = ColorTranslator.FromHtml("#FEE2E2");
    public static readonly Color Yesil = ColorTranslator.FromHtml("#166534");
    public static readonly Color Kirmizi = ColorTranslator.FromHtml("#991B1B");
    public static readonly Color Secili = ColorTranslator.FromHtml("#99F6E4");

    public static Font Yazi(float boyut, bool kalin = false)
    {
        return new Font("Segoe UI", boyut, kalin ? FontStyle.Bold : FontStyle.Regular);
    }

    public static Label Etiket(string metin, float boyut, bool kalin, Color renk, int x, int y)
    {
        return new Label
        {
            Text = metin, AutoSize = true, Font = Yazi(boyut, kalin),
            ForeColor = renk, BackColor = Color.Transparent, Left = x, Top = y
        };
    }

    public static Button Dugme(string metin, bool ana, int x, int y, int w, int h = 40)
    {
        var b = new Button
        {
            Text = metin, Left = x, Top = y, Width = w, Height = h,
            FlatStyle = FlatStyle.Flat, Font = Yazi(10, true), Cursor = Cursors.Hand,
            UseVisualStyleBackColor = false
        };
        if (ana)
        {
            b.BackColor = Ana;
            b.ForeColor = Color.White;
            b.FlatAppearance.BorderSize = 0;
        }
        else
        {
            b.BackColor = Color.White;
            b.ForeColor = Koyu;
            b.FlatAppearance.BorderColor = Kenar;
        }
        return b;
    }

    public static TextBox Kutu(int x, int y, int w)
    {
        return new TextBox { Left = x, Top = y, Width = w, Font = Yazi(11), BorderStyle = BorderStyle.FixedSingle };
    }

    public static void Pencere(Form f, string baslik, int w, int h)
    {
        f.Text = baslik;
        f.ClientSize = new Size(w, h);
        f.StartPosition = FormStartPosition.CenterScreen;
        f.BackColor = Zemin;
        f.Font = Yazi(10);
        try { f.Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath); } catch { }
    }
}
