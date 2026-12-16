using System.Globalization;

namespace API.Application.Services.TBankIntegration;

public static class TInvestNumbers
{
    public static decimal ToDecimal(string? units, int nano)
    {
        if (nano <= -1_000_000_000 || nano >= 1_000_000_000)
            throw new ArgumentOutOfRangeException(nameof(nano), "Дробная часть должна быть больше −1 000 000 000 и меньше 1 000 000 000.");
        if (!long.TryParse(units ?? "0", NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var whole))
            throw new FormatException("Целая часть должна быть целым числом в допустимом диапазоне.");
        if ((whole > 0 && nano < 0) || (whole < 0 && nano > 0))
            throw new ArgumentException("Целая и дробная части должны иметь одинаковый знак.");
        return whole + nano / 1_000_000_000m;
    }
}
