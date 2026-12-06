
namespace GorselProgramlama_Odev2;

public partial class VucutKitleIndeksiSayfasi : ContentPage
{
    public VucutKitleIndeksiSayfasi()
    {
        InitializeComponent();

        sliderKilo.ValueChanged += DegerlerDegisti;
        sliderBoy.ValueChanged += DegerlerDegisti;

        Hesapla();
    }

    // Slider değerleri değiştiğinde çalışır
    private void DegerlerDegisti(object sender, ValueChangedEventArgs e)
    {
        Hesapla();
    }

    // VKİ hesaplama işlemi
    private void Hesapla()
    {
        double kilo = sliderKilo.Value;
        double boy = sliderBoy.Value;

        // Boyu santimetreden metreye çeviriyoruz
        double boyMetre = boy / 100;

        // Kilo ve boy bilgilerini ekranda gösteriyoruz
        lblKilo.Text = "Kilo: " + kilo.ToString("N1") + " kg";
        lblBoy.Text = "Boy: " + boy.ToString("N0") + " cm";

        // VKİ formülü
        double vki = kilo / (boyMetre * boyMetre);

        lblVki.Text = vki.ToString("N2");
        lblVki.TextColor = Color.FromArgb("#1565C0");
        // VKİ sonucuna göre değerlendirme

        // Hocanın PDF'indeki VKİ sınıflandırması
        if (vki < 16)
        {
            lblDurum.Text = "İleri Düzeyde Zayıf";
            lblDurum.TextColor = Colors.Red;
        }
        else if (vki < 17)
        {
            lblDurum.Text = "Orta Düzeyde Zayıf";
            lblDurum.TextColor = Colors.Orange;
        }
        else if (vki < 18.5)
        {
            lblDurum.Text = "Hafif Düzeyde Zayıf";
            lblDurum.TextColor = Colors.Orange;
        }
        else if (vki < 25)
        {
            lblDurum.Text = "Normal Kilolu";
            lblDurum.TextColor = Colors.Green;
        }
        else if (vki < 30)
        {
            lblDurum.Text = "Hafif Şişman / Fazla Kilolu";
            lblDurum.TextColor = Colors.Orange;
        }
        else if (vki < 35)
        {
            lblDurum.Text = "1. Derecede Obez";
            lblDurum.TextColor = Colors.Red;
        }
        else if (vki < 40)
        {
            lblDurum.Text = "2. Derecede Obez";
            lblDurum.TextColor = Colors.Red;
        }
        else
        {
            lblDurum.Text = "3. Derecede Obez / Morbid Obez";
            lblDurum.TextColor = Colors.DarkRed;
        }

    }
}
