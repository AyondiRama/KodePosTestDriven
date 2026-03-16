using System; // mengimpor namespace System untuk akses kelas-kelas dasar seperti Console
using System.Collections.Generic; // mengimpor namespace untuk koleksi seperti Dictionary jika diperlukan

public class Program // mendefinisikan kelas Program sebagai kelas utama aplikasi konsol
{ // membuka blok deklarasi kelas Program
    public static void Main() // mendefinisikan method Main sebagai titik masuk (entry point) aplikasi
    { // membuka blok method Main
        KodePos kodePos = new KodePos(); // membuat instance objek KodePos untuk mengakses fungsi pencarian kode pos

        Console.Write("Masukkan nama kelurahan: "); // menampilkan prompt agar user memasukkan nama kelurahan
        string inputKelurahan = Console.ReadLine(); // membaca input dari user dan menyimpannya ke variabel inputKelurahan

        string hasil = kodePos.GetKodePos(inputKelurahan); // memanggil method GetKodePos untuk mendapatkan kode pos berdasarkan nama kelurahan
        Console.WriteLine($"Kode pos untuk {inputKelurahan} adalah: {hasil}"); // menampilkan hasil kode pos ke layar dengan format yang mudah dibaca

        DoorMachine door = new DoorMachine(); // membuat instance objek DoorMachine untuk mensimulasikan state pintu
        door.DisplayState(); // menampilkan state awal pintu (sesuai state awal yang didefinisikan di DoorMachine)

        door.HandleInput("Buka"); // mensimulasikan input "Buka" sehingga pintu akan mencoba berubah menjadi state Terbuka
        door.HandleInput("Kunci"); // mensimulasikan input "Kunci" sehingga pintu akan mencoba berubah menjadi state Terkunci
    } // menutup blok method Main
} // menutup blok kelas Program
