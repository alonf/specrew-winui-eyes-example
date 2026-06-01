using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using WinUIEyes.Core.Coordination;
using WinUIEyes.Core.Geometry;
using WinUIEyes.Core.Models;

namespace WinUIEyes.App.Views;

public sealed class EyesViewModel : INotifyPropertyChanged
{
    private readonly EyesSessionCoordinator _sessionCoordinator;
    private double _leftPupilX;
    private double _leftPupilY;
    private double _rightPupilX;
    private double _rightPupilY;

    public EyesViewModel(EyesSessionCoordinator sessionCoordinator, string windowId)
    {
        _sessionCoordinator = sessionCoordinator;
        SpawnCommand = new RelayCommand(() => _sessionCoordinator.RequestSpawn(windowId));

        _sessionCoordinator.PointerPublished += OnPointerPublished;
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    public ICommand SpawnCommand { get; }

    public double LeftPupilX
    {
        get => _leftPupilX;
        private set => SetField(ref _leftPupilX, value);
    }

    public double LeftPupilY
    {
        get => _leftPupilY;
        private set => SetField(ref _leftPupilY, value);
    }

    public double RightPupilX
    {
        get => _rightPupilX;
        private set => SetField(ref _rightPupilX, value);
    }

    public double RightPupilY
    {
        get => _rightPupilY;
        private set => SetField(ref _rightPupilY, value);
    }

    private void OnPointerPublished(object? sender, PointerSnapshot snapshot)
    {
        var result = GazeVectorCalculator.Calculate(new PointInt(0, 0), new SizeInt(160, 100), snapshot, 10d);
        LeftPupilX = result.OffsetX;
        LeftPupilY = result.OffsetY;
        RightPupilX = result.OffsetX;
        RightPupilY = result.OffsetY;
    }

    private void SetField<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value))
        {
            return;
        }

        field = value;
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
