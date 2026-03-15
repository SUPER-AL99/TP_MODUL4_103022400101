public class KodePos
{
    public string getKodePos(string kelurahan)
    {
        // Menyimpan data dalam bentuk "tabel" menggunakan array
        string[] tabelKelurahan = { "Batununggal", "Kujangsari", "Mengger", "Wates", "Cijaura", "Jatisari", "Margasari", "Sekejati", "Kebonwaru", "Maleer" };
        string[] tabelKodePos = { "40266", "40287", "40267", "40256", "40287", "40286", "40286", "40286", "40272", "40274" };

        // Mencari kelurahan yang diinputkan di dalam tabel
        for (int i = 0; i < tabelKelurahan.Length; i++)
        {
            if (tabelKelurahan[i] == kelurahan)
            {
                return tabelKodePos[i];
            }
        }

        return "Kode Pos tidak ditemukan";
    }
}