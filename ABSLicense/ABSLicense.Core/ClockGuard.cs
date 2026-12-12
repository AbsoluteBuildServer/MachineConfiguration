using System.Text.Json;

namespace ABSLicense.Core;

/// <summary>
/// Detects the system clock being set back to extend an expired license.
/// Records the latest time seen and refuses to start if "now" is earlier than that by more than the tolerance.
/// Limitation: a user who can edit this file can reset it. It raises the effort needed, it does not prevent tampering.
/// </summary>
public static class ClockGuard
{
    private static readonly TimeSpan Tolerance = TimeSpan.FromHours(1);

    private sealed class State { public DateTime LastSeenUtc { get; set; } }

    public static bool CheckAndRecord(string stateFilePath, DateTime utcNow)
    {
        State? state = null;
        if (File.Exists(stateFilePath))
        {
            try { state = JsonSerializer.Deserialize<State>(File.ReadAllText(stateFilePath)); }
            catch (JsonException) { state = null; }
        }

        if (state is not null && utcNow < state.LastSeenUtc - Tolerance)
            return false;

        var newest = state is null || utcNow > state.LastSeenUtc ? utcNow : state.LastSeenUtc;
        Directory.CreateDirectory(Path.GetDirectoryName(stateFilePath)!);
        File.WriteAllText(stateFilePath, JsonSerializer.Serialize(new State { LastSeenUtc = newest }));
        return true;
    }
}
