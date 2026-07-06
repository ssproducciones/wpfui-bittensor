using Microsoft.Win32;
using System;
using System.IO;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using Wpf.Ui.Controls;
using PdfAnalysisTool.Models;
using PdfAnalysisTool.Services;

namespace PdfAnalysisTool;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : FluentWindow
{
    private string? _selectedPdfPath;
    private string? _selectedDatabasePath;
    private readonly PdfAnalyzer _pdfAnalyzer;
    private readonly DatabaseService _databaseService;

    public MainWindow()
    {
        InitializeComponent();
        Appearance.SystemThemeWatcher.Watch(this);
        
        _pdfAnalyzer = new PdfAnalyzer();
        _databaseService = new DatabaseService();
    }

    /// <summary>
    /// Browse for PDF file
    /// </summary>
    private void OnBrowsePdfClick(object sender, RoutedEventArgs e)
    {
        var openFileDialog = new OpenFileDialog
        {
            Filter = "PDF files (*.pdf)|*.pdf|All files (*.*)|*.*",
            Title = "Select PDF File"
        };

        if (openFileDialog.ShowDialog() == true)
        {
            _selectedPdfPath = openFileDialog.FileName;
            SelectedFileText.Text = Path.GetFileName(_selectedPdfPath);
            UpdateAnalyzeButtonState();
        }
    }

    /// <summary>
    /// Browse for Access database file
    /// </summary>
    private void OnBrowseDatabaseClick(object sender, RoutedEventArgs e)
    {
        var openFileDialog = new OpenFileDialog
        {
            Filter = "Access Database (*.accdb;*.mdb)|*.accdb;*.mdb|All files (*.*)|*.*",
            Title = "Select Access Database"
        };

        if (openFileDialog.ShowDialog() == true)
        {
            _selectedDatabasePath = openFileDialog.FileName;
            SelectedDbText.Text = Path.GetFileName(_selectedDatabasePath);
            UpdateAnalyzeButtonState();
        }
    }

    /// <summary>
    /// Enable/disable analyze button based on selections
    /// </summary>
    private void UpdateAnalyzeButtonState()
    {
        AnalyzeButton.IsEnabled = !string.IsNullOrEmpty(_selectedPdfPath) && 
                                   !string.IsNullOrEmpty(_selectedDatabasePath);
    }

    /// <summary>
    /// Main analysis and matching workflow
    /// </summary>
    private async void OnAnalyzeClick(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrEmpty(_selectedPdfPath) || string.IsNullOrEmpty(_selectedDatabasePath))
            return;

        try
        {
            // Show progress
            AnalysisProgress.Visibility = Visibility.Visible;
            AnalyzeButton.IsEnabled = false;
            ResultsCard.Visibility = Visibility.Collapsed;
            PdfPreviewCard.Visibility = Visibility.Collapsed;

            // Step 1: Analyze PDF
            var pdfResult = await Task.Run(() => _pdfAnalyzer.AnalyzePdf(_selectedPdfPath));
            
            // Step 2: Connect to database and search
            _databaseService.Connect(_selectedDatabasePath);
            var searchResult = await Task.Run(() => _databaseService.FindClosestMatch(pdfResult));
            _databaseService.Disconnect();

            // Step 3: Display results
            DisplayResults(pdfResult, searchResult);
        }
        catch (Exception ex)
        {
            ShowError($"Analysis failed: {ex.Message}");
        }
        finally
        {
            AnalysisProgress.Visibility = Visibility.Collapsed;
            AnalyzeButton.IsEnabled = true;
        }
    }

    /// <summary>
    /// Display analysis results in the UI
    /// </summary>
    private void DisplayResults(PdfAnalysisResult pdfResult, SearchResult searchResult)
    {
        // Show PDF preview
        PdfContentText.Text = string.IsNullOrEmpty(pdfResult.ExtractedText) 
            ? "No text content extracted from PDF." 
            : pdfResult.ExtractedText.Substring(0, Math.Min(1000, pdfResult.ExtractedText.Length));
        PdfPreviewCard.Visibility = Visibility.Visible;

        // Show match results
        if (searchResult.IsMatchFound && searchResult.MatchedRecord != null)
        {
            CustomerNameText.Text = searchResult.MatchedRecord.CustomerName;
            ShopOrderText.Text = searchResult.MatchedRecord.ShopOrder;
            ElectricalPropertiesText.Text = searchResult.MatchedRecord.ElectricalProperties;
            
            MatchScoreBar.Value = searchResult.SimilarityScore * 100;
            MatchScoreText.Text = $"{searchResult.SimilarityScore:P0} match";
            
            ResultInfoBar.Title = "Match Found!";
            ResultInfoBar.Message = $"Found matching job record with {searchResult.SimilarityScore:P0} similarity.";
            ResultInfoBar.Severity = InfoBarSeverity.Success;
        }
        else
        {
            CustomerNameText.Text = "N/A";
            ShopOrderText.Text = "N/A";
            ElectricalPropertiesText.Text = "No matching record found in database.";
            
            MatchScoreBar.Value = 0;
            MatchScoreText.Text = "0% match";
            
            ResultInfoBar.Title = "No Match Found";
            ResultInfoBar.Message = "Could not find a matching job record in the database.";
            ResultInfoBar.Severity = InfoBarSeverity.Warning;
        }
        
        ResultInfoBar.IsOpen = true;
        ResultsCard.Visibility = Visibility.Visible;
    }

    /// <summary>
    /// Show error message
    /// </summary>
    private void ShowError(string message)
    {
        ResultInfoBar.Title = "Error";
        ResultInfoBar.Message = message;
        ResultInfoBar.Severity = InfoBarSeverity.Error;
        ResultInfoBar.IsOpen = true;
        ResultsCard.Visibility = Visibility.Visible;
    }
}