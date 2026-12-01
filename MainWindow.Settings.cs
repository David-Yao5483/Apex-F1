using System.Globalization;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace ApexF1;

public sealed partial class MainWindow
{
    private bool _settingsOpen;
    private bool _reorderingTabs;

    private void RestoreNavigationPreferences()
    {
        var savedLanguage = ReadPreference(LanguageFile);
        UiLanguage.English = UiLanguage.UseEnglish(savedLanguage, CultureInfo.CurrentUICulture);
        DefaultLanguage.SelectedItem = DefaultLanguage.Items.OfType<ComboBoxItem>()
            .FirstOrDefault(item => Equals(item.Tag, savedLanguage)) ?? SystemLanguageOption;

        if (ReadPreference(TabOrderFile) is not { } savedOrder)
            return;

        var tabs = MainTabs.Items.ToDictionary(item => (string)item.Tag);
        var keys = savedOrder.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Where(tabs.ContainsKey).Concat(tabs.Keys).Distinct();
        var order = keys.Select(key => tabs[key]).ToArray();
        _reorderingTabs = true;
        try
        {
            MainTabs.Items.Clear();
            foreach (var tab in order)
                MainTabs.Items.Add(tab);
        }
        finally
        {
            _reorderingTabs = false;
        }
    }

    private void ApplySettingsLanguage()
    {
        Describe(SettingsButton, "设置", "Settings");
        SettingsHeading.Text = UiLanguage.Choose("设置", "Settings");
        DefaultLanguage.Header = UiLanguage.Choose("默认语言", "Default language");
        SystemLanguageOption.Content = UiLanguage.Choose("跟随系统", "Follow system");
        TabOrderHeading.Text = UiLanguage.Choose("顶部标签顺序", "Top tab order");
        if (_settingsOpen)
            PopulateTabOrder();
    }

    private void DefaultLanguage_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (!_settingsOpen || DefaultLanguage.SelectedItem is not ComboBoxItem { Tag: string language })
            return;

        SavePreference(LanguageFile, language);
        SetLanguage(UiLanguage.UseEnglish(language, CultureInfo.CurrentUICulture));
    }

    private void SettingsButton_Click(object sender, RoutedEventArgs e)
    {
        if (_settingsOpen)
        {
            CloseSettings();
            return;
        }

        OpenSettings();
    }

    private void OpenSettings()
    {
        if (_settingsOpen)
            return;

        PopulateTabOrder();
        SetSettingsOpen(true);
        SettingsPage.ChangeView(null, 0, null, disableAnimation: true);
        SlidePageIn(SettingsPage, 1);
    }

    private void SetSettingsOpen(bool open)
    {
        if (_settingsOpen == open)
            return;

        _settingsOpen = open;
        SettingsPage.Visibility = open ? Visibility.Visible : Visibility.Collapsed;
        Hub.Visibility = !open && _readerLink is null ? Visibility.Visible : Visibility.Collapsed;
        Reader.Visibility = !open && _readerLink is not null ? Visibility.Visible : Visibility.Collapsed;
        if (open)
        {
            UpdateBackNavigation();
            UpdateRefreshButton();
        }
    }

    private void CloseSettings()
    {
        SetSettingsOpen(false);
        UpdateBackNavigation();
        UpdateRefreshButton();
        SlidePageIn(_readerLink is null ? Hub : Reader, -1);
        SettingsButton.Focus(FocusState.Programmatic);
    }

    private void PopulateTabOrder(int focusIndex = -1, int direction = 0)
    {
        TabOrderRows.Children.Clear();
        for (var index = 0; index < MainTabs.Items.Count; index++)
        {
            var tab = MainTabs.Items[index];
            var actions = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 4 };
            var up = MakeTabMoveButton(tab, -1, index > 0);
            var down = MakeTabMoveButton(tab, 1, index < MainTabs.Items.Count - 1);
            actions.Children.Add(up);
            actions.Children.Add(down);

            var row = new Grid { ColumnSpacing = 12, Padding = new Thickness(12, 4, 4, 4) };
            row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            row.Children.Add(new TextBlock { Text = tab.Text, VerticalAlignment = VerticalAlignment.Center });
            Grid.SetColumn(actions, 1);
            row.Children.Add(actions);
            TabOrderRows.Children.Add(row);

            if (index == focusIndex)
            {
                var preferred = direction < 0 ? up : down;
                var alternate = direction < 0 ? down : up;
                (preferred.IsEnabled ? preferred : alternate).Focus(FocusState.Programmatic);
            }
        }
    }

    private Button MakeTabMoveButton(SelectorBarItem tab, int direction, bool enabled)
    {
        var button = new Button
        {
            Content = new FontIcon { Glyph = direction < 0 ? "\uE74A" : "\uE74B", FontSize = 16 },
            Style = (Style)Root.Resources["IconButtonStyle"],
            IsEnabled = enabled
        };
        if (direction < 0)
            Describe(button, $"将「{tab.Text}」前移", $"Move {tab.Text} earlier");
        else
            Describe(button, $"将「{tab.Text}」后移", $"Move {tab.Text} later");
        button.Click += (_, _) => MoveTab(tab, direction);
        return button;
    }

    private void MoveTab(SelectorBarItem tab, int direction)
    {
        var index = MainTabs.Items.IndexOf(tab);
        var destination = index + direction;
        if (index < 0 || destination < 0 || destination >= MainTabs.Items.Count)
            return;

        var selected = MainTabs.SelectedItem;
        _reorderingTabs = true;
        try
        {
            MainTabs.Items.RemoveAt(index);
            MainTabs.Items.Insert(destination, tab);
            MainTabs.SelectedItem = selected;
            if (selected is not null)
                _mainTabIndex = MainTabs.Items.IndexOf(selected);
        }
        finally
        {
            _reorderingTabs = false;
        }

        SavePreference(TabOrderFile, string.Join(",", MainTabs.Items.Select(item => (string)item.Tag)));
        PopulateTabOrder(destination, direction);
    }
}
