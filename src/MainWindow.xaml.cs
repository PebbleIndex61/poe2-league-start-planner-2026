using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace PoE2Planner;

/// <summary>
/// Main window of the PoE 2 league start planner.
/// Hosts the build browser and the leveling checklist.
/// </summary>
public partial class MainWindow : Window
{
    private readonly BuildBrowser _buildBrowser = new BuildBrowser();

    private readonly LevelingGuide _levelingGuide = new LevelingGuide();

    private readonly List<StarterBuild> _allBuilds;

    public MainWindow()
    {
        InitializeComponent();

        _allBuilds = _buildBrowser.GetBuilds();

        BuildsDataGrid.ItemsSource = _allBuilds;

        List<string> classFilters = new List<string> { "All" };
        classFilters.AddRange(_buildBrowser.GetClasses(_allBuilds));
        ClassFilterComboBox.ItemsSource = classFilters;
        ClassFilterComboBox.SelectedIndex = 0;

        ComplexityFilterComboBox.ItemsSource = new List<string> { "All", "Beginner", "Intermediate", "Advanced" };
        ComplexityFilterComboBox.SelectedIndex = 0;

        BudgetFilterComboBox.ItemsSource = new List<string> { "All", "Ssf", "LowBudget", "Trade" };
        BudgetFilterComboBox.SelectedIndex = 0;

        if (_allBuilds.Count > 0)
        {
            BuildsDataGrid.SelectedIndex = 0;
            ShowBuildDetails(_allBuilds[0]);
        }

        ChecklistBuildComboBox.ItemsSource = _allBuilds.Select(build => build.Name).ToList();
        ChecklistBuildComboBox.SelectedIndex = 0;

        FilterSummaryTextBlock.Text = "Showing " + _allBuilds.Count + " of " + _allBuilds.Count + " builds.";

        LoadChecklist();
    }

    private void ApplyFiltersButton_Click(object sender, RoutedEventArgs e)
    {
        IEnumerable<StarterBuild> filtered = _allBuilds;

        string classFilter = ClassFilterComboBox.SelectedItem as string;

        if (!string.IsNullOrEmpty(classFilter) && classFilter != "All")
        {
            filtered = filtered.Where(build => string.Equals(build.Class, classFilter, StringComparison.OrdinalIgnoreCase));
        }

        string complexityFilter = ComplexityFilterComboBox.SelectedItem as string;

        if (!string.IsNullOrEmpty(complexityFilter) && complexityFilter != "All")
        {
            filtered = filtered.Where(build => build.Complexity.ToString() == complexityFilter);
        }

        string budgetFilter = BudgetFilterComboBox.SelectedItem as string;

        if (!string.IsNullOrEmpty(budgetFilter) && budgetFilter != "All")
        {
            filtered = filtered.Where(build => build.Budget.ToString() == budgetFilter);
        }

        List<StarterBuild> result = filtered.ToList();

        BuildsDataGrid.ItemsSource = result;
        FilterSummaryTextBlock.Text = "Showing " + result.Count + " of " + _allBuilds.Count + " builds.";

        if (result.Count > 0)
        {
            BuildsDataGrid.SelectedIndex = 0;
        }
        else
        {
            BuildDetailsTextBlock.Text = "No builds match the selected filters.";
        }
    }

    private void BuildsDataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (BuildsDataGrid.SelectedItem is StarterBuild build)
        {
            ShowBuildDetails(build);
        }
    }

    private void ShowBuildDetails(StarterBuild build)
    {
        BuildDetailsTextBlock.Text =
            build.Name + " · " + build.Class + " · " + build.Playstyle + Environment.NewLine +
            "Complexity: " + build.Complexity + " · Budget: " + build.Budget + Environment.NewLine +
            "Key gems: " + build.KeyGems + Environment.NewLine +
            "Notes: " + build.Notes;
    }

    private void ChecklistBuildComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        LoadChecklist();
    }

    private void LoadChecklistButton_Click(object sender, RoutedEventArgs e)
    {
        LoadChecklist();
    }

    private void LoadChecklist()
    {
        if (ChecklistBuildComboBox.SelectedItem is not string buildName)
        {
            return;
        }

        List<LevelingStep> steps = _levelingGuide.GetChecklist(buildName);

        ChecklistDataGrid.ItemsSource = steps;
        ChecklistSummaryTextBlock.Text = "Checklist for " + buildName + " · " + steps.Count + " steps";
    }
}
