using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace AppSkyWalker.Services;

public sealed class TrayIconService : IDisposable
{
    private readonly NotifyIcon _notifyIcon;
    private readonly ToolStripMenuItem _toggleItem;

    public TrayIconService(string iconPath)
    {
        _toggleItem = new ToolStripMenuItem("Ativar");
        _notifyIcon = new NotifyIcon
        {
            Text = "AppSkyWalker",
            Visible = false,
            Icon = File.Exists(iconPath) ? new Icon(iconPath) : SystemIcons.Application,
            ContextMenuStrip = BuildContextMenu()
        };

        _notifyIcon.DoubleClick += (_, _) => RestoreRequested?.Invoke(this, EventArgs.Empty);
    }

    public event EventHandler? RestoreRequested;
    public event EventHandler? ExitRequested;
    public event EventHandler? ToggleRequested;

    public void Show()
    {
        _notifyIcon.Visible = true;
        _notifyIcon.ShowBalloonTip(
            1500,
            "AppSkyWalker",
            "O aplicativo foi minimizado para a bandeja.",
            ToolTipIcon.Info);
    }

    public void Hide() => _notifyIcon.Visible = false;

    public void UpdateRunningState(bool isRunning)
    {
        _toggleItem.Text = isRunning ? "Desativar" : "Ativar";
        _notifyIcon.Text = isRunning ? "AppSkyWalker - ativo" : "AppSkyWalker - inativo";
    }

    private ContextMenuStrip BuildContextMenu()
    {
        var menu = new ContextMenuStrip();
        var restore = new ToolStripMenuItem("Restaurar");
        restore.Click += (_, _) => RestoreRequested?.Invoke(this, EventArgs.Empty);

        _toggleItem.Click += (_, _) => ToggleRequested?.Invoke(this, EventArgs.Empty);

        var exit = new ToolStripMenuItem("Sair");
        exit.Click += (_, _) => ExitRequested?.Invoke(this, EventArgs.Empty);

        menu.Items.Add(restore);
        menu.Items.Add(_toggleItem);
        menu.Items.Add(new ToolStripSeparator());
        menu.Items.Add(exit);
        return menu;
    }

    public void Dispose()
    {
        _notifyIcon.Visible = false;
        _notifyIcon.Dispose();
    }
}
