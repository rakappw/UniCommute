// Kelas: SI-26-09
// Kelompok: 07
// Anggota Kelompok:
// 1. Raka Pratama Putra Wibowo (110012600033)
// 2. Airin Helya Sondari Daulay (110012600155)
// 3. Adinda Abigail Purnomo (110012600316)
// 4. Rafif Azka Fadhilah (110012600200)
// 5. Evaluna Atwinda Diva Luawo (110012600390)


using System;
using System.Globalization;
 
public static class InputHelper
{
    public static string InputTeks(string pesan_0907)
    {
        while (true)
        {
            Console.Write(pesan_0907);
            string hasil_0907 = Console.ReadLine() ?? "";
 
            if (!string.IsNullOrWhiteSpace(hasil_0907))
                return hasil_0907.Trim();
 
            Console.WriteLine("Input tidak boleh kosong.");
        }
    }
 
    public static int InputAngka(string pesan_0907, int minimum_0907, int maksimum_0907)
    {
        while (true)
        {
            Console.Write(pesan_0907);
            string input_0907 = Console.ReadLine() ?? "";
 
            try
            {
                int angka_0907 = int.Parse(input_0907);
 
                if (angka_0907 >= minimum_0907 && angka_0907 <= maksimum_0907)
                    return angka_0907;
 
                Console.WriteLine("Masukkan angka antara " + minimum_0907 + " sampai " + maksimum_0907 + ".");
            }
            catch (FormatException)
            {
                Console.WriteLine("Input harus berupa angka bulat.");
            }
            catch (OverflowException)
            {
                Console.WriteLine("Angka yang dimasukkan terlalu besar.");
            }
        }
    }
 
    public static double InputDesimal(string pesan_0907, double minimum_0907, double maksimum_0907)
    {
        while (true)
        {
            Console.Write(pesan_0907);
            string input_0907 = Console.ReadLine() ?? "";
 
            try
            {
                double angka_0907 = double.Parse(input_0907, CultureInfo.InvariantCulture);
 
                if (!double.IsNaN(angka_0907) && !double.IsInfinity(angka_0907) &&
                    angka_0907 >= minimum_0907 && angka_0907 <= maksimum_0907)
                    return angka_0907;
 
                Console.WriteLine("Nilai berada di luar batas yang diperbolehkan.");
            }
            catch (FormatException)
            {
                Console.WriteLine("Input harus berupa angka desimal. Gunakan titik, contoh 3.5.");
            }
            catch (OverflowException)
            {
                Console.WriteLine("Angka yang dimasukkan terlalu besar.");
            }
        }
    }
 
    public static string PilihDariDaftar(string[] daftar_0907)
    {
        if (daftar_0907 == null || daftar_0907.Length == 0)
            throw new ArgumentException("Daftar pilihan kosong.");
 
        for (int i_0907 = 0; i_0907 < daftar_0907.Length; i_0907++)
            Console.WriteLine((i_0907 + 1) + ". " + daftar_0907[i_0907]);
 
        int pilihan_0907 = InputAngka("Pilih nomor: ", 1, daftar_0907.Length);
 
        return daftar_0907[pilihan_0907 - 1];
    }
 
    public static Rute InputDataRute()
    {
        Rute data_0907 = new Rute();
 
        Console.WriteLine("\nPilih Kampus:");
        data_0907.Kampus_0907 = PilihDariDaftar(DataRute.daftarKampus_0907);
 
        Console.WriteLine("\nJenis Perjalanan:");
        Console.WriteLine("1. Ke Kampus");
        Console.WriteLine("2. Pulang");
 
        int jenis_0907 = InputAngka("Pilih: ", 1, 2);
 
        if (jenis_0907 == 1)
        {
            data_0907.JenisPerjalanan_0907 = "Ke Kampus";
 
            Console.WriteLine("Pilih lokasi asal:");
            data_0907.LokasiAsal_0907 = PilihDariDaftar(DataRute.daftarLokasi_0907);
 
            data_0907.LokasiTujuan_0907 = data_0907.Kampus_0907;
        }
        else
        {
            data_0907.JenisPerjalanan_0907 = "Pulang";
            data_0907.LokasiAsal_0907 = data_0907.Kampus_0907;
 
            Console.WriteLine("Pilih lokasi tujuan:");
            data_0907.LokasiTujuan_0907 = PilihDariDaftar(DataRute.daftarLokasi_0907);
        }
 
        Console.WriteLine("\nPilih Moda:");
        data_0907.Moda_0907 = PilihDariDaftar(DataRute.daftarModa_0907);
 
        data_0907.DeskripsiRute_0907 = InputTeks("Deskripsi rute: ");
        data_0907.JarakKm_0907 = InputDesimal("Jarak (km): ", 0.01, 10000);
        data_0907.WaktuMenit_0907 = InputAngka("Estimasi waktu (menit): ", 1, 100000);
        data_0907.BiayaRupiah_0907 = InputAngka("Biaya (rupiah): ", 0, 1000000000);
 
        ValidasiDataRute(data_0907);
 
        return data_0907;
    }
 
    public static void ValidasiDataRute(Rute data_0907)
    {
        if (string.IsNullOrWhiteSpace(data_0907.Kampus_0907) ||
            string.IsNullOrWhiteSpace(data_0907.JenisPerjalanan_0907) ||
            string.IsNullOrWhiteSpace(data_0907.LokasiAsal_0907) ||
            string.IsNullOrWhiteSpace(data_0907.LokasiTujuan_0907) ||
            string.IsNullOrWhiteSpace(data_0907.Moda_0907) ||
            string.IsNullOrWhiteSpace(data_0907.DeskripsiRute_0907))
            throw new ArgumentException("Semua informasi rute harus diisi.");
 
        if (data_0907.JenisPerjalanan_0907 != "Ke Kampus" &&
            data_0907.JenisPerjalanan_0907 != "Pulang")
            throw new ArgumentException("Jenis perjalanan tidak valid.");
 
        if (data_0907.JarakKm_0907 <= 0 ||
            data_0907.WaktuMenit_0907 <= 0 ||
            data_0907.BiayaRupiah_0907 < 0)
            throw new ArgumentException("Jarak dan waktu harus positif, biaya tidak boleh negatif.");
 
        if (data_0907.JenisPerjalanan_0907 == "Ke Kampus" &&
            data_0907.LokasiTujuan_0907 != data_0907.Kampus_0907)
            throw new ArgumentException("Tujuan Ke Kampus harus sesuai kampus.");
 
        if (data_0907.JenisPerjalanan_0907 == "Pulang" &&
            data_0907.LokasiAsal_0907 != data_0907.Kampus_0907)
            throw new ArgumentException("Asal perjalanan Pulang harus dari kampus.");
    }
 
    public static void JalankanAman(Action aksi_0907)
    {
        try
        {
            aksi_0907();
        }
        catch (FormatException ex_0907)
        {
            Console.WriteLine("Format input salah: " + ex_0907.Message);
        }
        catch (OverflowException ex_0907)
        {
            Console.WriteLine("Angka di luar batas: " + ex_0907.Message);
        }
        catch (ArgumentException ex_0907)
        {
            Console.WriteLine("Argumen tidak valid: " + ex_0907.Message);
        }
        catch (InvalidOperationException ex_0907)
        {
            Console.WriteLine("Operasi tidak dapat dilakukan: " + ex_0907.Message);
        }
        catch (Exception ex_0907)
        {
            Console.WriteLine("Terjadi kesalahan: " + ex_0907.Message);
        }
 
        Tunggu();
    }
 
    public static void Tunggu()
    {
        Console.WriteLine("\nTekan Enter untuk melanjutkan...");
        Console.ReadLine();
    }
}