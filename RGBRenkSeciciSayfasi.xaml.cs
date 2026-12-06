
namespace GorselProgramlama_Odev2;

public partial class RGBRenkSeciciSayfasi : ContentPage
{
    public RGBRenkSeciciSayfasi()
    {
        InitializeComponent();

        sliderRed.ValueChanged += RenkDegisti;
        sliderGreen.ValueChanged += RenkDegisti;
        sliderBlue.ValueChanged += RenkDegisti;

        RengiGuncelle();
    }

    // Slider değerleri değiştiğinde çalışır
    private void RenkDegisti(object sender, ValueChangedEventArgs e)
    {
        RengiGuncelle();
    }

    // Seçilen RGB değerlerinden renk oluşturur
    private void RengiGuncelle()
    {
        int red = (int)sliderRed.Value;
        int green = (int)sliderGreen.Value;
        int blue = (int)sliderBlue.Value;

        lblRed.Text = "Kırmızı: " + red;
        lblGreen.Text = "Yeşil: " + green;
        lblBlue.Text = "Mavi: " + blue;

        // RGB değerlerini HEX koduna dönüştürür
        string hex = $"#{red:X2}{green:X2}{blue:X2}";

        lblHex.Text = hex;

        // Arka plan rengini günceller
        Color secilenRenk = Color.FromRgb(red, green, blue);

        renkAlani.BackgroundColor = secilenRenk;
        BackgroundColor = secilenRenk;
    }

    // Renk kodunu panoya kopyalar
    private async void BtnKopyala_Clicked(object sender, EventArgs e)
    {
        await Clipboard.SetTextAsync(lblHex.Text);

        await DisplayAlert(
            "Bilgi",
            "Renk kodu kopyalandı: " + lblHex.Text,
            "Tamam");
    }

    // Rastgele RGB değerleri oluşturur
    private void BtnRastgele_Clicked(object sender, EventArgs e)
    {
        Random random = new Random();

        sliderRed.Value = random.Next(0, 256);
        sliderGreen.Value = random.Next(0, 256);
        sliderBlue.Value = random.Next(0, 256);
    }
}
