// Kelas: SI-26-09
// Kelompok: 07
// Anggota Kelompok:
// 1. Raka Pratama Putra Wibowo (110012600033)
// 2. Airin Helya Sondari Daulay (110012600155)
// 3. Adinda Abigail Purnomo (110012600316)
// 4. Rafif Azka Fadhilah (110012600200)
// 5. Evaluna Atwinda Diva Luawo (110012600390)

class Program
{
    static void Main(string[] args_0907)
    {
        try
        {
            DataRute.IsiDataAwal();
 
            bool aplikasiBerjalan_0907 = true;
 
            while (aplikasiBerjalan_0907)
            {
                Console.Clear();
                Console.WriteLine("୨୧୨୧୨୧୨୧୨୧୨୧୨୧୨୧୨୧୨୧୨୧୨୧୨୧୨୧୨୧୨୧୨୧୨୧୨୧୨୧୨୧୨୧୨୧୨୧୨୧୨୧");
                Console.WriteLine("                 UNICOMMUTE                     ");
                Console.WriteLine("୨୧୨୧୨୧୨୧୨୧୨୧୨୧୨୧୨୧୨୧୨୧୨୧୨୧୨୧୨୧୨୧୨୧୨୧୨୧୨୧୨୧୨୧୨୧୨୧୨୧୨୨୧");
                Console.WriteLine("Sistem Pencarian Rute Transportasi");
 
                string role_0907 = ModulLogin.Login();
 
                if (role_0907 == "Mahasiswa")
                {
                    ModulMahasiswa.Menu();
                }
                else if (role_0907 == "Admin")
                {
                    bool kembali_0907 = false;
 
                    while (!kembali_0907)
                    {
                        Console.Clear();
                        Console.WriteLine("୨୧୨୧୨୧୨୧୨୧୨୧୨୧୨୧୨୧୨୧୨୧୨୧୨୧୨୧୨୧୨୧୨୧୨୧୨୧୨୧୨୧୨୧୨୧୨୧୨୧୨୧");
                        Console.WriteLine("                   MENU ADMIN                 ");
                        Console.WriteLine("୨୧୨୧୨୧୨୧୨୧୨୧୨୧୨୧୨୧୨୧୨୧୨୧୨୧୨୧୨୧୨୧୨୧୨୧୨୧୨୧୨୧୨୧୨୧୨୧୨୧୨୧");
                        Console.WriteLine("1. Tambah dan Lihat Rute");
                        Console.WriteLine("2. Ubah dan Hapus Rute");
                        Console.WriteLine("3. Logout");
 
                        int pilihan_0907 = InputHelper.InputAngka("Pilih menu: ", 1, 3);
 
                        switch (pilihan_0907)
                        {
                            case 1:
                                ModulAdminTambahLihat.Menu();
                                break;
 
                            case 2:
                                ModulAdminUbahHapus.Menu();
                                break;
 
                            case 3:
                                kembali_0907 = true;
                                break;
                        }
                    }
                }
                else
                {
                    Console.WriteLine("Login tidak berhasil.");
                }
 
                string ulang_0907 = InputHelper.InputTeks(
                    "Kembali ke halaman login? (y/n): "
                ).ToLower();
 
                if (ulang_0907 != "y")
                    aplikasiBerjalan_0907 = false;
            }
 
            Console.WriteLine("Terima kasih telah menggunakan UniCommute!");
        }
        catch (Exception ex_0907)
        {
            Console.WriteLine("Aplikasi mengalami kesalahan: " + ex_0907.Message);
        }
        finally
        {
            Console.WriteLine("Aplikasi selesai dijalankan.");
        }
    }
}