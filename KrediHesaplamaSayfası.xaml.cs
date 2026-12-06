
using System.Globalization;

namespace GorselProgramlama_Odev2;

public partial class KrediHesaplamaSayfası : ContentPage
{
    public KrediHesaplamaSayfası()
    {
        InitializeComponent();

        sliderVade.ValueChanged += SliderVade_ValueChanged;
    }

    // Vade değiştiğinde ay bilgisini günceller
    private void SliderVade_ValueChanged(object sender, ValueChangedEventArgs e)
    {
        int vade = (int)e.NewValue;
        lblVade.Text = "Vade: " + vade + " Ay";
    }

    // Kredi hesaplama işlemi
    private async void BtnHesapla_Clicked(object sender, EventArgs e)
    {
        // Kredi türü kontrolü
        if (pickerKrediTuru.SelectedIndex == -1)
        {
            await DisplayAlert("Uyarı", "Lütfen kredi türünü seçiniz.", "Tamam");
            return;
        }

        // Kredi tutarı kontrolü
        if (!double.TryParse(txtKrediTutari.Text,
            NumberStyles.Number, CultureInfo.CurrentCulture, out double tutar))
        {
            await DisplayAlert("Uyarı", "Geçerli bir kredi tutarı giriniz.", "Tamam");
            return;
        }

        // Aylık faiz oranı kontrolü
        if (!double.TryParse(txtFaizOrani.Text,
            NumberStyles.Number, CultureInfo.CurrentCulture, out double oran))
        {
            await DisplayAlert("Uyarı", "Geçerli bir aylık faiz oranı giriniz.", "Tamam");
            return;
        }

        if (tutar <= 0 || oran < 0)
        {
            await DisplayAlert("Uyarı", "Tutar sıfırdan büyük, faiz oranı sıfır veya daha büyük olmalıdır.", "Tamam");
            return;
        }

        // Vade bilgisi
        int vade = (int)sliderVade.Value;

        // Kredi türüne göre vergi oranları
        double kkdf = 0;
        double bsmv = 0;

        string krediTuru = pickerKrediTuru.SelectedItem.ToString();

        if (krediTuru == "İhtiyaç Kredisi")
        {
            kkdf = 15;
            bsmv = 10;
        }
        else if (krediTuru == "Konut Kredisi")
        {
            kkdf = 0;
            bsmv = 0;
        }
        else if (krediTuru == "Taşıt Kredisi")
        {
            kkdf = 15;
            bsmv = 5;
        }
        else if (krediTuru == "Ticari Kredi")
        {
            kkdf = 0;
            bsmv = 5;
        }

        // Vergiler dahil aylık faiz oranı
        double brutFaiz = (oran + (oran * bsmv / 100)
                                + (oran * kkdf / 100)) / 100;

        // Aylık taksit hesabı
        double taksit;

        if (brutFaiz == 0)
        {
            taksit = tutar / vade;
        }
        else
        {
            taksit = (Math.Pow(1 + brutFaiz, vade) * brutFaiz)
                     / (Math.Pow(1 + brutFaiz, vade) - 1) * tutar;
        }

        // Toplam ödeme ve toplam faiz
        double toplamOdeme = taksit * vade;
        double toplamFaiz = toplamOdeme - tutar;

        // Sonuçları ekranda göster
        lblAylikTaksit.Text = "Aylık Taksit: " + taksit.ToString("N2") + " TL";
        lblToplamOdeme.Text = "Toplam Ödeme: " + toplamOdeme.ToString("N2") + " TL";
        lblToplamFaiz.Text = "Toplam Faiz: " + toplamFaiz.ToString("N2") + " TL";
    }
}
