// Kelas: SI-26-09
// Kelompok: 07
// Anggota Kelompok:
// 1. Raka Pratama Putra Wibowo (110012600033)
// 2. Airin Helya Sondari Daulay (110012600155)
// 3. Adinda Abigail Purnomo (110012600316)
// 4. Rafif Azka Fadhilah (110012600200)
// 5. Evaluna Atwinda Diva Luawo (110012600390)

using System;
 
public static class ModulAdminUbahHapus
{
    public static void Menu()
    {
        bool keluar_0907 = false;
 
        while (!keluar_0907)
        {
            Console.Clear();
            Console.WriteLine("========== ADMIN: UBAH & HAPUS ==========");
            Console.WriteLine("1. Ubah Rute");
            Console.WriteLine("2. Hapus Rute");
            Console.WriteLine("3. Kembali");
 
            int pilihan_0907 = InputHelper.InputAngka("Pilih menu: ", 1, 3);
 
            switch (pilihan_0907)
            {
                case 1: InputHelper.JalankanAman(UbahRute); break;
                case 2: InputHelper.JalankanAman(HapusRute); break;
                case 3: keluar_0907 = true; break;
            }
        }
    }
 
    public static void UbahRute()
    {
        try
        {
            Console.WriteLine("\n========== UBAH RUTE ==========");
            DataRute.TampilkanDaftarRute();
 
            int id_0907 = InputHelper.InputAngka("Masukkan ID rute yang akan diubah: ", 1, int.MaxValue);
            int index_0907 = DataRute.CariIndexRute(id_0907);
 
            if (index_0907 == -1)
                throw new InvalidOperationException("ID rute tidak ditemukan.");
 
            Console.WriteLine("Data lama:");
            DataRute.TampilkanDetailRute(DataRute.daftarRute_0907[index_0907]);
 
            Console.WriteLine("\nMasukkan data pengganti:");
            Rute dataBaru_0907 = InputHelper.InputDataRute();
            dataBaru_0907.IdRute_0907 = id_0907;
            DataRute.daftarRute_0907[index_0907] = dataBaru_0907;
 
            Console.WriteLine("Data rute berhasil diperbarui.");
        }
        catch (Exception ex_0907)
        {
            Console.WriteLine("Gagal mengubah rute: " + ex_0907.Message);
        }
    }
 
    public static void HapusRute()
    {
        try
        {
            Console.WriteLine("\n========== HAPUS RUTE ==========");
            DataRute.TampilkanDaftarRute();
 
            int id_0907 = InputHelper.InputAngka("Masukkan ID rute yang akan dihapus: ", 1, int.MaxValue);
            int index_0907 = DataRute.CariIndexRute(id_0907);
 
            if (index_0907 == -1)
                throw new InvalidOperationException("ID rute tidak ditemukan.");
 
            Console.WriteLine("Data yang akan dihapus:");
            DataRute.TampilkanDetailRute(DataRute.daftarRute_0907[index_0907]);
 
            string konfirmasi_0907 = InputHelper.InputTeks("Yakin hapus? (y/n): ").ToLower();
 
            if (konfirmasi_0907 == "y")
            {
                for (int i_0907 = index_0907; i_0907 < DataRute.jumlahRute_0907 - 1; i_0907++)
                    DataRute.daftarRute_0907[i_0907] = DataRute.daftarRute_0907[i_0907 + 1];
 
                DataRute.jumlahRute_0907--;
                DataRute.daftarRute_0907[DataRute.jumlahRute_0907] = new Rute();
 
                Console.WriteLine("Data berhasil dihapus.");
            }
            else if (konfirmasi_0907 == "n")
            {
                Console.WriteLine("Penghapusan dibatalkan.");
            }
            else
            {
                Console.WriteLine("Konfirmasi tidak dikenali. Data tidak dihapus.");
            }
        }
        catch (Exception ex_0907)
        {
            Console.WriteLine("Gagal menghapus rute: " + ex_0907.Message);
        }
    }
}
