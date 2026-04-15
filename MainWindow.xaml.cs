using System;
using System.ComponentModel;
using System.IO;
using System.Windows;
using System.Windows.Input;
using System.Windows.Interop;
using AppSkyWalker.Models;
using AppSkyWalker.Services;
using AppSkyWalker.ViewModels;

namespace AppSkyWalker;

public partial class MainWindow : Window
{
    private const int ToggleTransparencyHotkeyId = 9001;
    private const uint WmHotkey = 0x0312;
    private const uint ModAlt = 0x0001;
    private const uint ModControl = 0x0002;
    private const uint VkT = 0x54;

    private readonly SettingsService _settingsService;
    private readonly MouseAutomationService _mouseAutomationService;
    private readonly TrayIconService _trayIconService;
    private readonly MainViewModel _viewModel;
    private HwndSource? _hotkeySource;
    private bool _isTransparencyHotkeyRegistered;
    private bool _isExiting;

    public MainWindow()
    {
        InitializeComponent();

        _settingsService = new SettingsService();
        var settings = _settingsService.Load();

        _viewModel = new MainViewModel(settings, ToggleAutomation);
        DataContext = _viewModel;

        _mouseAutomationService = new MouseAutomationService();
        _trayIconService = new TrayIconService(Path.Combine(AppContext.BaseDirectory, "Assets", "clock.ico"));

        _trayIconService.RestoreRequested += (_, _) => RestoreFromTray();
        _trayIconService.ExitRequested += (_, _) => ExitApplication();
        _trayIconService.ToggleRequested += (_, _) => Dispatcher.Invoke(ToggleAutomation);

        ApplySettings(settings);
        CoerceSafeStartupState();
        ApplyWindowTransparency();
        UpdateMovementBounds();
        UpdateStatus();

        Loaded += OnLoaded;
        LocationChanged += (_, _) => UpdateMovementBounds();
        SizeChanged += (_, _) => UpdateMovementBounds();
        Closing += OnClosing;
        StateChanged += OnStateChanged;

        _viewModel.PropertyChanged += ViewModelOnPropertyChanged;
    }

    protected override void OnSourceInitialized(EventArgs e)
    {
        base.OnSourceInitialized(e);

        var handle = new WindowInteropHelper(this).Handle;
        _hotkeySource = HwndSource.FromHwnd(handle);
        _hotkeySource?.AddHook(ProcessWindowMessage);
        _isTransparencyHotkeyRegistered = RegisterHotKey(
            handle,
            ToggleTransparencyHotkeyId,
            ModControl | ModAlt,
            VkT);
    }

    protected override void OnClosed(EventArgs e)
    {
        if (_isTransparencyHotkeyRegistered)
        {
            var handle = new WindowInteropHelper(this).Handle;
            UnregisterHotKey(handle, ToggleTransparencyHotkeyId);
            _isTransparencyHotkeyRegistered = false;
        }

        _hotkeySource?.RemoveHook(ProcessWindowMessage);
        _hotkeySource = null;

        base.OnClosed(e);
    }

    private IntPtr ProcessWindowMessage(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
    {
        if (msg == WmHotkey && wParam.ToInt32() == ToggleTransparencyHotkeyId)
        {
            ToggleFullTransparency();
            handled = true;
        }

        return IntPtr.Zero;
    }

    private void OnLoaded(object sender, RoutedEventArgs e)
    {
        UpdateMovementBounds();
    }

    private void ViewModelOnPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        switch (e.PropertyName)
        {
            case nameof(MainViewModel.TransparencyPercent):
                ApplyWindowTransparency();
                SaveSettings();
                break;

            case nameof(MainViewModel.SelectedMoveInterval):
            case nameof(MainViewModel.SelectedClickInterval):
            case nameof(MainViewModel.IsTopMost):
                Topmost = _viewModel.IsTopMost;
                SaveSettings();
                break;
        }
    }


    private void CoerceSafeStartupState()
    {
        // Evita iniciar completamente invisível por configuração persistida em 100%.
        if (_viewModel.TransparencyPercent >= 100)
        {
            _viewModel.TransparencyPercent = 0;
        }

        // Evita abrir fora da área visível do desktop.
        var workArea = SystemParameters.WorkArea;
        if (Left + Width < workArea.Left || Left > workArea.Right ||
            Top + Height < workArea.Top || Top > workArea.Bottom)
        {
            Left = Math.Max(workArea.Left + 40, 40);
            Top = Math.Max(workArea.Top + 40, 40);
        }
    }

    private void ApplySettings(AppSettings settings)
    {
        Left = settings.WindowLeft;
        Top = settings.WindowTop;
        Width = settings.WindowWidth;
        Height = settings.WindowHeight;
        Topmost = settings.KeepOnTop;
    }

    private void ApplyWindowTransparency()
    {
        var opacity = (100.0 - _viewModel.TransparencyPercent) / 100.0;
        Opacity = Math.Clamp(opacity, 0.0, 1.0);
    }

    private void ToggleFullTransparency()
    {
        _viewModel.TransparencyPercent = _viewModel.TransparencyPercent >= 100 ? 0 : 100;

        if (_viewModel.TransparencyPercent == 0)
        {
            Show();
            WindowState = WindowState.Normal;
            ShowInTaskbar = true;
            Activate();
        }
    }

    private void ToggleAutomation()
    {
        UpdateMovementBounds();

        if (_mouseAutomationService.IsRunning)
        {
            _mouseAutomationService.Stop();
            _viewModel.IsRunning = false;
        }
        else
        {
            _mouseAutomationService.Start(_viewModel.SelectedMoveInterval, _viewModel.SelectedClickInterval);
            _viewModel.IsRunning = _mouseAutomationService.IsRunning;
        }

        UpdateStatus();
        _trayIconService.UpdateRunningState(_viewModel.IsRunning);
        SaveSettings();
    }

    private void UpdateStatus()
    {
        _viewModel.StatusText = _viewModel.IsRunning
            ? $"Ativo · mover {_viewModel.SelectedMoveInterval:0.0}s · clicar {_viewModel.SelectedClickInterval:0.0}s"
            : "Inativo";
    }

    private void UpdateMovementBounds()
    {
        if (!IsLoaded)
        {
            return;
        }

        var topLeft = MouseMovementArea.PointToScreen(new System.Windows.Point(0, 0));
        var bottomRight = MouseMovementArea.PointToScreen(new System.Windows.Point(MouseMovementArea.ActualWidth, MouseMovementArea.ActualHeight));

        var bounds = new Rect(topLeft, bottomRight);
        _mouseAutomationService.UpdateBounds(bounds);
    }

    private void SaveSettings()
    {
        var settings = _viewModel.ToSettings(Left, Top, Width, Height);
        _settingsService.Save(settings);
    }

    private void RestoreFromTray()
    {
        Show();
        WindowState = WindowState.Normal;
        Activate();
        ShowInTaskbar = true;
        _trayIconService.Hide();
        UpdateMovementBounds();
    }

    private void ExitApplication()
    {
        _isExiting = true;
        _trayIconService.Hide();
        Close();
    }

    private void MinimizeToTray()
    {
        Hide();
        ShowInTaskbar = false;
        _trayIconService.UpdateRunningState(_viewModel.IsRunning);
        _trayIconService.Show();
    }

    private void OnClosing(object? sender, CancelEventArgs e)
    {
        if (!_isExiting)
        {
            e.Cancel = true;
            MinimizeToTray();
            return;
        }

        SaveSettings();
        _mouseAutomationService.Dispose();
        _trayIconService.Dispose();
    }

    private void OnStateChanged(object? sender, EventArgs e)
    {
        if (WindowState == WindowState.Minimized)
        {
            MinimizeToTray();
        }
    }

    private void TitleBar_OnMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        if (e.ClickCount == 2)
        {
            return;
        }

        if (e.LeftButton == MouseButtonState.Pressed)
        {
            DragMove();
            UpdateMovementBounds();
            SaveSettings();
        }
    }

    private void MinimizeButton_OnClick(object sender, RoutedEventArgs e)
    {
        WindowState = WindowState.Minimized;
    }

    private void CloseButton_OnClick(object sender, RoutedEventArgs e)
    {
        MinimizeToTray();
    }

    private void ShowWindowBounds_OnClick(object sender, RoutedEventArgs e)
    {
        UpdateMovementBounds();
    }

    [System.Runtime.InteropServices.DllImport("user32.dll", SetLastError = true)]
    private static extern bool RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, uint vk);

    [System.Runtime.InteropServices.DllImport("user32.dll", SetLastError = true)]
    private static extern bool UnregisterHotKey(IntPtr hWnd, int id);
}
