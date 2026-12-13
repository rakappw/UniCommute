// Kelas: SI-26-09
// Kelompok: 07
// Anggota Kelompok:
// 1. Raka Pratama Putra Wibowo (102022300002)
// 2. Airin Helya Sondari Daulay (110012600155)
// 3. Adinda Abigail Purnomo (110012600316)
// 4. Rafif Azka Fadhilah (110012600200)
// 5. Evaluna Atwinda Diva Luawo (110012600390)

using System;
 
public static class ModulLogin
{
    private static string[] username_0907 = { "mahasiswa", "admin" };
    private static string[] password_0907 = { "12345", "admin123" };
    private static string[] role_0907 = { "Mahasiswa", "Admin" };
 
    public static string Login()
    {
        int percobaan_0907 = 0;
 
        while (percobaan_0907 < 3)
        {
            try
            {
                Console.WriteLine("\n========== LOGIN UNICOMMUTE ==========");
                string user_0907 = InputHelper.InputTeks("Username: ");
                string pass_0907 = InputHelper.InputTeks("Password: ");
 
                for (int i_0907 = 0; i_0907 < username_0907.Length; i_0907++)
                {
                    if (user_0907 == username_0907[i_0907] &&
                        pass_0907 == password_0907[i_0907])
                    {
                        Console.WriteLine("Login berhasil sebagai " + role_0907[i_0907] + ".");
                        return role_0907[i_0907];
                    }
                }
 
                percobaan_0907++;
                Console.WriteLine("Username atau password salah. Sisa percobaan: " + (3 - percobaan_0907));
            }
            catch (Exception ex_0907)
            {
                Console.WriteLine("Kesalahan saat login: " + ex_0907.Message);
                percobaan_0907++;
            }
        }
 
        Console.WriteLine("Kesempatan login habis.");
        return "";
    }
}
