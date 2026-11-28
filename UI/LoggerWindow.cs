using System.Collections.Specialized;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.VisualTree;
using AutoBlend.Logging;
using Avalonia.Input;

namespace AutoBlend.UI
{
    public class LoggerWindow : Window
    {
        private readonly LogListBox _logList;

        public LoggerWindow()
        {
            Title = "Logger";
            Width = 720;
            Height = 450;
            Background = new SolidColorBrush(Color.Parse("#1c1c1c"));

            _logList = new LogListBox
            {
                ItemsSource = Logger.Entries,
                Background = new SolidColorBrush(Color.Parse("#1c1c1c")),
                FontFamily = new FontFamily("Consolas, Cascadia Mono, DejaVu Sans Mono"),
                FontSize = 12,
                ItemTemplate = new FuncDataTemplate<Logger.LogEntry>(BuildEntry),
            };

            ((INotifyCollectionChanged)Logger.Entries).CollectionChanged += OnEntriesChanged;
            Opened += (_, _) => _logList.Scroller?.ScrollToEnd();

            Content = _logList;
        }

        private sealed class LogListBox : ItemsControl
        {
            public ScrollViewer? Scroller { get; private set; }

            protected override Type StyleKeyOverride => typeof(ItemsControl);

            protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
            {
                base.OnApplyTemplate(e);
                Scroller = this.GetVisualDescendants().OfType<ScrollViewer>().FirstOrDefault();
            }

            protected override void PrepareContainerForItemOverride(Control container, object? item, int index)
            {
                base.PrepareContainerForItemOverride(container, item, index);
                if (container is ListBoxItem listBoxItem)
                {
                    listBoxItem.HorizontalAlignment = HorizontalAlignment.Stretch;
                    listBoxItem.HorizontalContentAlignment = HorizontalAlignment.Stretch;
                }
            }
        }

        private Grid BuildEntry(Logger.LogEntry? entry, INameScope nameScope)
        {
            var time = new TextBlock
            {
                Text = entry?.Time.ToString("HH:mm:ss") ?? string.Empty,
                Foreground = new SolidColorBrush(Color.Parse("#9a9a9a")),
                Margin = new Thickness(8, 2, 8, 2),
                VerticalAlignment = VerticalAlignment.Top,
            };

            var level = new TextBlock
            {
                Text = entry?.Level ?? string.Empty,
                Foreground = entry is null ? Brushes.Transparent : LevelBrush(entry.Level),
                MinWidth = 63,
                Margin = new Thickness(0, 2, 8, 2),
                VerticalAlignment = VerticalAlignment.Top,
            };

            var message = new SelectableTextBlock
            {
                Text = entry?.Message ?? string.Empty,
                Foreground = Brushes.WhiteSmoke,
                SelectionBrush = Brushes.CornflowerBlue,
                Cursor = new Cursor(StandardCursorType.Ibeam),
                TextWrapping = TextWrapping.Wrap,
                Margin = new Thickness(0, 2, 8, 2),
            };

            var row = new Grid
            {
                ColumnDefinitions = [with("Auto,Auto,*")],
                Children = { time, level, message },
            };
            Grid.SetColumn(time, 0);
            Grid.SetColumn(level, 1);
            Grid.SetColumn(message, 2);

            return row;
        }

        private static IBrush LevelBrush(string level) => level switch
        {
            "[ERROR]" => Brushes.IndianRed,
            "[WARN]" => Brushes.Goldenrod,
            "[DEBUG]" => Brushes.Gray,
            _ => Brushes.WhiteSmoke,
        };

        private void OnEntriesChanged(object? sender, NotifyCollectionChangedEventArgs e)
        {
            _logList.Scroller?.ScrollToEnd();
        }
    }
}
