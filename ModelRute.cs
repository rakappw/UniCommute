// Kelas: SI-26-09
// Kelompok: 07
// Anggota Kelompok:
// 1. Raka Pratama Putra Wibowo (102022300002)
// 2. Airin Helya Sondari Daulay (110012600155)
// 3. Adinda Abigail Purnomo (110012600316)
// 4. Rafif Azka Fadhilah (110012600200)
// 5. Evaluna Atwinda Diva Luawo (110012600390)

using System;
 
public struct Rute
{
    public int IdRute_0907;
    public string Kampus_0907;
    public string JenisPerjalanan_0907;
    public string LokasiAsal_0907;
    public string LokasiTujuan_0907;
    public string Moda_0907;
    public string DeskripsiRute_0907;
    public double JarakKm_0907;
    public int WaktuMenit_0907;
    public int BiayaRupiah_0907;
}
 
public static class DataRute
{
    public static Rute[] daftarRute_0907 = new Rute[100];
    public static int jumlahRute_0907 = 0;
    public static int idTerakhir_0907 = 0;
 
    public static string[] daftarKampus_0907 =
    {
        "Kampus A", "Kampus B", "Kampus C", "Kampus Stasiun Bumi"
    };
 
    public static string[] daftarLokasi_0907 =
    {
        "Rawamangun", "Pulogadung", "Bekasi", "Depok",
        "Bogor", "Tangerang", "Jakarta Pusat"
    };
 
    public static string[] daftarModa_0907 =
    {
        "KRL", "TransJakarta", "LRT", "MRT", "Kombinasi"
    };
 
    public static void IsiDataAwal()
    {
        if (jumlahRute_0907 > 0) return;
 
        TambahDataAwal("Kampus A", "Ke Kampus", "Rawamangun", "Kampus A",
            "TransJakarta", "Naik TransJakarta menuju halte terdekat kampus.", 3.5, 25, 3500);
 
        TambahDataAwal("Kampus A", "Pulang", "Kampus A", "Rawamangun",
            "TransJakarta", "Dari kampus menuju Rawamangun menggunakan TransJakarta.", 3.5, 25, 3500);
 
        TambahDataAwal("Kampus B", "Ke Kampus", "Bekasi", "Kampus B",
            "KRL", "Naik KRL dari Bekasi kemudian melanjutkan perjalanan menuju kampus.", 22, 55, 5000);
 
        TambahDataAwal("Kampus B", "Pulang", "Kampus B", "Bekasi",
            "KRL", "Menuju stasiun kemudian naik KRL ke Bekasi.", 22, 55, 5000);
 
        TambahDataAwal("Kampus C", "Ke Kampus", "Depok", "Kampus C",
            "Kombinasi", "Menggunakan KRL dan transportasi lanjutan menuju kampus.", 28, 75, 10000);
 
        TambahDataAwal("Kampus C", "Pulang", "Kampus C", "Depok",
            "Kombinasi", "Menuju stasiun dan melanjutkan perjalanan menggunakan KRL.", 28, 75, 10000);
 
        TambahDataAwal("Kampus Stasiun Bumi", "Ke Kampus", "Rawamangun", "Kampus Stasiun Bumi",
            "Kombinasi", "Menggunakan TransJakarta dan transportasi lanjutan.", 5, 35, 5000);
 
        TambahDataAwal("Kampus Stasiun Bumi", "Pulang", "Kampus Stasiun Bumi", "Rawamangun",
            "Kombinasi", "Menggunakan transportasi umum menuju Rawamangun.", 5, 35, 5000);
    }
 
    public static void TambahDataAwal(
        string kampus_0907, string jenis_0907, string asal_0907,
        string tujuan_0907, string moda_0907, string deskripsi_0907,
        double jarak_0907, int waktu_0907, int biaya_0907)
    {
        if (jumlahRute_0907 >= daftarRute_0907.Length)
            throw new InvalidOperationException("Kapasitas data rute penuh.");
 
        Rute data_0907 = new Rute();
 
        idTerakhir_0907++;
        data_0907.IdRute_0907 = idTerakhir_0907;
        data_0907.Kampus_0907 = kampus_0907;
        data_0907.JenisPerjalanan_0907 = jenis_0907;
        data_0907.LokasiAsal_0907 = asal_0907;
        data_0907.LokasiTujuan_0907 = tujuan_0907;
        data_0907.Moda_0907 = moda_0907;
        data_0907.DeskripsiRute_0907 = deskripsi_0907;
        data_0907.JarakKm_0907 = jarak_0907;
        data_0907.WaktuMenit_0907 = waktu_0907;
        data_0907.BiayaRupiah_0907 = biaya_0907;
 
        InputHelper.ValidasiDataRute(data_0907);
 
        daftarRute_0907[jumlahRute_0907] = data_0907;
        jumlahRute_0907++;
    }
 
    public static int CariIndexRute(int id_0907)
    {
        for (int i_0907 = 0; i_0907 < jumlahRute_0907; i_0907++)
        {
            if (daftarRute_0907[i_0907].IdRute_0907 == id_0907)
                return i_0907;
        }
 
        return -1;
    }
 
    public static void TampilkanDetailRute(Rute data_0907)
    {
        Console.WriteLine("\n-----------------------------------");
        Console.WriteLine("ID Rute          : " + data_0907.IdRute_0907);
        Console.WriteLine("Kampus           : " + data_0907.Kampus_0907);
        Console.WriteLine("Jenis Perjalanan : " + data_0907.JenisPerjalanan_0907);
        Console.WriteLine("Asal             : " + data_0907.LokasiAsal_0907);
        Console.WriteLine("Tujuan           : " + data_0907.LokasiTujuan_0907);
        Console.WriteLine("Moda             : " + data_0907.Moda_0907);
        Console.WriteLine("Deskripsi        : " + data_0907.DeskripsiRute_0907);
        Console.WriteLine("Jarak            : " + data_0907.JarakKm_0907 + " km");
        Console.WriteLine("Waktu            : " + data_0907.WaktuMenit_0907 + " menit");
        Console.WriteLine("Biaya            : Rp" + data_0907.BiayaRupiah_0907);
        Console.WriteLine("-----------------------------------");
    }
 
    public static void TampilkanDaftarRute()
    {
        if (jumlahRute_0907 == 0)
        {
            Console.WriteLine("Belum ada data rute.");
            return;
        }
 
        for (int i_0907 = 0; i_0907 < jumlahRute_0907; i_0907++)
            TampilkanDetailRute(daftarRute_0907[i_0907]);
    }
}
