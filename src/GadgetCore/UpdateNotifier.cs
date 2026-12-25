using System.Windows.Threading;

namespace HectorBravo.Gadgets.Core;

/// <summary>
/// Wires an UpdateService to a GadgetWindow&lt;T&gt;: periodic GitHub checks + the
/// flashing light-blue "New version available" line at the BOTTOM of the gadget body
/// (the window grows by that line's height only while it is visible). The full hint
/// ("Click to update") is a hover tooltip on that line; clicking applies the update.
/// </summary>
public sealed class UpdateNotifier<T> where T : BaseSettings, new()
{
    private readonly GadgetWindow<T> _host;
    private readonly UpdateService _svc;
    private readonly DispatcherTimer _timer;
    private UpdateService.UpdateInfo? _info;

    public UpdateNotifier(GadgetWindow<T> host, UpdateService svc)
    {
        _host = host;
        _svc = svc;

        host.UpdateLineProvider = () => _info == null
            ? null
            : "New version available";   // r37: short notice only — "Click to update" is now a hover tooltip (GadgetWindow)
        host.OnUpdateClick = async () =>
        {
            if (UpdateService.NoAutoUpdate) return;   // --no-auto-update / GADGET_NO_AUTO_UPDATE: never self-install
            // r35: always download the LATEST release available at click time. If a newer
            // release was published after detection, the cached _info would be stale, so
            // re-check first and prefer the fresh result (still fall back if offline).
            var info = _info;
            try
            {
                var fresh = await _svc.CheckAsync();
                if (fresh != null) { info = fresh; _info = fresh; }
            }
            catch { /* offline — use whatever we last detected */ }
            if (info == null) return;
            try { await _svc.DownloadAndApplyAsync(info); } // shuts the app down on success
            catch { /* stays running; line remains for a retry */ }
        };
        // ⟳ on the footer: immediate manual check — flash the notice if found, otherwise
        // report "up to date" on the footer for a few seconds (r6d)
        host.OnManualCheck = async () =>
        {
            if (UpdateService.NoAutoUpdate)
            {
                _host.SetUpdateStatus($"Auto-update disabled for this run ({DateTime.Now:HH:mm})");
                return;
            }
            var info = await _svc.CheckAsync();
            if (info != null)
            {
                _info = info;
                if (_host.Config.Data.AutoUpdate)
                {
                    // T58: manual check with auto-update ON applies immediately too.
                    try { await _svc.DownloadAndApplyAsync(info); return; }
                    catch { /* fall through to the flashing notice */ }
                }
                _host.InvalidateUpdateLine();
            }
            else if (_svc.LastCheckFailed)
            {
                // Could not reach GitHub at all — do NOT falsely claim "up to date" (r55).
                _host.SetUpdateStatus($"Couldn't check — can't reach GitHub ({DateTime.Now:HH:mm})");
            }
            else
            {
                // r67: up to date — clear any stale flashing notice too.
                if (_info != null) { _info = null; _host.InvalidateUpdateLine(); }
                _host.SetUpdateStatus($"Up to date — GitHub has nothing newer ({DateTime.Now:HH:mm})");
            }
        };

        // periodic auto-check every 30 min + one on startup (r7c)
        _timer = new DispatcherTimer { Interval = TimeSpan.FromMinutes(30) };
        _timer.Tick += async (_, _) => await CheckNow();
        _timer.Start();

        var startup = new DispatcherTimer { Interval = TimeSpan.FromSeconds(6) };
        startup.Tick += async (_, _) => { startup.Stop(); await CheckNow(); };
        startup.Start();
    }

    public async Task CheckNow()
    {
        if (UpdateService.NoAutoUpdate) return;   // --no-auto-update / GADGET_NO_AUTO_UPDATE: stay on the local build
        try
        {
            var info = await _svc.CheckAsync();
            if (info == null && !_svc.LastCheckFailed)
            {
                // r67: genuinely up to date — clear a stale notice. A detection can be a
                // transient false positive (the GitHub releases list is CDN-cached ~60 s:
                // right after publishing, a check can still see the PREVIOUS release as
                // "newer" than our just-published tag → auto-update attempted → fails →
                // notice flashed). Once the cache expires, the check returns null (equal
                // tags) — that must clear the notice, not leave it flashing forever.
                if (_info != null) { _info = null; _host.InvalidateUpdateLine(); }
                return;
            }
            if (info != null && !Equals(info, _info))
            {
                _info = info;
                if (_host.Config.Data.AutoUpdate)
                {
                    // T58: auto-update ON → download + self-install right away instead of
                    // only flashing the notice. On failure fall back to the flashing line.
                    try
                    {
                        await _svc.DownloadAndApplyAsync(info);   // shuts the app down on success
                        return;
                    }
                    catch { /* keep the notice as the fallback */ }
                }
                _host.InvalidateUpdateLine();
            }
        }
        catch { /* silent */ }
    }
}

