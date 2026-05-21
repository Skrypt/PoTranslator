using DeepL;

namespace PoTranslator.Providers;

public sealed class DeepLProvider : ITranslationProvider, IDisposable
{
    private readonly Translator _translator;

    public DeepLProvider(string authKey)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(authKey);
        _translator = new Translator(authKey);
    }

    public async Task<string> TranslateAsync(string text, string targetLanguage, CancellationToken cancellationToken = default)
    {
        var result = await _translator.TranslateTextAsync(text, sourceLanguageCode: null, targetLanguageCode: targetLanguage, cancellationToken: cancellationToken);
        return result.Text;
    }

    public void Dispose() => _translator.Dispose();
}
