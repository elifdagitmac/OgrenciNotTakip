using Microsoft.Data.Sqlite;
using System.Data;

public record Ogr(long Id, string Ad, string Soyad, string Numara, double Vize, double Final, double Proje);

// Veri tabanı işlemleri burada toplandı (ekranlar buradan veri alır)
public static class Veri
{
    const string Cs = "Data Source=ogrenci.db";

    public static double OVize = 40, OFinal = 60, OProje = 0;

    static void Calistir(string sql, params (string, object)[] p)
    {
        using var con = new SqliteConnection(Cs);
        con.Open();
        using var cmd = new SqliteCommand(sql, con);
        foreach (var (ad, deger) in p) cmd.Parameters.AddWithValue(ad, deger);
        cmd.ExecuteNonQuery();
    }

    public static void Hazirla()
    {
        Calistir("CREATE TABLE IF NOT EXISTS Ogrenciler(Id INTEGER PRIMARY KEY AUTOINCREMENT, Ad TEXT, Soyad TEXT, Numara TEXT, Vize REAL, Final REAL, Proje REAL DEFAULT 0)");
        ProjeSutunuEkle();
        Calistir("CREATE TABLE IF NOT EXISTS Ayarlar(Ad TEXT PRIMARY KEY, Deger REAL)");
        Calistir("INSERT OR IGNORE INTO Ayarlar(Ad,Deger) VALUES('Vize',40),('Final',60),('Proje',0)");
        OranlariOku();
    }

    // Eski veri tabanında Proje sütunu yoksa ekler
    static void ProjeSutunuEkle()
    {
        bool bulundu = false;
        using (var con = new SqliteConnection(Cs))
        {
            con.Open();
            using var cmd = new SqliteCommand("PRAGMA table_info(Ogrenciler)", con);
            using var r = cmd.ExecuteReader();
            while (r.Read()) if (r.GetString(1) == "Proje") bulundu = true;
        }
        if (!bulundu) Calistir("ALTER TABLE Ogrenciler ADD COLUMN Proje REAL DEFAULT 0");
    }

    static void OranlariOku()
    {
        using var con = new SqliteConnection(Cs);
        con.Open();
        using var cmd = new SqliteCommand("SELECT Ad, Deger FROM Ayarlar", con);
        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            string ad = r.GetString(0);
            double d = r.GetDouble(1);
            if (ad == "Vize") OVize = d;
            else if (ad == "Final") OFinal = d;
            else if (ad == "Proje") OProje = d;
        }
    }

    public static void OranKaydet(double v, double f, double p)
    {
        Calistir("UPDATE Ayarlar SET Deger=@d WHERE Ad='Vize'", ("@d", v));
        Calistir("UPDATE Ayarlar SET Deger=@d WHERE Ad='Final'", ("@d", f));
        Calistir("UPDATE Ayarlar SET Deger=@d WHERE Ad='Proje'", ("@d", p));
        OVize = v; OFinal = f; OProje = p;
    }

    public static double Ortalama(double vize, double final, double proje)
    {
        return Math.Round((vize * OVize + final * OFinal + proje * OProje) / 100.0, 2);
    }

    public static string Durum(double ortalama)
    {
        return ortalama >= 50 ? "Geçti" : "Kaldı";
    }

    // Öğrencileri listeler. ara: ad/soyad/numara araması, durum: "" (hepsi), "Geçti" veya "Kaldı"
    public static DataTable Listele(string ara = "", string durum = "")
    {
        var dt = new DataTable();
        dt.Columns.Add("Id", typeof(long));
        dt.Columns.Add("Ad", typeof(string));
        dt.Columns.Add("Soyad", typeof(string));
        dt.Columns.Add("Numara", typeof(string));
        dt.Columns.Add("Vize", typeof(double));
        dt.Columns.Add("Final", typeof(double));
        dt.Columns.Add("Proje", typeof(double));
        dt.Columns.Add("Ortalama", typeof(double));
        dt.Columns.Add("Durum", typeof(string));

        using var con = new SqliteConnection(Cs);
        con.Open();
        using var cmd = new SqliteCommand("SELECT Id, Ad, Soyad, Numara, Vize, Final, Proje FROM Ogrenciler ORDER BY Id", con);
        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            long id = r.GetInt64(0);
            string ad = r.IsDBNull(1) ? "" : r.GetString(1);
            string soyad = r.IsDBNull(2) ? "" : r.GetString(2);
            string numara = r.IsDBNull(3) ? "" : Convert.ToString(r.GetValue(3)) ?? "";
            double vize = r.IsDBNull(4) ? 0 : r.GetDouble(4);
            double fin = r.IsDBNull(5) ? 0 : r.GetDouble(5);
            double proje = r.IsDBNull(6) ? 0 : r.GetDouble(6);
            double ort = Ortalama(vize, fin, proje);
            string d = Durum(ort);

            if (ara != "")
            {
                bool eslesti = (ad + " " + soyad).Contains(ara, StringComparison.CurrentCultureIgnoreCase)
                               || numara.Contains(ara, StringComparison.CurrentCultureIgnoreCase);
                if (!eslesti) continue;
            }
            if (durum != "" && d != durum) continue;

            dt.Rows.Add(id, ad, soyad, numara, vize, fin, proje, ort, d);
        }
        return dt;
    }

    public static Ogr? Getir(long id)
    {
        using var con = new SqliteConnection(Cs);
        con.Open();
        using var cmd = new SqliteCommand("SELECT Id, Ad, Soyad, Numara, Vize, Final, Proje FROM Ogrenciler WHERE Id=@id", con);
        cmd.Parameters.AddWithValue("@id", id);
        using var r = cmd.ExecuteReader();
        if (!r.Read()) return null;
        return new Ogr(
            r.GetInt64(0),
            r.IsDBNull(1) ? "" : r.GetString(1),
            r.IsDBNull(2) ? "" : r.GetString(2),
            r.IsDBNull(3) ? "" : Convert.ToString(r.GetValue(3)) ?? "",
            r.IsDBNull(4) ? 0 : r.GetDouble(4),
            r.IsDBNull(5) ? 0 : r.GetDouble(5),
            r.IsDBNull(6) ? 0 : r.GetDouble(6));
    }

    public static void Ekle(string ad, string soyad, string numara, double vize, double fin, double proje)
    {
        Calistir("INSERT INTO Ogrenciler(Ad,Soyad,Numara,Vize,Final,Proje) VALUES(@a,@s,@n,@v,@f,@p)",
            ("@a", ad), ("@s", soyad), ("@n", numara), ("@v", vize), ("@f", fin), ("@p", proje));
    }

    public static void Guncelle(long id, string ad, string soyad, string numara, double vize, double fin, double proje)
    {
        Calistir("UPDATE Ogrenciler SET Ad=@a,Soyad=@s,Numara=@n,Vize=@v,Final=@f,Proje=@p WHERE Id=@id",
            ("@a", ad), ("@s", soyad), ("@n", numara), ("@v", vize), ("@f", fin), ("@p", proje), ("@id", id));
    }

    public static void Sil(long id)
    {
        Calistir("DELETE FROM Ogrenciler WHERE Id=@id", ("@id", id));
    }
}
