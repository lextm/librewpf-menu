using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using System.Windows.Threading;

namespace LibreWpfMenuRepro;

public static class Program
{
    [STAThread]
    public static void Main()
    {
        Console.WriteLine("LibreWPF menu popup repro");
        Console.WriteLine("Expected: File menu opens and shows New/Open/Close items.");
        Console.WriteLine("Observed bug: top-level menu highlights/opens logically, but submenu items are not visible.");

        var app = new Application();
        app.Run(new MainWindow());
    }
}

public sealed class MainWindow : Window
{
    private readonly MenuItem _fileMenu;
    private readonly TextBlock _status;
    private readonly DispatcherTimer _statusTimer;
    private int _tick;

    public MainWindow()
    {
        Title = "LibreWPF Menu Popup Repro";
        Width = 720;
        Height = 420;

        var root = new DockPanel();
        Content = root;

        var menu = new Menu();
        DockPanel.SetDock(menu, Dock.Top);
        root.Children.Add(menu);

        _fileMenu = CreateTopLevelMenu("_File", "_New", "_Open", "_Close");
        menu.Items.Add(_fileMenu);
        menu.Items.Add(CreateTopLevelMenu("_Edit", "_Undo", "_Redo", "Cu_t"));
        menu.Items.Add(CreateTopLevelMenu("_View", "_Tool Windows", "_Status Bar"));
        menu.Items.Add(CreateTopLevelMenu("_Tools", "_Options", "_Extensions"));
        menu.Items.Add(CreateTopLevelMenu("_Help", "_About"));

        var panel = new StackPanel
        {
            Margin = new Thickness(16),
            Orientation = Orientation.Vertical
        };
        root.Children.Add(panel);

        panel.Children.Add(new TextBlock
        {
            Text = "Click File, or use the button below. In the bug, File opens logically but its submenu popup is not rendered.",
            TextWrapping = TextWrapping.Wrap,
            Margin = new Thickness(0, 0, 0, 12)
        });

        var openButton = new Button
        {
            Content = "Open File submenu",
            Width = 180,
            Height = 32,
            HorizontalAlignment = HorizontalAlignment.Left,
            Margin = new Thickness(0, 0, 0, 12)
        };
        openButton.Click += (_, _) => OpenFileMenu("button");
        panel.Children.Add(openButton);

        _status = new TextBlock
        {
            FontFamily = new FontFamily("Menlo, Consolas, monospace"),
            TextWrapping = TextWrapping.Wrap
        };
        panel.Children.Add(_status);

        Loaded += (_, _) =>
        {
            Console.WriteLine("Window loaded. Opening File submenu automatically on next dispatcher turn.");
            Dispatcher.BeginInvoke(DispatcherPriority.ApplicationIdle, () => OpenFileMenu("startup"));
        };

        _statusTimer = new DispatcherTimer(DispatcherPriority.Background)
        {
            Interval = TimeSpan.FromMilliseconds(500)
        };
        _statusTimer.Tick += (_, _) => UpdateStatus();
        _statusTimer.Start();
    }

    private static MenuItem CreateTopLevelMenu(string header, params string[] childHeaders)
    {
        var item = new MenuItem { Header = header };
        foreach (string childHeader in childHeaders)
        {
            item.Items.Add(new MenuItem { Header = childHeader });
        }

        return item;
    }

    private void OpenFileMenu(string source)
    {
        _fileMenu.UpdateLayout();
        _fileMenu.IsSubmenuOpen = true;
        _fileMenu.Dispatcher.BeginInvoke(DispatcherPriority.ApplicationIdle, () =>
        {
            Console.WriteLine($"[{source}] after open: {DescribeFileMenu()}");
            UpdateStatus();
        });
    }

    private void UpdateStatus()
    {
        _tick++;
        string text = DescribeFileMenu();
        _status.Text = $"tick={_tick}\n{text}\n\nIf Popup.IsOpen is true and Items.Count > 0, but no submenu is visible, the AddIn/menu registration layer is not involved; this is a popup rendering/hosting issue.";
        Console.WriteLine($"[tick {_tick}] {text}");
    }

    private string DescribeFileMenu()
    {
        Popup? popup = FindDescendant<Popup>(_fileMenu);
        return string.Join(
            Environment.NewLine,
            $"File.IsSubmenuOpen={_fileMenu.IsSubmenuOpen}",
            $"File.Items.Count={_fileMenu.Items.Count}",
            $"File.ItemHeaders={string.Join(", ", _fileMenu.Items.OfType<MenuItem>().Select(i => i.Header?.ToString()))}",
            $"Template.Popup.Found={popup != null}",
            $"Template.Popup.IsOpen={popup?.IsOpen.ToString() ?? "<null>"}",
            $"Template.Popup.Child={popup?.Child?.GetType().FullName ?? "<null>"}",
            $"Template.Popup.Placement={popup?.Placement.ToString() ?? "<null>"}",
            $"Template.Popup.PlacementTarget={(ReferenceEquals(popup?.PlacementTarget, _fileMenu) ? "FileMenuItem" : popup?.PlacementTarget?.GetType().Name ?? "<null>")}");
    }

    private static T? FindDescendant<T>(DependencyObject root) where T : DependencyObject
    {
        int count = VisualTreeHelper.GetChildrenCount(root);
        for (int i = 0; i < count; i++)
        {
            DependencyObject child = VisualTreeHelper.GetChild(root, i);
            if (child is T typed)
            {
                return typed;
            }

            T? nested = FindDescendant<T>(child);
            if (nested != null)
            {
                return nested;
            }
        }

        return null;
    }
}
