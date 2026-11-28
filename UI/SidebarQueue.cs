using System.Collections.ObjectModel;
using Avalonia.Controls;
using Avalonia.Controls.Templates;

public class SidebarQueue : ListBox
{
    public SidebarQueue(ObservableCollection<Clip> clips)
    {
        ItemsSource = clips;
        ItemTemplate = new FuncDataTemplate<Clip>(
        (clip, _) => new TextBlock
        {
            Text = clip?.FileName ?? string.Empty
        }

        );

        this.SelectionChanged += (_, _) =>
        {

        };

    }

}
