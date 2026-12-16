using System;

namespace BetterJoy.Localization;

internal static class SettingText
{
    public static string Name(string key)
    {
        var name = UiText.TryGet($"Setting_{key}_Name");
        return string.IsNullOrEmpty(name) ? key : name;
    }

    public static string Description(string key)
    {
        var description = UiText.TryGet($"Setting_{key}_Description");
        var configKey = UiText.Format(nameof(UiText.Setting_ConfigKey), key);
        if (string.IsNullOrEmpty(description))
        {
            return configKey;
        }

        return description + Environment.NewLine + configKey;
    }
}
