# Stock Candlestick Analyzer

A Windows Forms course project for loading historical stock-price CSV files, displaying OHLC candlestick charts, filtering by date, and marking recognized candlestick patterns.

## Project context

This is a cleaned-up archival version of a college course project, presented as a portfolio artifact rather than active production software.
(Spring 2026)

## Features

- Load one or more stock-data CSV files
- Display open-high-low-close data in a candlestick chart
- Filter the displayed range by start and end date
- Identify Marubozu and Engulfing patterns, including bullish and bearish variants
- Open selected files in separate chart windows

## Project structure

```text
Projects/Project 3/    Visual Studio C# Windows Forms project
sample-data/           Four AAPL CSV files for local demonstration
```

## Run locally

1. On Windows, open `Projects/Projects.slnx` in Visual Studio.
2. Build and run the `Project 3` project.
3. Select a CSV from `sample-data/` when prompted.

The application targets .NET Framework 4.8 and uses the built-in Windows Forms charting controls.

## Notes

This repository is a cleaned-up archival copy of a college project. It intentionally retains the original Windows Forms structure and pattern-recognition approach while removing generated build artifacts and reducing the included data to a small set of sample files.
