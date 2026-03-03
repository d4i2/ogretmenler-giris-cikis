using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using MySql.Data.MySqlClient;
using System.Collections.ObjectModel;

namespace calisma
{
    public class GecisKaydi
    {
        public int KisiID { get; set; }
        public string KartID { get; set; }
        public string AdSoyad { get; set; }
        public string Zaman { get; set; }
        public string IslemTipi { get; set; }
    }

    public partial class MainWindow : Window
    {
        public ObservableCollection<GecisKaydi> Kayitlar { get; set; }
        string baglantiYolu = "Server=localhost;Database=ogretmenler;Uid=root;Pwd=isik123;";

        public MainWindow()
        {
            InitializeComponent();
            Kayitlar = new ObservableCollection<GecisKaydi>();
            dgKayitlar.ItemsSource = Kayitlar;
            VerileriYukle();
        }

        private void VerileriYukle()
        {
            string sorgu = @"SELECT k.id, k.kart_uid, k.isim, k.soyad, g.islem, g.tarih 
                             FROM giris_cikis g 
                             JOIN kayit k ON k.id = g.kisi_id 
                             ORDER BY g.tarih DESC";

            using (MySqlConnection conn = new MySqlConnection(baglantiYolu))
            {
                try
                {
                    conn.Open();
                    MySqlCommand cmd = new MySqlCommand(sorgu, conn);
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        Kayitlar.Clear();
                        while (reader.Read())
                        {
                            Kayitlar.Add(new GecisKaydi
                            {
                                KisiID = Convert.ToInt32(reader["id"]),
                                KartID = reader["kart_uid"].ToString(),
                                AdSoyad = reader["isim"].ToString() + " " + reader["soyad"].ToString(),
                                IslemTipi = reader["islem"].ToString(),
                                Zaman = reader["tarih"].ToString(),
                            });
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Veri çekme hatası: " + ex.Message);
                }
            }
        }
        private void dgKayitlar_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            if (dgKayitlar.SelectedItem is GecisKaydi secilen)
            {
                txtEskiAd.Text = secilen.AdSoyad;
            }
        }

        private void update_user(object sender, RoutedEventArgs e)
        {
            var secilen = (GecisKaydi)dgKayitlar.SelectedItem;
            if (secilen == null || string.IsNullOrWhiteSpace(txtYeniAd.Text)) return;

            string tamAd = txtYeniAd.Text.Trim();
            int sonBosluk = tamAd.LastIndexOf(' ');
            string yeniAd = sonBosluk != -1 ? tamAd.Substring(0, sonBosluk) : tamAd;
            string yeniSoyad = sonBosluk != -1 ? tamAd.Substring(sonBosluk + 1) : "";

            using (MySqlConnection conn = new MySqlConnection(baglantiYolu))
            {
                try
                {
                    conn.Open();
                    string sql = "UPDATE kayit SET isim = @ad, soyad = @soyad WHERE id = @id";
                    MySqlCommand cmd = new MySqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@ad", yeniAd);
                    cmd.Parameters.AddWithValue("@soyad", yeniSoyad);
                    cmd.Parameters.AddWithValue("@id", secilen.KisiID);

                    if (cmd.ExecuteNonQuery() > 0)
                    {
                        MessageBox.Show("İsim başarıyla güncellendi!");
                        VerileriYukle();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Güncelleme hatası: " + ex.Message);
                }
            }
        }
    }
}