# PDF Analysis Tool - Job Matching

A modern C# WPF application with Material Design GUI that analyzes PDF files and finds matching job records from a Microsoft Access database.

## Features

- **Modern Material Design UI** - Built with WPF UI (Fluent Design System)
- **PDF Analysis** - Extracts text content and keywords from PDF files using PdfPig
- **Database Integration** - Connects to Microsoft Access databases (.accdb, .mdb)
- **Smart Matching** - Finds the closest matching job record based on content similarity
- **Results Display** - Shows customer name, shop order, and electrical properties

## Requirements

- .NET 10.0 or later
- Windows 10 version 17763.0 or later
- Microsoft Access Database Engine (for .accdb files) or Jet OLEDB (for .mdb files)

## Usage

1. **Select PDF File** - Click "Browse PDF..." to select a PDF file to analyze
2. **Select Database** - Click "Browse Database..." to select your Microsoft Access database
3. **Analyze & Match** - Click "Analyze PDF & Find Match" to:
   - Extract text content from the PDF
   - Search the database for matching records
   - Display the closest match with customer name, shop order, and electrical properties

## Database Schema Support

The application automatically detects common column names:
- Customer/Client Name: `customer`, `client`, `name`, `company`, `cust`
- Shop Order: `order`, `shop order`, `so`, `job`, `work order`, `wo`, `job number`
- Electrical Properties: `electrical`, `properties`, `specs`, `specifications`, `details`, `voltage`, `power`

## Project Structure

```
PdfAnalysisTool/
├── Models/
│   └── JobRecord.cs          # Data models for job records and search results
├── Services/
│   ├── PdfAnalyzer.cs        # PDF text extraction and analysis
│   └── DatabaseService.cs    # Access database connection and search
├── MainWindow.xaml           # Main application UI
├── MainWindow.xaml.cs        # UI code-behind with event handlers
├── App.xaml                  # Application resources and styling
└── app.manifest              # Application manifest
```

## Dependencies

- **Wpf.Ui** - Modern WPF UI controls and theming
- **PdfPig** - PDF text extraction library
- **System.Data.OleDb** - Microsoft Access database connectivity
- **CommunityToolkit.Mvvm** - MVVM support (optional for future enhancements)

## Matching Algorithm

The application uses a multi-factor similarity scoring algorithm:

1. **Identifier Matching** (50% weight) - Exact or partial matches of order numbers, job IDs
2. **Keyword Matching** (30% weight) - Overlap of extracted keywords from PDF
3. **Word Overlap** (20% weight) - Common words between PDF and database records
4. **Electrical Terms** (bonus) - Matching electrical specification terms

Matches with a score above 10% are considered valid results.