using System.Globalization;

namespace odev2;

public partial class CreditPage : ContentPage
{
    private bool isReady;

    public CreditPage()
    {
        InitializeComponent();

        isReady = true;
        UpdateTermLabel();
    }

    private void OnLoanTypeChanged(object? sender, EventArgs e)
    {
        if (LoanTypePicker.SelectedItem is string selectedType)
        {
            SelectedLoanTypeLabel.Text = $"Seçilen tür: {selectedType}";
        }
        else
        {
            SelectedLoanTypeLabel.Text = "Henüz kredi türü seçilmedi.";
        }
    }

    private void OnTermChanged(object? sender, ValueChangedEventArgs e)
    {
        if (isReady)
            UpdateTermLabel();
    }

    private void UpdateTermLabel()
    {
        int months = (int)Math.Round(TermSlider.Value);
        TermLabel.Text = $"Vade: {months} ay";
    }

    private async void OnCalculateClicked(object? sender, EventArgs e)
    {
        if (LoanTypePicker.SelectedItem is not string loanType)
        {
            await DisplayAlertAsync(
                "Eksik bilgi",
                "Lütfen kredi türü seç.",
                "Tamam");
            return;
        }

        if (!TryParseNumber(AmountEntry.Text, out double principal) ||
            principal <= 0)
        {
            await DisplayAlertAsync(
                "Hatalı tutar",
                "Kredi tutarı sıfırdan büyük olmalı.",
                "Tamam");
            return;
        }

        if (!TryParseNumber(InterestEntry.Text, out double annualRate) ||
            annualRate < 0)
        {
            await DisplayAlertAsync(
                "Hatalı faiz",
                "Yıllık faiz oranı sıfır veya daha büyük olmalı.",
                "Tamam");
            return;
        }

        int months = (int)Math.Round(TermSlider.Value);

        // PDF'deki oranlar vergi çarpanı olarak kullanılır.
        double kkdf;
        double bsmv;

        switch (loanType)
        {
            case "İhtiyaç Kredisi":
                kkdf = 0.15;
                bsmv = 0.10;
                break;

            case "Konut Kredisi":
                kkdf = 0.00;
                bsmv = 0.00;
                break;

            case "Taşıt Kredisi":
                kkdf = 0.15;
                bsmv = 0.05;
                break;

            case "Ticari Kredi":
                kkdf = 0.00;
                bsmv = 0.05;
                break;

            default:
                await DisplayAlertAsync(
                    "Kredi türü hatası",
                    "Seçilen kredi türü tanınmadı.",
                    "Tamam");
                return;
        }

        // Kullanıcı yıllık oran giriyor; PDF formülü aylık oran kullanıyor.
        double monthlyRatePercent = annualRate / 12.0;

        // Vergileri aylık orana ekle.
        double grossMonthlyRate =
            (monthlyRatePercent
             + monthlyRatePercent * bsmv
             + monthlyRatePercent * kkdf) / 100.0;

        // Eşit taksit formülü. Sıfır faiz durumunda ana para aya bölünür.
        double monthlyPayment;

        if (grossMonthlyRate == 0)
        {
            monthlyPayment = principal / months;
        }
        else
        {
            double power = Math.Pow(1 + grossMonthlyRate, months);

            monthlyPayment =
                (power * grossMonthlyRate / (power - 1)) * principal;
        }

        double totalPayment = monthlyPayment * months;

        MonthlyPaymentLabel.Text =
            $"Aylık taksit: {monthlyPayment:N2} TL";

        TotalPaymentLabel.Text =
            $"Toplam ödeme: {totalPayment:N2} TL";

        LoanInfoLabel.Text =
            $"{loanType} • {months} ay • " +
            $"Yıllık faiz %{annualRate:N2} • " +
            $"KKDF %{kkdf * 100:N0} • BSMV %{bsmv * 100:N0}";
    }

    // Türkçe virgül veya nokta ile yazılmış sayıları kabul eder.
    private static bool TryParseNumber(string? text, out double value)
    {
        value = 0;

        if (string.IsNullOrWhiteSpace(text))
            return false;

        string normalized = text.Trim().Replace(" ", "");

        int commaPosition = normalized.LastIndexOf(',');
        int dotPosition = normalized.LastIndexOf('.');

        if (commaPosition >= 0 && dotPosition >= 0)
        {
            // En sağdaki ayırıcı ondalık işaretidir; diğeri binlik ayırıcıdır.
            if (commaPosition > dotPosition)
            {
                normalized = normalized
                    .Replace(".", "")
                    .Replace(",", ".");
            }
            else
            {
                normalized = normalized.Replace(",", "");
            }
        }
        else if (commaPosition >= 0)
        {
            normalized = normalized.Replace(",", ".");
        }

        return double.TryParse(
            normalized,
            NumberStyles.Number,
            CultureInfo.InvariantCulture,
            out value);
    }
}