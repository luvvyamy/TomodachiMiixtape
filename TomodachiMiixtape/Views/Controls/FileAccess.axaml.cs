using System.Linq;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Avalonia.Platform.Storage;
using CommunityToolkit.Mvvm.Input;

namespace TomodachiMiixtape.Views.Controls;

public partial class FileAccess : UserControl
{
    public static readonly StyledProperty<string> HeaderTextProperty =
        AvaloniaProperty.Register<FileAccess, string>(
            nameof(HeaderText), defaultValue: string.Empty);
    public string HeaderText
    {
        get => GetValue(HeaderTextProperty);
        set => SetValue(HeaderTextProperty, value);
    }
    
    public static readonly StyledProperty<string> FilePathProperty =
        AvaloniaProperty.Register<FileAccess, string>(
            nameof(FilePath), defaultValue: string.Empty);
    public string FilePath
    {
        get => GetValue(FilePathProperty);
        set => SetValue(FilePathProperty, value);
    }
    
    public FileAccess()
    {
        InitializeComponent();
    }
    
    [RelayCommand]
    private async Task Browse()
    {
        var topLevel = TopLevel.GetTopLevel(this);
        var files = await topLevel!.StorageProvider.OpenFilePickerAsync(
            new FilePickerOpenOptions
            {
                AllowMultiple = false
            });

        FilePath = files.Count > 0 ? files[0].Path.LocalPath : string.Empty;
    }
}