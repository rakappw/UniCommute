// Kelas: SI-26-09
// Kelompok: 07
// Anggota Kelompok:
// 1. Raka Pratama Putra Wibowo (102022300002)
// 2. Airin Helya Sondari Daulay (110012600155)
// 3. Adinda Abigail Purnomo (110012600316)
// 4. Rafif Azka Fadhilah (110012600200)
// 5. Evaluna Atwinda Diva Luawo (110012600390)


using System;

public static class ModulMahasiswa
{
    public static void Menu()
    {
        bool keluar_0907 = false;
        while (!keluar_0907)
        {
            Console.Clear();
            Console.WriteLine("⋆⋆⋆⋆⋆⋆⋆⋆⋆ MENU MAHASISWA ⋆⋆⋆⋆⋆⋆⋆⋆⋆");
            Console.WriteLine("1. Cari Rute");
            Console.WriteLine("2. Filter Rute");
            Console.WriteLine("3. Lihat Semua Rute");
            Console.WriteLine("4. Logout");

            int pilihan_0907 = InputHelper.InputAngka("Pilih menu: ", 1, 4);

            switch (pilihan_0907)
            {
                case 1:
                    InputHelper.JalankanAman(CariRute);
                    break;
                case 2:
                    InputHelper.JalankanAman(FilterRute);
                    break;
                case 3:
                    InputHelper.JalankanAman(DataRute.TampilkanDaftarRute);
                    break;
                case 4:
                    keluar_0907 = true;
                    break;
            }
        }
    }

    public static void CariRute()
    {
        try
        {
            Console.Clear();
            Console.WriteLine("⋆⋆⋆⋆⋆⋆⋆⋆⋆ PENCARIAN RUTE ⋆⋆⋆⋆⋆⋆⋆⋆⋆");
            Console.WriteLine("Pilih kampus:");
            string kampus_0907 = InputHelper.PilihDariDaftar(DataRute.daftarKampus_0907);

            Console.WriteLine("\nJenis perjalanan:");
            Console.WriteLine("1. Ke Kampus");
            Console.WriteLine("2. Pulang");
            int jenisPilihan_0907 = InputHelper.InputAngka("Pilih: ", 1, 2);
            string jenis_0907 = jenisPilihan_0907 == 1 ? "Ke Kampus" : "Pulang";

            string asal_0907;
            string tujuan_0907;

            if (jenis_0907 == "Ke Kampus")
            {
                Console.WriteLine("Pilih lokasi asal:");
                asal_0907 = InputHelper.PilihDariDaftar(DataRute.daftarLokasi_0907);
                tujuan_0907 = kampus_0907;
            }
            else
            {
                asal_0907 = kampus_0907;
                Console.WriteLine("Pilih lokasi tujuan:");
                tujuan_0907 = InputHelper.PilihDariDaftar(DataRute.daftarLokasi_0907);
            }

            Console.WriteLine("Pilih moda transportasi:");
            string moda_0907 = InputHelper.PilihDariDaftar(DataRute.daftarModa_0907);

            int ditemukan_0907 = 0;
            Console.WriteLine("\n⋆⋆⋆⋆⋆⋆⋆ HASIL PENCARIAN ⋆⋆⋆⋆⋆⋆⋆");

            for (int i_0907 = 0; i_0907 < DataRute.jumlahRute_0907; i_0907++)
            {
                Rute data_0907 = DataRute.daftarRute_0907[i_0907];

                if (CocokkanRute(data_0907, kampus_0907, jenis_0907, asal_0907, tujuan_0907, moda_0907))
                {
                    DataRute.TampilkanDetailRute(data_0907);
                    ditemukan_0907++;
                }
            }

            if (ditemukan_0907 == 0)
                Console.WriteLine("Rute tidak ditemukan. Coba pilihan lain.");
            else
                Console.WriteLine("Jumlah rute ditemukan: " + ditemukan_0907);
        }
        catch (Exception ex_0907)
        {
            Console.WriteLine("Pencarian gagal: " + ex_0907.Message);
        }
    }

    public static bool CocokkanRute(
        Rute data_0907, string kampus_0907, string jenis_0907,
        string asal_0907, string tujuan_0907, string moda_0907)
    {
        if (data_0907.Kampus_0907 == kampus_0907 &&
            data_0907.JenisPerjalanan_0907 == jenis_0907 &&
            data_0907.LokasiAsal_0907 == asal_0907 &&
            data_0907.LokasiTujuan_0907 == tujuan_0907 &&
            data_0907.Moda_0907 == moda_0907)
            return true;
        return false;
    }

    // ===== FITUR FILTERING =====
    // Menyaring seluruh rute berdasarkan satu kriteria yang dipilih mahasiswa.
    public static void FilterRute()
    {
        try
        {
            Console.Clear();
            Console.WriteLine("⋆⋆⋆⋆⋆⋆⋆⋆⋆ FILTER RUTE ⋆⋆⋆⋆⋆⋆⋆⋆⋆");
            Console.WriteLine("Filter berdasarkan:");
            Console.WriteLine("1. Moda transportasi");
            Console.WriteLine("2. Biaya maksimal");
            Console.WriteLine("3. Waktu tempuh maksimal");
            Console.WriteLine("4. Kampus");

            int kriteria_0907 = InputHelper.InputAngka("Pilih kriteria: ", 1, 4);

            string teksFilter_0907 = "";
            int batas_0907 = 0;

            switch (kriteria_0907)
            {
                case 1:
                    Console.WriteLine("Pilih moda transportasi:");
                    teksFilter_0907 = InputHelper.PilihDariDaftar(DataRute.daftarModa_0907);
                    break;
                case 2:
                    batas_0907 = InputHelper.InputAngka("Biaya maksimal (rupiah): ", 0, 1000000000);
                    break;
                case 3:
                    batas_0907 = InputHelper.InputAngka("Waktu maksimal (menit): ", 1, 100000);
                    break;
                case 4:
                    Console.WriteLine("Pilih kampus:");
                    teksFilter_0907 = InputHelper.PilihDariDaftar(DataRute.daftarKampus_0907);
                    break;
            }

            int ditemukan_0907 = 0;
            Console.WriteLine("\n⋆⋆⋆⋆⋆⋆⋆ HASIL FILTER ⋆⋆⋆⋆⋆⋆⋆");

            for (int i_0907 = 0; i_0907 < DataRute.jumlahRute_0907; i_0907++)
            {
                Rute data_0907 = DataRute.daftarRute_0907[i_0907];

                if (LolosFilter(data_0907, kriteria_0907, teksFilter_0907, batas_0907))
                {
                    DataRute.TampilkanDetailRute(data_0907);
                    ditemukan_0907++;
                }
            }

            if (ditemukan_0907 == 0)
                Console.WriteLine("Tidak ada rute yang sesuai dengan filter.");
            else
                Console.WriteLine("Jumlah rute yang sesuai: " + ditemukan_0907);
        }
        catch (Exception ex_0907)
        {
            Console.WriteLine("Filter gagal: " + ex_0907.Message);
        }
    }

    public static bool LolosFilter(Rute data_0907, int kriteria_0907, string teksFilter_0907, int batas_0907)
    {
        switch (kriteria_0907)
        {
            case 1:
                return data_0907.Moda_0907 == teksFilter_0907;
            case 2:
                return data_0907.BiayaRupiah_0907 <= batas_0907;
            case 3:
                return data_0907.WaktuMenit_0907 <= batas_0907;
            case 4:
                return data_0907.Kampus_0907 == teksFilter_0907;
            default:
                return false;
        }
    }
}