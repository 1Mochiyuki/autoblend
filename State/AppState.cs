using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;

public class AppState
{
    public ObservableCollection<Clip> Clips = [];
    private Clip? _selectedClip;
    private bool _isProcessing;

    public Clip? SelectedClip
    {
        get => _selectedClip;
        set
        {
            if (ReferenceEquals(_selectedClip, value)) return;

            _selectedClip = value;
            OnPropertyChanged();
        }
    }

    public bool isProcessing
    {
        get => _isProcessing;
        set
        {
            if (_isProcessing == value) return;
            _isProcessing = value;
            OnPropertyChanged();

        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(
        this, new PropertyChangedEventArgs(propertyName)
        );
    }



}
