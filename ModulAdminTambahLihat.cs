// Kelas: SI-26-09
// Kelompok: 07
// Anggota Kelompok:
// 1. Raka Pratama Putra Wibowo (102022300002)
// 2. Airin Helya Sondari Daulay (110012600155)
// 3. Adinda Abigail Purnomo (110012600316)
// 4. Rafif Azka Fadhilah (110012600200)
// 5. Evaluna Atwinda Diva Luawo (110012600390)

using System;

public static class ModulAdminTambahLihat
{
    private const string Garis = "==========================================";
    private const string GarisTipis = "------------------------------------------";

    public static void Menu()
    {
        bool keluar_0907 = false;

        while (!keluar_0907)
        {
            Console.Clear();
            Console.WriteLine(Garis);
            Console.WriteLine("  >> ADMIN: TAMBAH & LIHAT RUTE <<");
            Console.WriteLine(Garis);
            Console.WriteLine("  • 1. Tambah Rute");
            Console.WriteLine("  • 2. Lihat Semua Rute");
            Console.WriteLine("  • 3. Kembali");
            Console.WriteLine(GarisTipis);

            int pilihan_0907 = InputHelper.InputAngka("  > Pilih menu (1-3): ", 1, 3);

            switch (pilihan_0907)
            {
                case 1:
                    InputHelper.JalankanAman(TambahRute);
                    JedaLayar();
                    break;
                case 2:
                    InputHelper.JalankanAman(LihatRute);
                    JedaLayar();
                    break;
                case 3:
                    keluar_0907 = true;
                    break;
            }
        }
    }

    public static void TambahRute()
    {
        try
        {
            Console.Clear();
            Console.WriteLine(Garis);
            Console.WriteLine("  + TAMBAH RUTE");
            Console.WriteLine(Garis);

            if (DataRute.jumlahRute_0907 >= DataRute.daftarRute_0907.Length)
                throw new InvalidOperationException("Kapasitas data sudah penuh.");

            Rute data_0907 = InputHelper.InputDataRute();
            DataRute.idTerakhir_0907++;
            data_0907.IdRute_0907 = DataRute.idTerakhir_0907;

            DataRute.daftarRute_0907[DataRute.jumlahRute_0907] = data_0907;
            DataRute.jumlahRute_0907++;

            Console.WriteLine("\n  [✓] Rute berhasil ditambahkan dengan ID " + data_0907.IdRute_0907 + ".");
        }
        catch (Exception ex_0907)
        {
            Console.WriteLine("\n  [x] Gagal menambahkan rute: " + ex_0907.Message);
        }
    }

    public static void LihatRute()
    {
        try
        {
            Console.Clear();
            Console.WriteLine(Garis);
            Console.WriteLine("  # DAFTAR RUTE");
            Console.WriteLine(Garis);

            if (DataRute.jumlahRute_0907 == 0)
            {
                Console.WriteLine("\n  (!) Belum ada data rute.");
                return;
            }

            Console.WriteLine("  Jumlah rute: " + DataRute.jumlahRute_0907);

            for (int i_0907 = 0; i_0907 < DataRute.jumlahRute_0907; i_0907++)
            {
                Console.WriteLine("\n  --- Data ke-" + (i_0907 + 1) + " ---");
                DataRute.TampilkanDetailRute(DataRute.daftarRute_0907[i_0907]);
            }
        }
        catch (Exception ex_0907)
        {
            Console.WriteLine("\n  [x] Gagal menampilkan data: " + ex_0907.Message);
        }
    }

    private static void JedaLayar()
    {
        Console.WriteLine();
        Console.WriteLine("  ... Tekan tombol apa saja untuk kembali ke menu ...");
        Console.ReadKey(true);
    }
}