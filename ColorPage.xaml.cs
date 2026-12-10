using Microsoft.Maui.ApplicationModel.DataTransfer;

namespace odev2;

public partial class ColorPage : ContentPage
{
    private readonly Random random = new();
    private bool isReady;

    public ColorPage()
    {
        InitializeComponent();
        isReady = true;
        UpdateColor();
    }

    private void OnColorSliderChanged(object? sender, ValueChangedEventArgs e)
    {
        if (isReady)
            UpdateColor();
    }

    private void UpdateColor()
    {
        int red = (int)Math.Round(RedSlider.Value);
        int green = (int)Math.Round(GreenSlider.Value);
        int blue = (int)Math.Round(BlueSlider.Value);

        RedLabel.Text = $"Kırmızı: {red}";
        GreenLabel.Text = $"Yeşil: {green}";
        BlueLabel.Text = $"Mavi: {blue}";

        string hex = $"#{red:X2}{green:X2}{blue:X2}";
        HexLabel.Text = hex;

        Color selectedColor = Color.FromRgb(red, green, blue);
        BackgroundColor = selectedColor;
        ColorPreview.BackgroundColor = selectedColor;

        // Arka plan rengine göre yazı rengini kontrastlı seç.
        double brightness =
            (0.299 * red + 0.587 * green + 0.114 * blue) / 255.0;

        Color readableText = brightness > 0.5
            ? Colors.Black
            : Colors.White;

        TitleLabel.TextColor = readableText;
        RedLabel.TextColor = readableText;
        GreenLabel.TextColor = readableText;
        BlueLabel.TextColor = readableText;
        HexLabel.TextColor = readableText;
    }

    private async void OnCopyClicked(object? sender, EventArgs e)
    {
        await Clipboard.Default.SetTextAsync(HexLabel.Text);
        await DisplayAlertAsync("Kopyalandı", HexLabel.Text, "Tamam");
    }

    private void OnRandomColorClicked(object? sender, EventArgs e)
    {
        RedSlider.Value = random.Next(0, 256);
        GreenSlider.Value = random.Next(0, 256);
        BlueSlider.Value = random.Next(0, 256);
        UpdateColor();
    }
}