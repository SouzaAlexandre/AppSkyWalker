using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Threading;

namespace AppSkyWalker.Services;

public sealed class MouseAutomationService : IDisposable
{
    private readonly DispatcherTimer _moveTimer;
    private readonly DispatcherTimer _clickTimer;
    private readonly Random _random = new();

    private Rect _movementBounds;
    private bool _hasBounds;

    public MouseAutomationService()
    {
        _moveTimer = new DispatcherTimer();
        _clickTimer = new DispatcherTimer();

        _moveTimer.Tick += (_, _) => MoveMouseInsideBounds();
        _clickTimer.Tick += (_, _) => SimulateClick();
    }

    public bool IsRunning { get; private set; }

    public void UpdateBounds(Rect bounds)
    {
        if (bounds.Width <= 1 || bounds.Height <= 1)
        {
            return;
        }

        _movementBounds = bounds;
        _hasBounds = true;
    }

    public void Start(double moveIntervalSeconds, double clickIntervalSeconds)
    {
        if (!_hasBounds)
        {
            return;
        }

        _moveTimer.Interval = TimeSpan.FromSeconds(Math.Max(0.5, moveIntervalSeconds));
        _clickTimer.Interval = TimeSpan.FromSeconds(Math.Max(0.5, clickIntervalSeconds));

        _moveTimer.Start();
        _clickTimer.Start();
        IsRunning = true;
    }

    public void Stop()
    {
        _moveTimer.Stop();
        _clickTimer.Stop();
        IsRunning = false;
    }

    private void MoveMouseInsideBounds()
    {
        if (!_hasBounds)
        {
            return;
        }

        var x = _random.Next((int)_movementBounds.Left + 2, (int)_movementBounds.Right - 2);
        var y = _random.Next((int)_movementBounds.Top + 2, (int)_movementBounds.Bottom - 2);

        SetCursorPos(x, y);
    }

    private void SimulateClick()
    {
        var inputs = new INPUT[]
        {
            new()
            {
                type = INPUT_MOUSE,
                U = new InputUnion
                {
                    mi = new MOUSEINPUT { dwFlags = MOUSEEVENTF_LEFTDOWN }
                }
            },
            new()
            {
                type = INPUT_MOUSE,
                U = new InputUnion
                {
                    mi = new MOUSEINPUT { dwFlags = MOUSEEVENTF_LEFTUP }
                }
            }
        };

        SendInput((uint)inputs.Length, inputs, Marshal.SizeOf<INPUT>());
    }

    public void Dispose()
    {
        Stop();
    }

    [DllImport("user32.dll", SetLastError = true)]
    private static extern bool SetCursorPos(int x, int y);

    [DllImport("user32.dll", SetLastError = true)]
    private static extern uint SendInput(uint nInputs, INPUT[] pInputs, int cbSize);

    private const uint INPUT_MOUSE = 0;
    private const uint MOUSEEVENTF_LEFTDOWN = 0x0002;
    private const uint MOUSEEVENTF_LEFTUP = 0x0004;

    [StructLayout(LayoutKind.Sequential)]
    private struct INPUT
    {
        public uint type;
        public InputUnion U;
    }

    [StructLayout(LayoutKind.Explicit)]
    private struct InputUnion
    {
        [FieldOffset(0)]
        public MOUSEINPUT mi;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct MOUSEINPUT
    {
        public int dx;
        public int dy;
        public uint mouseData;
        public uint dwFlags;
        public uint time;
        public IntPtr dwExtraInfo;
    }
}
