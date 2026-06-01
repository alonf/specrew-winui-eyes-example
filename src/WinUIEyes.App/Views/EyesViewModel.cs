using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using WinUIEyes.Core.Coordination;
using WinUIEyes.Core.Geometry;
using WinUIEyes.Core.Models;

namespace WinUIEyes.App.Views;

public sealed class EyesViewModel : INotifyPropertyChanged, IDisposable
{
    private const double MaxPupilOffset = 10d;
    private static readonly WindowBounds DefaultBounds =
        new(new PointInt(0, 0), new SizeInt(180, 120));

    private readonly EyesSessionCoordinator _sessionCoordinator;
    private Func<WindowBounds> _boundsProvider;
    private double _leftPupilX;
    private double _leftPupilY;
    private double _rightPupilX;
    private double _rightPupilY;

    public EyesViewModel(EyesSessionCoordinator sessionCoordinator, string windowId)
    {
        ArgumentNullException.ThrowIfNull(sessionCoordinator);

        _sessionCoordinator = sessionCoordinator;
        _boundsProvider = static () => DefaultBounds;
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

    /// <summary>
    /// Wires the live window-rectangle source so gaze is computed from this window's real desktop
    /// position and size instead of fixed defaults (FR-002/FR-003). Called once the host window exists.
    /// </summary>
    public void TrackWindow(Func<WindowBounds> boundsProvider)
    {
        ArgumentNullException.ThrowIfNull(boundsProvider);
        _boundsProvider = boundsProvider;
    }

    public void Dispose()
    {
        // Stop reacting to pointer updates once the window is gone so a closed-window view-model
        // does not keep recomputing gaze or leak through the coordinator event.
        _sessionCoordinator.PointerPublished -= OnPointerPublished;
    }

    private void OnPointerPublished(object? sender, PointerSnapshot snapshot)
    {
        var bounds = _boundsProvider();
        var result = GazeVectorCalculator.Calculate(bounds.TopLeft, bounds.Size, snapshot, MaxPupilOffset);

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
