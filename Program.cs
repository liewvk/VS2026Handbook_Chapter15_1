using System;
using System.IO;
using System.Text.Json;
var settings = new AppSettings("dark", true);
string json = JsonSerializer.Serialize(settings, new JsonSerializerOptions { WriteIndented = true });
File.WriteAllText("settings.json", json);
var restored = JsonSerializer.Deserialize<AppSettings>(File.ReadAllText("settings.json"));
Console.WriteLine($"Theme: {restored?.Theme}; autosave: {restored?.Autosave}");
record AppSettings(string Theme, bool Autosave);

