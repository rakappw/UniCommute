using System;
 
public static class ModulAdminTambahLihat
{
    public static void Menu()
    {
        bool keluar_0907 = false;
 
        while (!keluar_0907)
        {
            Console.Clear();
            Console.WriteLine("========== ADMIN: TAMBAH & LIHAT ==========");
            Console.WriteLine("1. Tambah Rute");
            Console.WriteLine("2. Lihat Semua Rute");
            Console.WriteLine("3. Kembali");
 
            int pilihan_0907 = InputHelper.InputAngka("Pilih menu: ", 1, 3);
 
            switch (pilihan_0907)
            {
                case 1: InputHelper.JalankanAman(TambahRute); break;
                case 2: InputHelper.JalankanAman(LihatRute); break;
                case 3: keluar_0907 = true; break;
            }
        }
    }
 
    public static void TambahRute()
    {
        try
        {
            Console.Clear();
            Console.WriteLine("========== TAMBAH RUTE ==========");
 
            if (DataRute.jumlahRute_0907 >= DataRute.daftarRute_0907.Length)
                throw new InvalidOperationException("Kapasitas data sudah penuh.");
 
            Rute data_0907 = InputHelper.InputDataRute();
            DataRute.idTerakhir_0907++;
            data_0907.IdRute_0907 = DataRute.idTerakhir_0907;
 
            DataRute.daftarRute_0907[DataRute.jumlahRute_0907] = data_0907;
            DataRute.jumlahRute_0907++;
 
            Console.WriteLine("Rute berhasil ditambahkan dengan ID " + data_0907.IdRute_0907 + ".");
        }
        catch (Exception ex_0907)
        {
            Console.WriteLine("Gagal menambahkan rute: " + ex_0907.Message);
        }
    }
 
    public static void LihatRute()
    {
        try
        {
            Console.WriteLine("\n========== DAFTAR RUTE ==========");
 
            if (DataRute.jumlahRute_0907 == 0)
            {
                Console.WriteLine("Belum ada data rute.");
                return;
            }
 
            for (int i_0907 = 0; i_0907 < DataRute.jumlahRute_0907; i_0907++)
            {
                Console.WriteLine("\nData ke-" + (i_0907 + 1));
                DataRute.TampilkanDetailRute(DataRute.daftarRute_0907[i_0907]);
            }
        }
        catch (Exception ex_0907)
        {
            Console.WriteLine("Gagal menampilkan data: " + ex_0907.Message);
        }
    }
}
