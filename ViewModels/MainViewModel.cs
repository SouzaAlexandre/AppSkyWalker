using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using AppSkyWalker.Helpers;
using AppSkyWalker.Models;

namespace AppSkyWalker.ViewModels;

public sealed class MainViewModel : INotifyPropertyChanged
{
    private readonly Action _toggleAction;
    private readonly Action _alternarModoTransparenciaAction;
    private double _selectedMoveInterval;
    private double _selectedClickInterval;
    private double _transparencyPercent;
    private bool _isRunning;
    private bool _isTopMost;
    private string _statusText = "Inativo";

    public MainViewModel(AppSettings settings, Action toggleAction, Action alternarModoTransparenciaAction)
    {
        _toggleAction = toggleAction;
        _alternarModoTransparenciaAction = alternarModoTransparenciaAction;

        AvailableIntervals = new ObservableCollection<double>(
            Enumerable.Range(0, 19).Select(i => 1.0 + (i * 0.5)));

        _selectedMoveInterval = settings.MoveIntervalSeconds;
        _selectedClickInterval = settings.ClickIntervalSeconds;
        _transparencyPercent = settings.PanelTransparencyPercent;
        _isTopMost = settings.KeepOnTop;

        ToggleCommand = new RelayCommand(_ => _toggleAction());
        AlternarModoTransparenciaCommand = new RelayCommand(_ => _alternarModoTransparenciaAction());
    }

    public ObservableCollection<double> AvailableIntervals { get; }

    public ICommand ToggleCommand { get; }

    public ICommand AlternarModoTransparenciaCommand { get; }

    public event PropertyChangedEventHandler? PropertyChanged;

    public double SelectedMoveInterval
    {
        get => _selectedMoveInterval;
        set => SetField(ref _selectedMoveInterval, value);
    }

    public double SelectedClickInterval
    {
        get => _selectedClickInterval;
        set => SetField(ref _selectedClickInterval, value);
    }

    public double TransparencyPercent
    {
        get => _transparencyPercent;
        set => SetField(ref _transparencyPercent, value);
    }

    public bool IsRunning
    {
        get => _isRunning;
        set
        {
            if (SetField(ref _isRunning, value))
            {
                OnPropertyChanged(nameof(ToggleButtonText));
            }
        }
    }

    public bool IsTopMost
    {
        get => _isTopMost;
        set => SetField(ref _isTopMost, value);
    }

    public string StatusText
    {
        get => _statusText;
        set => SetField(ref _statusText, value);
    }

    public string ToggleButtonText => IsRunning ? "Desativar" : "Ativar";

    public AppSettings ToSettings(double windowLeft, double windowTop, double windowWidth, double windowHeight)
    {
        return new AppSettings
        {
            MoveIntervalSeconds = SelectedMoveInterval,
            ClickIntervalSeconds = SelectedClickInterval,
            // A transparência é aplicada apenas em tempo de execução.
            // Ao reabrir o app, ele sempre volta a 0% para evitar iniciar invisível.
            PanelTransparencyPercent = 0,
            KeepOnTop = IsTopMost,
            WindowLeft = windowLeft,
            WindowTop = windowTop,
            WindowWidth = windowWidth,
            WindowHeight = windowHeight
        };
    }

    private bool SetField<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value))
        {
            return false;
        }

        field = value;
        OnPropertyChanged(propertyName);
        return true;
    }

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}
