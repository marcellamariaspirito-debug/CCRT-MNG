# CCRT-MNG

Windows desktop application (WPF, .NET Framework 4.6.1) that computes the **CCRT** (Core Conflictual Relationship Theme) from a **RAP** (Relational Anecdote Paradigm) coded in a Word document.

The app reads the comments a coder has added to the `.docx` file, aggregates the coded categories and produces a CCRT summary in two CSV files.

## Features

- **CCRT-SUM**: computes the CCRT of a single RAP (main feature).
- **CCRT-CMP**: comparison of two RAPs. The screen exists but is not implemented yet (buttons are disabled).
- **? > Information on CCRT-MNG**: application version and PC identification code.
- UI and text resources in English and Italian (based on the Windows display language).

## Usage

1. Start the app and open **CCRT-SUM** from the menu.
2. Click **Select RAP** and choose the RAP `.docx` file.
3. Click **Compute CCRT**. The computed CCRT is shown in the window and the CSV files are saved in the same folder as the `.docx`.

### Input file name

The file name must contain:

- `COD<number>`: the coder number, for example `COD3`.
- `T<number>` after `COD`: the timepoint, for example `T0` or `T1`.

Example: `Patient01_COD3_T1.docx`. If either is missing, an error message is shown and the computation stops. Matching is case-insensitive.

### Annotation format in the RAP

The RAP is a Word document with comments. Each comment can contain the following codes (with an index from 1 to 8):

| Code | Meaning |
|------|---------|
| `EVN n` | Event n (maximum 10). The **last number** in the comment is the event score |
| `W n` | Expressed wish (Wexp) |
| `(W) n` | Inferred wish (Winf) |
| `RO n` | Representation of the other |
| `RS n` | Representation of the self |

Calculation rules:

- An event is considered only if its score is **>= 2.5**.
- The coder's initials are the first word of the first comment.
- For each category, the app counts the events in which each code appears, takes the **3 most frequent** (ties are broken randomly) and computes their pervasiveness, i.e. the frequency divided by the number of coded events.
- The CCRT shown combines the most frequent wish (Wexp + Winf), the representation of the other and the representation of the self.

### Output files

Written to the folder of the `.docx`:

- `<yyyyMMdd_HHmm>_main_out_<initials>_<COD>_sum.csv`: total and coded events, average score, and for RS, RO, Wexp, Winf and Wexp+Winf the top 3 codes with frequency and pervasiveness.
- `<yyyyMMdd_HHmm>_raw_data_<initials>_<COD>_<Tn>_sum.csv`: one row per event with its score and a 1/0 flag for each code.

## Requirements

- Windows with .NET Framework 4.6.1 or later.
- The Information page needs the `wmic` command, which is missing from the most recent Windows 11 versions. The rest of the app does not depend on it.
- The `.docx` folder must be writable.

## Repository structure

```
CCRT-MNG.sln                 Visual Studio solution (contains only CCRT_MNG)
CCRT-MNG/                    Main project
  Views/                     XAML windows and UserControls
  ViewModel/                 ViewModels (MVVM)
  Helpers/                   RAPHelper, Service, RelayCommands
  Properties/                Strings (en) and Strings.it (it) resources, AssemblyInfo
  CCRT-MNG_Publish/          Already published output (ClickOnce)
  CCRT-MNG_Publish.zip       Archive of the same output
WpfApp3/                     Empty WPF project, not part of the solution
packages/                    NuGet packages
```

`WpfApp3` was created from the Visual Studio template and has never been used.

## Build

Requires Visual Studio 2017 or later with the ".NET desktop development" workload and the .NET Framework 4.6.1 targeting pack.

1. Open `CCRT-MNG.sln`.
2. Restore the NuGet packages.
3. Build with Visual Studio, or from the command line:

```
msbuild CCRT-MNG.sln /p:Configuration=Release
```

Output goes to `CCRT-MNG/bin/Release`. In the solution, the Debug configuration is mapped to Release.

NuGet dependencies:

- DocumentFormat.OpenXml 2.17.1: reads the comments of the `.docx`.
- Microsoft.Xaml.Behaviors.Wpf 1.1.39: XAML triggers and actions.

WPF runs only on Windows, so the project cannot be built on Linux or macOS.

## Publishing (ClickOnce)

In Visual Studio: **Build > Publish**. The settings are in `CCRT_MNG.csproj`: install from disk, updates disabled, manifests signed with `CCRT_MNG_TemporaryKey.pfx`.

The certificate is temporary and self-signed, so Windows may show an unknown publisher warning. For an official distribution, replace it with the certificate of the publishing organization.

The `CCRT-MNG_Publish` folder contains `setup.exe`, `CCRT-MNG.application` and the files in `Application Files/CCRT-MNG_1_0_0_0`. The manifest is at version 1.0.0.0, while the assembly version is 26.0.0.0.

## Known issues

- CCRT-CMP and `CcrtCodeViewModel` are incomplete.
- In `SavingMainOutTOCsvFile`, the third Wexp value uses `top3RO[2]` instead of `top3Wexp[2]`.
- With no valid events, the average score is NaN and resource indexes can be -1.
- Some error messages in the code are hard-coded and not localized.
- The file selection dialog does not filter by file extension.
