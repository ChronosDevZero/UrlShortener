namespace UrlShortener.Services;

public interface IShortCodeGenerator
{
    string GenerateCode(int length = 7);
}