using System.Globalization;
using System.Resources;
using AutoParts.Business.Resources;

namespace AutoParts.Business.Common.Localization;

public class BusinessLocalizer : IBusinessLocalizer
{
    private static readonly ResourceManager ResourceManager = new(
        "AutoParts.Business.Resources.SharedResource",
        typeof(SharedResource).Assembly);
    private static readonly CultureInfo DefaultCulture = new("az-AZ");

    public string this[string key] => Get(key);

    public string Get(string key)
    {
        return ResourceManager.GetString(key, CultureInfo.CurrentUICulture)
            ?? ResourceManager.GetString(key, DefaultCulture)
            ?? key;
    }
}
