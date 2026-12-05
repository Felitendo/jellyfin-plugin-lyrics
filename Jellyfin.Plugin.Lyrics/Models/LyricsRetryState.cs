using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Jellyfin.Plugin.Lyrics.Models;

/// <summary>
/// Persisted retry and cursor state for lyric task runs.
/// </summary>
public class LyricsRetryState
{
    /// <summary>
    /// Gets or sets the next start cursor in the library query.
    /// </summary>
    public int Cursor { get; set; }

    /// <summary>
    /// Gets retry entries by track id.
    /// </summary>
    /// <remarks>
    /// System.Text.Json skips get-only properties when reading unless told to fill them, which dropped every entry on load.
    /// </remarks>
    [JsonObjectCreationHandling(JsonObjectCreationHandling.Populate)]
    public Dictionary<string, LyricsRetryEntry> Entries { get; } = new(StringComparer.Ordinal);
}
