namespace AppSkyWalker.Models;

public sealed class AppSettings
{
    public double MoveIntervalSeconds { get; set; } = 1.0;
    public double ClickIntervalSeconds { get; set; } = 1.0;
    public double PanelTransparencyPercent { get; set; } = 0.0;
    public bool KeepOnTop { get; set; } = true;
    public double WindowLeft { get; set; } = 120;
    public double WindowTop { get; set; } = 120;
    public double WindowWidth { get; set; } = 380;
    public double WindowHeight { get; set; } = 320;
}
