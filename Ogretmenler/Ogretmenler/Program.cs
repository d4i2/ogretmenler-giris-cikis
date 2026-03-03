using MySql.Data.MySqlClient;
using System;
using System.IO.Ports;
using System.Threading;

namespace Ogretmenler
{
    internal class Program
    {

        static SerialPort port;

        static void Main(string[] args)
        {
            port = new SerialPort("COM5", 9600);

            port.ReadTimeout = 5000;
            port.WriteTimeout = 5000;

            try
            {
                port.Open();
                Console.WriteLine("Port basariyla acildi. NFC bekleniyor...");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Port acilamadi: " + ex.Message);
                return;
            }

            string connStr = "Server=localhost;Database=ogretmenler;Uid=root;Pwd=isik123";

            while (true)
            {
                try
                {
                    if (!port.IsOpen) port.Open();
                    string veri = port.ReadLine().Trim();

                    if (veri.StartsWith("UID|"))
                    {
                        string kartUID = veri.Substring(4);
                        string isim = "Bilinmiyor";
                        string soyad = "";
                        int kisiId = -1;

                        Console.WriteLine("\nOkunan Kart: " + kartUID);

                        using (MySqlConnection conn = new MySqlConnection(connStr))
                        {
                            conn.Open();
                            string query = "SELECT id, isim, soyad FROM kayit WHERE kart_uid=@uid";
                            MySqlCommand cmd = new MySqlCommand(query, conn);
                            cmd.Parameters.AddWithValue("@uid", kartUID);

                            using (var reader = cmd.ExecuteReader())
                            {
                                if (reader.Read())
                                {
                                    kisiId = reader.GetInt32("id");
                                    isim = reader.GetString("isim");
                                    soyad = reader.GetString("soyad");
                                }
                            }
                        }
                        if (kisiId == -1)
                        {
                            Console.WriteLine("Tanimlanmamis Kart!");
                            port.WriteLine("HATA|Tanimlanmadi");
                            continue;
                        }

                        string yeniIslem = "GIRIS";
                        using (MySqlConnection conn = new MySqlConnection(connStr))
                        {
                            conn.Open();
                            MySqlCommand checkCmd = new MySqlCommand("SELECT islem FROM giris_cikis WHERE kisi_id=@id ORDER BY tarih DESC LIMIT 1", conn);
                            checkCmd.Parameters.AddWithValue("@id", kisiId);
                            var sonIslem = checkCmd.ExecuteScalar();
                            if (sonIslem != null && sonIslem.ToString() == "GIRIS")
                            {
                                yeniIslem = "CIKIS";
                            }
                            MySqlCommand insCmd = new MySqlCommand("INSERT INTO giris_cikis (kisi_id, islem, tarih) VALUES (@id, @islem, @tarih)", conn);
                            insCmd.Parameters.AddWithValue("@id", kisiId);
                            insCmd.Parameters.AddWithValue("@islem", yeniIslem);
                            insCmd.Parameters.AddWithValue("@tarih", DateTime.Now);
                            insCmd.ExecuteNonQuery();
                        }
                        string temizIsim = KarakterTemizle(isim);
                        string temizSoyad = KarakterTemizle(soyad);

                        Console.WriteLine($"{temizIsim} {temizSoyad} -> {yeniIslem} YAPILDI");
                        port.WriteLine($"{yeniIslem}|{temizIsim}|{temizSoyad}");
                    }
                }
                catch (TimeoutException)
                {
                    continue;
                }
                catch (System.IO.IOException)
                {
                    Console.WriteLine("Baglanti koptu! Lutfen kabloyu kontrol edin...");
                    Thread.Sleep(2000);
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Bir hata olustu: " + ex.Message);

                    if (port != null && port.IsOpen)
                    {
                        port.WriteLine("HATA|Baglanti Yok");
                    }
                }
            }
        }
        static string KarakterTemizle(string metin)
        {
            if (string.IsNullOrEmpty(metin)) return "";
            return metin.Replace("İ", "I").Replace("ı", "i")
                        .Replace("Ğ", "G").Replace("ğ", "g")
                        .Replace("Ü", "U").Replace("ü", "u")
                        .Replace("Ş", "S").Replace("ş", "s")
                        .Replace("Ö", "O").Replace("ö", "o")
                        .Replace("Ç", "C").Replace("ç", "c");
        }
    }
}