using System;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;
using NumDeck.Core.Defaults;
using NumDeck.Core.Models;

namespace NumDeck.Core.Storage
{
    public sealed class SettingsStore
    {
        private const int MaxImportBytes = 2 * 1024 * 1024;

        public SettingsStore(string? directory = null)
        {
            SettingsDirectory = string.IsNullOrWhiteSpace(directory)
                ? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Num Deck")
                : directory!;
            SettingsPath = Path.Combine(SettingsDirectory, "settings.json");
        }

        public string SettingsDirectory { get; }
        public string SettingsPath { get; }
        public string? LoadWarning { get; private set; }
        public string? LastError { get; private set; }

        public static JsonSerializerOptions JsonOptions { get; } = CreateOptions();

        private static JsonSerializerOptions CreateOptions()
        {
            var options = new JsonSerializerOptions
            {
                WriteIndented = true,
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                PropertyNameCaseInsensitive = true,
                ReadCommentHandling = JsonCommentHandling.Skip,
                AllowTrailingCommas = true
            };
            options.Converters.Add(new JsonStringEnumConverter());
            return options;
        }

        public AppSettings Load()
        {
            LoadWarning = null;
            LastError = null;

            if (!File.Exists(SettingsPath))
            {
                var fresh = DefaultSettings.Create();
                Save(fresh);
                return fresh;
            }

            try
            {
                var json = File.ReadAllText(SettingsPath);
                var parsed = JsonSerializer.Deserialize<AppSettings>(json, JsonOptions);
                return SettingsNormalizer.Normalize(parsed);
            }
            catch (Exception ex)
            {
                LoadWarning = ex.Message;
                TryBackupBrokenFile();
                var fallback = DefaultSettings.Create();
                Save(fallback);
                return fallback;
            }
        }

        public bool Save(AppSettings settings)
        {
            try
            {
                Directory.CreateDirectory(SettingsDirectory);
                var json = JsonSerializer.Serialize(settings, JsonOptions);
                var tempPath = SettingsPath + ".tmp";
                File.WriteAllText(tempPath, json);
                File.Move(tempPath, SettingsPath, true);
                LastError = null;
                return true;
            }
            catch (Exception ex)
            {
                LastError = ex.Message;
                return false;
            }
        }

        public bool Export(AppSettings settings, string destinationPath)
        {
            try
            {
                var directory = Path.GetDirectoryName(destinationPath);
                if (!string.IsNullOrEmpty(directory))
                {
                    Directory.CreateDirectory(directory);
                }
                var json = JsonSerializer.Serialize(settings, JsonOptions);
                File.WriteAllText(destinationPath, json);
                LastError = null;
                return true;
            }
            catch (Exception ex)
            {
                LastError = ex.Message;
                return false;
            }
        }

        public bool TryImport(string sourcePath, out AppSettings? settings, out string error)
        {
            settings = null;
            error = "";
            try
            {
                var info = new FileInfo(sourcePath);
                if (!info.Exists)
                {
                    error = "The file does not exist.";
                    return false;
                }
                if (info.Length > MaxImportBytes)
                {
                    error = "The file is too large to be a Num Deck setup.";
                    return false;
                }
                var json = File.ReadAllText(sourcePath);
                var parsed = JsonSerializer.Deserialize<AppSettings>(json, JsonOptions);
                if (parsed == null)
                {
                    error = "The file is empty or not a Num Deck setup.";
                    return false;
                }
                settings = SettingsNormalizer.Normalize(parsed);
                return true;
            }
            catch (JsonException)
            {
                error = "The file is not valid Num Deck setup JSON.";
                return false;
            }
            catch (Exception ex)
            {
                error = ex.Message;
                return false;
            }
        }

        private void TryBackupBrokenFile()
        {
            try
            {
                if (File.Exists(SettingsPath))
                {
                    var backup = Path.Combine(SettingsDirectory, "settings.broken-" + DateTime.Now.ToString("yyyyMMdd-HHmmss") + ".json");
                    File.Copy(SettingsPath, backup, true);
                }
            }
            catch
            {
                // A failed backup must never stop the app from starting.
            }
        }
    }
}
