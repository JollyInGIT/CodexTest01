# DataVizTool

DataVizTool is a .NET Framework 4.8 WPF starter application for importing ordered tabular or time-series data, selecting which numeric columns to display, viewing a zoomable line chart, and creating processed series for visualization workflows.

## Current capabilities

- WPF desktop project targeting .NET Framework 4.8.
- Imports common delimited text formats such as CSV, TSV, TXT, LOG, and DAT files.
- Detects header rows, preserves column names, and creates one numeric `DataSeries` per numeric column.
- Uses a `Datetime`, `Date`, `Time`, or `Timestamp` column as the X axis when present; otherwise row order is used.
- Lets users choose which imported columns are visible after import.
- Shows selected columns in a custom WPF chart that supports mouse-wheel zoom and drag-to-pan.
- Creates derived series using offset, scale, numerical differentiation, and trapezoidal integration operations.
- Uses an MVVM-oriented structure so more chart features and richer import adapters can be added cleanly.

## Example input

```csv
Id,Datetime,AdaptPress,Feedback1,Feedback2,Feedback3,Feedback4,GroupNum
1,2026-06-08 09:50:24.346,10125,9796,0,0,0,1
2,2026-06-08 09:50:24.374,6000,9793,0,0,0,1
```

For data shaped like this, `Datetime` becomes elapsed seconds on the X axis, and numeric columns such as `AdaptPress` and `Feedback1` can be toggled independently in the selectable-column list.

## Suggested next steps

1. Add import adapters for Excel, MDF/MF4, JSON, binary logs, or domain-specific time-series files.
2. Add a processing pipeline UI so multiple operations can be chained and replayed.
3. Add chart legends, cursor readouts, export-to-image, and multi-axis support.
4. Add unit tests for import and processing services.

## Build

Open `DataVizTool.sln` in Visual Studio 2022 on Windows with the .NET Framework 4.8 developer pack installed, then build and run the `DataVizTool` project.
