using System; // mengimpor namespace System untuk akses Console dan utilitas dasar

public class DoorMachine // mendefinisikan kelas DoorMachine yang akan mengimplementasikan state machine untuk pintu
{ // membuka blok kelas DoorMachine
    private enum State // mendefinisikan enumerasi lokal untuk merepresentasikan state-state pintu
    { // membuka blok enum State
        Terkunci, // nilai enum untuk state terkunci
        Terbuka // nilai enum untuk state terbuka
    } // menutup blok enum State

    private State currentState; // deklarasi field untuk menyimpan state saat ini dari pintu

    public DoorMachine() // konstruktor kelas DoorMachine yang menginisialisasi state awal
    { // membuka blok konstruktor
        currentState = State.Terkunci; // mengatur state awal menjadi Terkunci sesuai spesifikasi
    } // menutup blok konstruktor

    public void HandleInput(string input) // method publik untuk menerima input dan melakukan transisi state sesuai aturan
    { // membuka blok method HandleInput
        if (string.Equals(input, "Buka", StringComparison.OrdinalIgnoreCase)) // memeriksa apakah input sama dengan "Buka" tanpa memperhatikan huruf besar/kecil
        { // membuka blok kondisi Buka
            if (currentState == State.Terkunci) // jika state saat ini adalah Terkunci
            { // membuka blok ketika kondisi terpenuhi
                currentState = State.Terbuka; // melakukan transisi state menjadi Terbuka
            } // menutup blok ketika kondisi terpenuhi
        } // menutup blok kondisi Buka
        else if (string.Equals(input, "Kunci", StringComparison.OrdinalIgnoreCase)) // memeriksa apakah input sama dengan "Kunci" tanpa memperhatikan huruf besar/kecil
        { // membuka blok kondisi Kunci
            if (currentState == State.Terbuka) // jika state saat ini adalah Terbuka
            { // membuka blok ketika kondisi terpenuhi
                currentState = State.Terkunci; // melakukan transisi state menjadi Terkunci
            } // menutup blok ketika kondisi terpenuhi
        } // menutup blok kondisi Kunci

        DisplayState(); // setelah memproses input, menampilkan state pintu saat ini ke console
    } // menutup blok method HandleInput

    public void DisplayState() // method publik untuk menampilkan status pintu berdasarkan state saat ini
    { // membuka blok method DisplayState
        if (currentState == State.Terkunci) // jika state saat ini adalah Terkunci
        { // membuka blok kondisi Terkunci
            Console.WriteLine("Pintu terkunci"); // menampilkan teks "Pintu terkunci" sesuai spesifikasi
        } // menutup blok kondisi Terkunci
        else // jika state bukan Terkunci maka diasumsikan Terbuka
        { // membuka blok kondisi Terbuka
            Console.WriteLine("Pintu tidak terkunci"); // menampilkan teks "Pintu tidak terkunci" sesuai spesifikasi
        } // menutup blok kondisi Terbuka
    } // menutup blok method DisplayState
} // menutup blok kelas DoorMachine
