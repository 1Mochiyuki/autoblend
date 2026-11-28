using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Templates;

namespace AutoBlend.UI;

internal class ClipQueue : ListBox
{
    protected override Type StyleKeyOverride => typeof(ListBox);

    public ClipQueue(AppState state)
    {
        ItemsSource = state.Clips;
        Margin = new Thickness(10);
        ItemTemplate = new FuncDataTemplate<Clip>((clip, _) => new TextBlock
        {
            Text = clip?.FileName ?? string.Empty
        });
    }
}
