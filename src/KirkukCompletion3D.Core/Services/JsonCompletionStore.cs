using System.Text.Json;
using System.Text.Json.Serialization;
using KirkukCompletion3D.Core.Models;

namespace KirkukCompletion3D.Core.Services;

/// <summary>
/// Saves and loads custom completion designs as indented JSON files with explicit error handling.
/// </summary>
public static class JsonCompletionStore
{
    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        WriteIndented = true,
        PropertyNameCaseInsensitive = true,
        Converters = { new JsonStringEnumConverter() }
    };

    public static async Task SaveAsync(string filePath, CompletionPreset preset, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(filePath);
        ArgumentNullException.ThrowIfNull(preset);

        string? dir = Path.GetDirectoryName(filePath);
        if (!string.IsNullOrWhiteSpace(dir))
            Directory.CreateDirectory(dir);

        await using var stream = File.Create(filePath);
        await JsonSerializer.SerializeAsync(stream, preset, SerializerOptions, cancellationToken).ConfigureAwait(false);
    }

    public static async Task<CompletionPreset> LoadAsync(string filePath, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(filePath);
        if (!File.Exists(filePath))
            throw new FileNotFoundException($"Completion template file not found: {filePath}", filePath);

        await using var stream = File.OpenRead(filePath);
        var preset = await JsonSerializer.DeserializeAsync<CompletionPreset>(stream, SerializerOptions, cancellationToken).ConfigureAwait(false);
        return preset ?? throw new InvalidDataException("The selected JSON file did not contain a valid well completion preset.");
    }
}
