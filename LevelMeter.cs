using System.Diagnostics;
using NAudio.CoreAudioApi;

namespace BluetoothAudioBridge;

/// <summary>
/// Peak level (0..1) of the phone's stream. Windows plays it from the audio service (svchost),
/// not from this app, so that is the session we read. Read-only: nothing is captured or changed.
/// The session list is rebuilt every few seconds and released each time (COM objects are never left
/// behind); between rebuilds only the cheap peak read runs. Call from a background thread: COM calls
/// can block while the audio service starts.
/// </summary>
public sealed class LevelMeter : IDisposable
{
    const int RebuildSeconds = 60;   // each rebuild leaks a few handles inside the audio COM layer: keep them rare
    const int RetrySeconds = 3;      // nothing to read yet: look again soon

    readonly Dictionary<uint, bool> _isService = new(); // pid -> is a svchost process
    List<AudioSessionControl> _sessions = new();
    DateTime _nextRebuild = DateTime.MinValue;

    bool IsService(uint pid)
    {
        if (pid == 0) return false;
        if (_isService.TryGetValue(pid, out var v)) return v;
        try { using var p = Process.GetProcessById((int)pid); v = p.ProcessName == "svchost"; } catch { v = false; }
        return _isService[pid] = v;
    }

    void Rebuild()
    {
        Release();
        var found = new List<AudioSessionControl>();
        using var en = new MMDeviceEnumerator();
        foreach (var dev in en.EnumerateAudioEndPoints(DataFlow.Render, DeviceState.Active))
        {
            using (dev)
            {
                var mgr = dev.AudioSessionManager;
                var sessions = mgr.Sessions;
                for (int i = 0; i < sessions.Count; i++)
                {
                    var s = sessions[i];
                    if (IsService(s.GetProcessID)) found.Add(s); else s.Dispose();
                }
                mgr.Dispose();
            }
        }
        _sessions = found;
    }

    void Release()
    {
        foreach (var s in _sessions) s.Dispose();
        _sessions = new();
    }

    public float Read()
    {
        float peak = 0;
        try
        {
            if (DateTime.UtcNow >= _nextRebuild)
            {
                Rebuild();
                _nextRebuild = DateTime.UtcNow.AddSeconds(_sessions.Count > 0 ? RebuildSeconds : RetrySeconds);
            }
            foreach (var s in _sessions) peak = Math.Max(peak, s.AudioMeterInformation.MasterPeakValue);
        }
        catch { _nextRebuild = DateTime.MinValue; } // device came or went: rebuild on the next read
        return peak;
    }

    public void Dispose() => Release();
}
