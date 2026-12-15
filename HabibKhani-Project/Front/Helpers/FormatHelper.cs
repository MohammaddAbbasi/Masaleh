using System.Globalization;
using System.Text;

namespace Front.Helpers;

public static class FormatHelper
{
    public const decimal FreeShippingThreshold = 20_000_000m;
    public const decimal StandardShippingCost = 450_000m;

    private static readonly PersianCalendar ShamsiCalendar = new();

    public static readonly (string Label, string Path)[] PresetImages =
    {
        ("تصویر پیش‌فرض", "images/products/placeholder.svg"),
        ("سیمان تیپ ۲ تهران", "images/products/cement-type2.svg"),
        ("سیمان تیپ ۲ آبیک", "images/products/cement-abyek.svg"),
        ("سیمان سفید", "images/products/cement-white.svg"),
        ("آجر سفال ۱۰", "images/products/brick-clay10.svg"),
        ("آجر سفال ۱۵", "images/products/brick-clay15.svg"),
        ("آجر فشاری", "images/products/brick-solid.svg"),
        ("بلوک سیمانی ۱۰", "images/products/block-10.svg"),
        ("بلوک سیمانی ۱۵", "images/products/block-15.svg"),
        ("بلوک سیمانی ۲۰", "images/products/block-20.svg"),
        ("ماسه شسته", "images/products/sand-washed.svg"),
        ("شن بادامی", "images/products/gravel-almond.svg"),
        ("گچ سفید", "images/products/plaster-white.svg"),
        ("گچ و خاک", "images/products/plaster-soil.svg"),
        ("سرامیک کف", "images/products/tile-ceramic.svg"),
        ("چسب سرامیک", "images/products/tile-adhesive.svg"),
        ("پودر بندکشی", "images/products/tile-grout.svg"),
        ("میلگرد ۱۴", "images/products/rebar-14.svg"),
        ("میلگرد ۱۶", "images/products/rebar-16.svg")
    };

    public static string ToPersianDigits(string input)
    {
        if (string.IsNullOrEmpty(input))
        {
            return input;
        }

        StringBuilder sb = new(input.Length);
        foreach (char c in input)
        {
            sb.Append(c >= '0' && c <= '9' ? (char)(c - '0' + '۰') : c);
        }

        return sb.ToString();
    }

    public static string FormatNumber(int value) =>
        ToPersianDigits(value.ToString("N0", CultureInfo.InvariantCulture));

    public static string FormatDecimal(decimal value) =>
        ToPersianDigits(value.ToString("#,##0.##", CultureInfo.InvariantCulture));

    public static string FormatPrice(decimal amount) =>
        $"{ToPersianDigits(Math.Round(amount, 0, MidpointRounding.AwayFromZero).ToString("N0", CultureInfo.InvariantCulture))} تومان";

    public static string FormatShamsiDate(DateTime utcDate, bool includeTime = false)
    {
        DateTime local = utcDate.Kind == DateTimeKind.Utc ? utcDate.ToLocalTime() : utcDate;
        int y = ShamsiCalendar.GetYear(local);
        int m = ShamsiCalendar.GetMonth(local);
        int d = ShamsiCalendar.GetDayOfMonth(local);
        string date = $"{y:D4}/{m:D2}/{d:D2}";
        if (includeTime)
        {
            date += $" - {local.Hour:D2}:{local.Minute:D2}";
        }

        return ToPersianDigits(date);
    }

    public static string GetImageUrl(string? url)
    {
        if (string.IsNullOrWhiteSpace(url))
        {
            return "images/products/placeholder.svg";
        }

        string trimmed = url.Trim();
        if (trimmed.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ||
            trimmed.StartsWith("https://", StringComparison.OrdinalIgnoreCase) ||
            trimmed.StartsWith("images/", StringComparison.OrdinalIgnoreCase) ||
            trimmed.StartsWith("/images/", StringComparison.OrdinalIgnoreCase))
        {
            return trimmed;
        }

        return "images/products/placeholder.svg";
    }

    public static string GetCategorySymbol(string? iconName) => (iconName ?? string.Empty).ToLowerInvariant() switch
    {
        "cement" => "🏗️",
        "brick" => "🧱",
        "aggregate" => "⛰️",
        "plaster" => "🪣",
        "tile" => "⬜",
        "steel" => "🔩",
        _ => "📦"
    };

    public static string GetOrderStatusLabel(string? status) => (status ?? string.Empty) switch
    {
        "Pending" => "در انتظار بررسی",
        "Confirmed" => "تایید شده",
        "Preparing" => "در حال آماده‌سازی",
        "Shipped" => "ارسال شده",
        "Delivered" => "تحویل شده",
        "Cancelled" => "لغو شده",
        _ => status ?? "نامشخص"
    };

    public static string GetOrderStatusPillClass(string? status) => (status ?? string.Empty) switch
    {
        "Pending" => "ms-pill ms-pill-warning",
        "Confirmed" => "ms-pill ms-pill-info",
        "Preparing" => "ms-pill ms-pill-info",
        "Shipped" => "ms-pill ms-pill-secondary",
        "Delivered" => "ms-pill ms-pill-success",
        "Cancelled" => "ms-pill ms-pill-danger",
        _ => "ms-pill ms-pill-secondary"
    };

    public static string GetPaymentMethodLabel(string? method) => (method ?? string.Empty) switch
    {
        "CashOnDelivery" => "پرداخت در محل (نقدی / کارتخوان)",
        "BankTransfer" => "پیش‌فاکتور / حواله بانکی",
        _ => method ?? "نامشخص"
    };

    public static string GetInputUnitLabel(string? unit) => (unit ?? string.Empty).ToLowerInvariant() switch
    {
        "m3" => "متر مکعب",
        "m2" => "متر مربع",
        _ => unit ?? "متر مربع"
    };

    public static string GetStockLabel(int stock, int minAlert)
    {
        if (stock <= 0)
        {
            return "ناموجود";
        }

        if (stock <= minAlert)
        {
            return $"موجودی محدود ({FormatNumber(stock)})";
        }

        return "موجود در انبار";
    }

    public static string GetStockPillClass(int stock, int minAlert)
    {
        if (stock <= 0)
        {
            return "ms-pill ms-pill-danger";
        }

        if (stock <= minAlert)
        {
            return "ms-pill ms-pill-warning";
        }

        return "ms-pill ms-pill-success";
    }
}
