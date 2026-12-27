using System;
using System.IO;
using System.Text;
using System.Drawing;
using System.Windows.Forms;
using System.Management;
using System.Collections.Generic;
using System.ComponentModel;
using Microsoft.Win32;

static class Program {
    [STAThread] static void Main(string[] args) {
        bool first;
        using (System.Threading.Mutex mutex = new System.Threading.Mutex(true, "Local\\SteamWebNativeMemory02", out first)) {
            if (!first) { MessageBox.Show("程序已运行，请查看系统托盘。"); return; }
            Application.EnableVisualStyles(); Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainWindow(Array.IndexOf(args,"--tray") >= 0));
        }
    }
}
class MainWindow : Form {
    readonly Button start = new Button(), check = new Button(), stop = new Button();
    readonly Label status = new Label();
    readonly TextBox log = new TextBox();
    readonly CheckBox auto = new CheckBox();
    readonly NotifyIcon tray = new NotifyIcon();
    readonly Timer timer = new Timer();
    readonly BackgroundWorker worker = new BackgroundWorker();
    Dictionary<int,string> previous = new Dictionary<int,string>();
    bool running, exiting, hideOnStart;
    const string RunKey = @"Software\Microsoft\Windows\CurrentVersion\Run";
    const string RunName = "SteamWebNativeMemory";
    class ScanResult { public Dictionary<int,string> Items = new Dictionary<int,string>(); public string Error; public bool Apply; }
    public MainWindow(bool hidden) {
        hideOnStart=hidden; Text="SteamWeb NativeMemory v0.2-test1"; ClientSize=new Size(660,400); MinimumSize=new Size(560,350); StartPosition=FormStartPosition.CenterScreen; Icon=SystemIcons.Application;
        Font=new Font("Microsoft YaHei",9F);
        FlowLayoutPanel top=new FlowLayoutPanel(); top.Dock=DockStyle.Top; top.Height=78; top.Padding=new Padding(8); top.WrapContents=true;
        start.Text="开始修复"; check.Text="只读检测"; stop.Text="停止监测"; auto.Text="登录时自动启动并修复"; auto.AutoSize=true;
        foreach(Button b in new Button[]{start,check,stop}) { b.Width=100; b.Height=30; top.Controls.Add(b); }
        top.Controls.Add(auto); status.Dock=DockStyle.Top; status.Height=32; status.Padding=new Padding(10,5,0,0); status.Text="等待操作 | 2024-11 Steam | Chromium 109";
        log.Multiline=true; log.ReadOnly=true; log.ScrollBars=ScrollBars.Vertical; log.Dock=DockStyle.Fill; log.WordWrap=false;
        Controls.Add(log); Controls.Add(status); Controls.Add(top);
        start.Click+=delegate { if(MessageBox.Show("仅修改已校验渲染进程中的 CSSPseudoDir 内存变量。继续？","确认",MessageBoxButtons.YesNo,MessageBoxIcon.Question)==DialogResult.Yes) StartMonitoring(); };
        check.Click+=delegate { Scan(false); }; stop.Click+=delegate { StopMonitoring(); };
        timer.Interval=2000; timer.Tick+=delegate { if(running) Scan(true); };
        worker.DoWork+=delegate(object sender,DoWorkEventArgs e) { e.Result=Inspect((bool)e.Argument); };
        worker.RunWorkerCompleted+=Completed;
        ContextMenu menu=new ContextMenu(); menu.MenuItems.Add("显示窗口",delegate { ShowWindow(); }); menu.MenuItems.Add("停止监测",delegate { StopMonitoring(); }); menu.MenuItems.Add("退出",delegate { exiting=true; Close(); });
        tray.Icon=SystemIcons.Application; tray.Text="SteamWeb NativeMemory"; tray.ContextMenu=menu; tray.Visible=true; tray.DoubleClick+=delegate { ShowWindow(); };
        Resize+=delegate { if(WindowState==FormWindowState.Minimized) Hide(); };
        FormClosing+=delegate(object sender,FormClosingEventArgs e) { if(!exiting && e.CloseReason==CloseReason.UserClosing) { e.Cancel=true; Hide(); } else { timer.Stop(); tray.Visible=false; tray.Dispose(); } };
        try { using(RegistryKey key=Registry.CurrentUser.OpenSubKey(RunKey)) { auto.Checked=key!=null && String.Equals(key.GetValue(RunName) as string,StartupCommand(),StringComparison.OrdinalIgnoreCase); } } catch(Exception ex) { Append(ex.Message); }
        auto.CheckedChanged+=delegate { try { using(RegistryKey key=Registry.CurrentUser.CreateSubKey(RunKey)) { if(auto.Checked) key.SetValue(RunName,StartupCommand()); else key.DeleteValue(RunName,false); } } catch(Exception ex) { Append("启动项设置失败: "+ex.Message); } };
        Shown+=delegate { if(hideOnStart) { Hide(); StartMonitoring(); } };
        Append("仅支持已登记的原版 CEF 构建；不修改 Steam 文件。停止监测不会撤销已有内存修改，完全退出 Steam 后失效。");
        Append("程序位数: "+(IntPtr.Size*8)); UpdateButtons();
    }
    string StartupCommand() { return "\""+Application.ExecutablePath+"\" --tray"; }
    void ShowWindow() { Show(); WindowState=FormWindowState.Normal; Activate(); }
    void Append(string s) { if(log.TextLength>60000) log.Clear(); log.AppendText(DateTime.Now.ToString("HH:mm:ss")+" "+s+Environment.NewLine); }
    void UpdateButtons() { start.Enabled=!running&&!worker.IsBusy; check.Enabled=!running&&!worker.IsBusy; stop.Enabled=running; }
    void StartMonitoring() { if(running) return; running=true; previous.Clear(); timer.Start(); Append("开始监测"); Scan(true); UpdateButtons(); }
    void StopMonitoring() { running=false; timer.Stop(); status.Text="已停止监测（已开始的扫描可能完成）"; Append("停止监测；已修复的进程保持原状态。"); UpdateButtons(); }
    void Scan(bool apply) { if(worker.IsBusy) return; worker.RunWorkerAsync(apply); UpdateButtons(); }
    static ScanResult Inspect(bool apply) {
        ScanResult r=new ScanResult(); r.Apply=apply;
        try { using(ManagementObjectSearcher s=new ManagementObjectSearcher("SELECT ProcessId, CommandLine FROM Win32_Process WHERE Name='steamwebhelper.exe'")) using(ManagementObjectCollection results=s.Get()) {
            foreach(ManagementObject obj in results) using(obj) {
                string cmd=obj["CommandLine"] as string;
                if(cmd==null || !System.Text.RegularExpressions.Regex.IsMatch(cmd,@"(?:^|\s)--type=renderer(?:\s|$)")) continue;
                int pid=Convert.ToInt32(obj["ProcessId"]); r.Items[pid]=NativeDir.ProcessRenderer(pid,apply);
            }
        } } catch(Exception ex) { r.Error=ex.Message; }
        return r;
    }
    void Completed(object sender,RunWorkerCompletedEventArgs e) {
        if(IsDisposed || exiting) return;
        if(e.Error!=null) { Append(e.Error.Message); UpdateButtons(); return; }
        ScanResult r=(ScanResult)e.Result; int ok=0, ready=0, other=0;
        if(r.Error!=null) Append("扫描失败: "+r.Error);
        foreach(KeyValuePair<int,string> kv in r.Items) {
            string old; if(!r.Apply || !previous.TryGetValue(kv.Key,out old) || old!=kv.Value) Append("PID "+kv.Key+" "+kv.Value);
            if(kv.Value.StartsWith("OK:") || kv.Value.StartsWith("APPLIED:")) ok++; else if(kv.Value.StartsWith("READY:")) ready++; else other++;
        }
        previous=r.Items;
        status.Text=(running?"监测中":(r.Apply?"已停止":"只读检测完成"))+" | 渲染进程 "+r.Items.Count+" | 已启用 "+ok+" | 待修复 "+ready+" | 其他 "+other+(r.Error!=null?" | 扫描失败":"");
        UpdateButtons();
    }
}
