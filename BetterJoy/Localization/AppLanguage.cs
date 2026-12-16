using System;
using System.Configuration;
using System.Globalization;
using System.Windows.Forms;

namespace BetterJoy.Localization;

internal static class AppLanguage
{
    public const string Auto = "auto";
    public const string English = "en";
    public const string Chinese = "zh-CN";

    private static readonly CultureInfo SystemUiCulture = CultureInfo.CurrentUICulture;

    public static string AppliedSetting { get; private set; } = Auto;

    public static bool IsChinese =>
        CultureInfo.CurrentUICulture.Name.Equals(Chinese, StringComparison.OrdinalIgnoreCase);

    public static void ApplyFromConfig()
    {
        string? value = null;
        try
        {
            value = ConfigurationManager.AppSettings["Language"];
        }
        catch (ConfigurationErrorsException)
        {
            value = Auto;
        }

        Apply(value);
    }

    public static void Apply(string? setting)
    {
        AppliedSetting = Normalize(setting);
        CultureInfo culture = AppliedSetting switch
        {
            Auto => Simplify(SystemUiCulture),
            English => CultureInfo.GetCultureInfo(English),
            Chinese => CultureInfo.GetCultureInfo(Chinese),
            _ => Resolve(AppliedSetting)
        };

        CultureInfo.DefaultThreadCurrentUICulture = culture;
        CultureInfo.CurrentUICulture = culture;
    }

    public static bool NeedsRestart(string? setting)
    {
        return !Normalize(setting).Equals(AppliedSetting, StringComparison.OrdinalIgnoreCase);
    }

    public static void UseUiFont(Form form)
    {
        if (!IsChinese)
        {
            return;
        }

        form.Font = new System.Drawing.Font(
            "Microsoft YaHei UI",
            form.Font.SizeInPoints,
            System.Drawing.FontStyle.Regular,
            System.Drawing.GraphicsUnit.Point
        );
    }

    private static string Normalize(string? setting)
    {
        if (string.IsNullOrWhiteSpace(setting))
        {
            return Auto;
        }

        var text = setting.Trim();
        if (text.Equals(Auto, StringComparison.OrdinalIgnoreCase))
        {
            return Auto;
        }

        if (text.Equals(English, StringComparison.OrdinalIgnoreCase) ||
            text.StartsWith("en-", StringComparison.OrdinalIgnoreCase))
        {
            return English;
        }

        if (text.Equals(Chinese, StringComparison.OrdinalIgnoreCase) ||
            text.Equals("zh", StringComparison.OrdinalIgnoreCase) ||
            text.Equals("zh-hans", StringComparison.OrdinalIgnoreCase))
        {
            return Chinese;
        }

        return text;
    }

    private static CultureInfo Resolve(string setting)
    {
        try
        {
            return Simplify(CultureInfo.GetCultureInfo(setting));
        }
        catch (CultureNotFoundException)
        {
            return CultureInfo.GetCultureInfo(English);
        }
    }

    private static CultureInfo Simplify(CultureInfo culture)
    {
        if (culture.Name.Equals("zh-TW", StringComparison.OrdinalIgnoreCase) ||
            culture.Name.StartsWith("zh-Hant", StringComparison.OrdinalIgnoreCase))
        {
            return culture;
        }

        if (culture.TwoLetterISOLanguageName.Equals("zh", StringComparison.OrdinalIgnoreCase))
        {
            return CultureInfo.GetCultureInfo(Chinese);
        }

        if (culture.TwoLetterISOLanguageName.Equals("en", StringComparison.OrdinalIgnoreCase))
        {
            return CultureInfo.GetCultureInfo(English);
        }

        return culture;
    }
}
