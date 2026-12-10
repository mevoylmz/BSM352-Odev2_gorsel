namespace odev2;

public partial class BmiPage : ContentPage
{
    private bool isReady;

    public BmiPage()
    {
        InitializeComponent();
        isReady = true;
        UpdateBmi();
    }

    private void OnBmiSliderChanged(object? sender, ValueChangedEventArgs e)
    {
        
        if (isReady)
            UpdateBmi();
    }

    private void UpdateBmi()
    {
        
        double weight = Math.Round(WeightSlider.Value, 1);
        double heightCm = Math.Round(HeightSlider.Value, 1);

        WeightLabel.Text = $"Kilo: {weight:F1} kg";
        HeightLabel.Text = $"Boy: {heightCm:F1} cm";

        
        double heightMeters = heightCm / 100.0;
        double bmi = weight / (heightMeters * heightMeters);

        BmiValueLabel.Text = bmi.ToString("N2");

        
        BmiCategoryLabel.Text = bmi switch
        {
            < 16 => "İleri düzeyde zayıf",
            < 17 => "Orta düzeyde zayıf",
            < 18.5 => "Hafif düzeyde zayıf",
            < 25 => "Normal kilolu",
            < 30 => "Hafif şişman / fazla kilolu",
            < 35 => "1. derecede obez",
            < 40 => "2. derecede obez",
            _ => "3. derecede obez / morbid obez"
        };
    }
}