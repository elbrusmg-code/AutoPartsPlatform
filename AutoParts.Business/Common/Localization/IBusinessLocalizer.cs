namespace AutoParts.Business.Common.Localization;

public interface IBusinessLocalizer
{
    string this[string key] { get; }

    string Get(string key);
}
