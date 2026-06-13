using System;
using System.Diagnostics;
using System.IO;
using System.Windows;
using System.Windows.Controls;

namespace AtArayanKelebeklerTools.Trackers;

public partial class AAKUpdateControl : UserControl
{
    private readonly string _scriptsDir;
    private Process _albionProcess;
    private Process _mightProcess;

    public AAKUpdateControl()
    {
        InitializeComponent();
        _scriptsDir = Path.Combine(AppContext.BaseDirectory, "Trackers", "Scripts");
        Unloaded += (_, _) => { KillProcess(ref _albionProcess); KillProcess(ref _mightProcess); };
    }

    // ── Albion Tracker ──────────────────────────────────────────

    private void StartAlbion_Click(object sender, RoutedEventArgs e)
    {
        _albionProcess = StartScript("albion_tracker.py");
        if (_albionProcess == null) return;
        StartAlbionBtn.IsEnabled = false;
        StopAlbionBtn.IsEnabled = true;
        FlushAlbionBtn.IsEnabled = true;
    }

    private void StopAlbion_Click(object sender, RoutedEventArgs e)
    {
        KillProcess(ref _albionProcess);
        StartAlbionBtn.IsEnabled = true;
        StopAlbionBtn.IsEnabled = false;
        FlushAlbionBtn.IsEnabled = false;
        AppendLog("[Albion Tracker durduruldu]");
    }

    private void FlushAlbion_Click(object sender, RoutedEventArgs e)
    {
        if (_albionProcess == null || _albionProcess.HasExited)
        {
            AppendLog("[HATA] Tracker çalışmıyor, önce başlatın.");
            return;
        }
        try
        {
            _albionProcess.StandardInput.WriteLine("FLUSH");
            AppendLog("[FLUSH komutu gönderildi → Supabase'e aktarılıyor...]");
        }
        catch (Exception ex)
        {
            AppendLog($"[HATA] FLUSH gönderilemedi: {ex.Message}");
        }
    }

    // ── Might Tracker ────────────────────────────────────────────

    private void StartMight_Click(object sender, RoutedEventArgs e)
    {
        _mightProcess = StartScript("might_tracker.py");
        if (_mightProcess == null) return;
        StartMightBtn.IsEnabled = false;
        StopMightBtn.IsEnabled = true;
        FlushMightBtn.IsEnabled = true;
    }

    private void StopMight_Click(object sender, RoutedEventArgs e)
    {
        KillProcess(ref _mightProcess);
        StartMightBtn.IsEnabled = true;
        StopMightBtn.IsEnabled = false;
        FlushMightBtn.IsEnabled = false;
        AppendLog("[Might Tracker durduruldu]");
    }

    private void FlushMight_Click(object sender, RoutedEventArgs e)
    {
        if (_mightProcess == null || _mightProcess.HasExited)
        {
            AppendLog("[HATA] Tracker çalışmıyor, önce başlatın.");
            return;
        }
        try
        {
            _mightProcess.StandardInput.WriteLine("FLUSH");
            AppendLog("[FLUSH komutu gönderildi → Supabase'e aktarılıyor...]");
        }
        catch (Exception ex)
        {
            AppendLog($"[HATA] FLUSH gönderilemedi: {ex.Message}");
        }
    }

    // ── Ortak yardımcılar ────────────────────────────────────────

    private Process StartScript(string scriptName)
    {
        var scriptPath = Path.Combine(_scriptsDir, scriptName);
        if (!File.Exists(scriptPath))
        {
            AppendLog($"[HATA] Script bulunamadı: {scriptPath}");
            return null;
        }

        AppendLog($"\n--- {scriptName} başlatıldı ({DateTime.Now:HH:mm:ss}) ---");

        var psi = new ProcessStartInfo
        {
            FileName = "python",
            Arguments = $"\"{scriptPath}\"",
            WorkingDirectory = _scriptsDir,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            RedirectStandardInput = true,
            UseShellExecute = false,
            CreateNoWindow = true
        };

        try
        {
            var process = Process.Start(psi);
            if (process == null) return null;

            process.OutputDataReceived += (_, args) =>
            {
                if (args.Data != null) Dispatcher.Invoke(() => AppendLog(args.Data));
            };
            process.ErrorDataReceived += (_, args) =>
            {
                if (args.Data != null) Dispatcher.Invoke(() => AppendLog($"[ERR] {args.Data}"));
            };
            process.Exited += (_, _) =>
                Dispatcher.Invoke(() => AppendLog($"[{scriptName} sonlandı]"));

            process.EnableRaisingEvents = true;
            process.BeginOutputReadLine();
            process.BeginErrorReadLine();
            return process;
        }
        catch (Exception ex)
        {
            AppendLog($"[HATA] Python bulunamadı veya script çalışmadı: {ex.Message}");
            return null;
        }
    }

    private static void KillProcess(ref Process process)
    {
        try { if (process != null && !process.HasExited) process.Kill(); }
        catch { }
        process = null;
    }

    private void AppendLog(string text)
    {
        OutputLog.Text += text + "\n";
        OutputScroll.ScrollToEnd();
    }
}
