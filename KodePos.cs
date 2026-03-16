using System; // mengimpor namespace System untuk jenis dasar dan utilitas umum
using System.Collections.Generic; // mengimpor namespace untuk menggunakan Dictionary sebagai struktur tabel

public class KodePos // mendefinisikan kelas KodePos yang akan menyimpan tabel kode pos dan menyediakan method pencarian
{ // membuka blok kelas KodePos
    private readonly Dictionary<string, string> table; // deklarasi field privat untuk menyimpan pasangan kelurahan->kode pos

    public KodePos() // konstruktor kelas KodePos yang akan menginisialisasi tabel kode pos
    { // membuka blok konstruktor
        table = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase); // membuat Dictionary yang mengabaikan besar/kecil huruf saat mencari

        table["Batununggal"] = "40266"; // menambahkan entri: Batununggal -> 40266
        table["Kujangsari"] = "40287"; // menambahkan entri: Kujangsari -> 40287
        table["Mengger"] = "40267"; // menambahkan entri: Mengger -> 40267
        table["Wates"] = "40256"; // menambahkan entri: Wates -> 40256
        table["Cijaura"] = "40287"; // menambahkan entri: Cijaura -> 40287
        table["Jatisari"] = "40286"; // menambahkan entri: Jatisari -> 40286
        table["Margasari"] = "40286"; // menambahkan entri: Margasari -> 40286
        table["Sekejati"] = "40286"; // menambahkan entri: Sekejati -> 40286
        table["Kebonwaru"] = "40272"; // menambahkan entri: Kebonwaru -> 40272
        table["Maleer"] = "40274"; // menambahkan entri: Maleer -> 40274
        table["Samoja"] = "40273"; // menambahkan entri: Samoja -> 40273
    } // menutup blok konstruktor

    public string GetKodePos(string kelurahan) // mendefinisikan method publik untuk mengambil kode pos berdasarkan nama kelurahan
    { // membuka blok method GetKodePos
        if (kelurahan == null) // memeriksa apakah input null untuk menghindari exception saat pemanggilan Trim
        { // membuka blok if null
            return "Kelurahan tidak valid"; // mengembalikan pesan kesalahan jika input null
        } // menutup blok if null

        string key = kelurahan.Trim(); // menghapus spasi di awal/akhir input untuk normalisasi pencarian

        if (table.TryGetValue(key, out string kode)) // mencoba mencari nilai di Dictionary dengan metode TryGetValue yang aman
        { // membuka blok ketika entri ditemukan
            return kode; // mengembalikan kode pos yang ditemukan untuk kelurahan tersebut
        } // menutup blok ketika entri ditemukan
        else // cabang ketika entri tidak ditemukan di Dictionary
        { // membuka blok else
            return "Tidak ditemukan"; // mengembalikan pesan bahwa kelurahan tidak ada di tabel
        } // menutup blok else
    } // menutup blok method GetKodePos
} // menutup blok kelas KodePos
