using StokTakip.Models;
using StokTakipYeni.Models;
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
using System.Windows.Shapes;

namespace StokTakipYeni.View
{
    /// <summary>
    /// Interaction logic for KategoriKaydıWindow.xaml
    /// </summary>
    public partial class KategoriKaydıWindow : Window
    {
        public KategoriKaydıWindow()
        {
            InitializeComponent();
            Listele();
        }

        private void Listele()
        {
            var kategoriler = Db.Context.Kategoriler.ToList();
            DgKategoriler.ItemsSource = kategoriler;
        }

        private void BtnEkle_Click(Object sender, RoutedEventArgs e)
        {

            if (string.IsNullOrWhiteSpace(TbKategoriAdı.Text))
            {
                MessageBox.Show("Lütfen bir kategori adı yazın.", "Hata", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            Kategori kategori = new Kategori()
            {
                KategoriAdı = TbKategoriAdı.Text
            };

            try
            {
                Db.Context.Kategoriler.Add(kategori);
                Db.Context.SaveChanges();
                Listele();
                TbKategoriAdı.Clear();
            }
            catch
            {
                Db.Context.Kategoriler.Remove(kategori);
                MessageBox.Show("Kayıt sırasında bir hata oluştu.", "Hata", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnYeniKayıt_Click(Object sender, RoutedEventArgs e)
        {
            DgKategoriler.SelectedItem = null;
            TbKategoriAdı.Clear();
        }

        private void BtnSil_Click(Object sender, RoutedEventArgs e)
        {
            Kategori? seçiliKategori = (Kategori)DgKategoriler.SelectedItem;
            if (seçiliKategori != null)
            {
                var cevap = MessageBox.Show("Seçili kategori silinecek. Devam edilsin mi?", "Sil", MessageBoxButton.YesNo, MessageBoxImage.Warning);
                if (cevap == MessageBoxResult.Yes)
                {
                    try
                    {
                        Db.Context.Kategoriler.Remove(seçiliKategori);
                        Db.Context.SaveChanges();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Silme işlemi sırasında bir hata oluştu.", "Hata", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                    Listele();
                }
            }
        }

        private void BtnGüncelle_Click(Object sender, RoutedEventArgs e)
        {

            Kategori? seçiliKategori = (Kategori)DgKategoriler.SelectedItem;
            if (seçiliKategori != null)
            {
                if (string.IsNullOrWhiteSpace(TbKategoriAdı.Text))
                {
                    MessageBox.Show("Lütfen bir kategori adı yazın.", "Hata", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }
                seçiliKategori.KategoriAdı = TbKategoriAdı.Text;
                try
                {
                    Db.Context.SaveChanges();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Güncelleme işlemi sırasında bir hata oluştu.", "Hata", MessageBoxButton.OK, MessageBoxImage.Error);
                }
                Listele();
            }
        } 

        private void DgKategoriler_SelectionChanged(object sender, SelectionChangedEventArgs e) 
        {
            Kategori? seçiliKategori = (Kategori)DgKategoriler.SelectedItem;
            TbKategoriAdı.Text = seçiliKategori?.KategoriAdı; //Seçili kategori boşsa null değeri verir.
        }
    }
}
