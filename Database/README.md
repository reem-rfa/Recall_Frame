# RecallFrame

Smart Screenshot Search & Management System: a Windows Forms (.NET 8) desktop app with local OCR
(Tesseract, English + Arabic) and a SQL Server LocalDB database.

**Quick start:** unblock the ZIP → extract → double-click **`Setup.bat`** → double-click **`Launch_RecallFrame.bat`**.
You don't need to run any SQL, edit a connection string, or open SSMS.

---

## 1. System requirements

| Requirement | Notes |
|---|---|
| Windows 10 / 11, 64-bit | Windows PowerShell 5.1 (built into Windows) runs the setup |
| **.NET 8 SDK** (x64) or newer | Includes the Windows Desktop Runtime. Installed with Visual Studio 2022 (**.NET desktop development** workload) or from https://dotnet.microsoft.com/download/dotnet/8.0 |
| **SQL Server Express LocalDB** | Installed with Visual Studio by default. Otherwise: Visual Studio Installer → *Individual components* → **SQL Server Express LocalDB** |
| Visual C++ 2015–2022 Redistributable (x64) | Needed by the OCR engine. Usually already present; otherwise https://aka.ms/vs/17/release/vc_redist.x64.exe |
| Internet (first setup only) | NuGet packages are downloaded from nuget.org |

Not required: SSMS, `sqlcmd`, SQL Server Express, administrator rights.

---

## 2. Installation (downloaded ZIP)

Windows marks downloaded files as untrusted ("Mark of the Web"). Visual Studio and the build refuse some blocked files, so **unblock the ZIP before extracting it**:

1. Right-click the downloaded ZIP → **Properties**.
2. On the **General** tab, tick **Unblock** → **OK**.
3. Extract to any folder, e.g. `C:\Users\<you>\Documents\RecallFrame`. Paths with spaces are supported.
   Don't run the scripts from inside the ZIP viewer.

If you forget step 2, `Setup.bat` detects the blocked files and offers to unblock **only the files inside the RecallFrame folder** (it asks first). No system-wide security setting is changed.

---

## 3. First-time setup: `Setup.bat`

Double-click **`Setup.bat`**. It runs these steps, and stops at the first failure with a **HOW TO FIX** line:

1. Checks Windows, the .NET 8 SDK and Desktop Runtime, the VC++ runtime and LocalDB.
2. Creates (if needed) and starts the LocalDB instance `MSSQLLocalDB`.
3. Creates **`RecallFrameDb`** with the project's own scripts (`Database\000_RunAll.sql`). Existing data is preserved.
4. Verifies all 8 tables.
5. Restores NuGet packages and builds the solution (Release).
6. Checks the executable, the OCR language files, and the app's connection string.

It is safe to run more than once. Every run writes a log to `Deployment\Logs\`.

## 4. Launching: `Launch_RecallFrame.bat`

Double-click **`Launch_RecallFrame.bat`**. Before the window opens, it:

- starts LocalDB,
- creates/repairs `RecallFrameDb` if it is missing or incomplete (existing data is never touched),
- verifies the 8 tables and tests the app's own connection string,
- builds the app if it hasn't been built yet,
- starts RecallFrame.

To try it quickly, choose **File → Screenshot sources** and add the sample folder `TestData\Screenshots`.

## 5. Visual Studio (optional)

1. (Optional) Run `Setup.bat` once to check prerequisites. The app also creates `RecallFrameDb` by itself on first start, from F5 or from the exe.
2. Open `RecallFrame.sln` in Visual Studio 2022 or newer.
3. `RecallFrame.WinForms` is the startup project. Press **F5**.

The connection string (`RecallFrame.WinForms\App.config`) already points to `(localdb)\MSSQLLocalDB` with Windows Authentication.

## 6. Database details

| Item | Value |
|---|---|
| Server | `(localdb)\MSSQLLocalDB` (Windows Authentication, no password) |
| Database | `RecallFrameDb` (data files are created in the current user's profile) |
| Scripts | `Database\000_RunAll.sql` → `001_CreateDatabase`, `002_CreateTables`, `003_CreateRelations`, `004_CreateIndexes`, `006_ContactMessages` |
| Tables | ScreenshotSources, Screenshots, ProcessingJobs, Tags, ScreenshotTags, Collections, CollectionScreenshots, ContactMessages |
| Demo data | `005_SeedDemoData.sql` is optional and is **never** run automatically (it deletes existing rows) |

The setup runs `000_RunAll.sql` itself, so `sqlcmd` isn't required. It also refuses to run any script that contains `DELETE`, `TRUNCATE` or `DROP`, and compares the row counts of every table before and after. To use SQL Server Express instead, change `Server=` in `App.config` to `localhost\SQLEXPRESS` and run the scripts with `sqlcmd -S localhost\SQLEXPRESS -E -C -I -i 000_RunAll.sql` from the `Database` folder.

## 7. Troubleshooting

| Message / symptom | Fix |
|---|---|
| `.NET 8 SDK (or newer) was not found` | Install the .NET 8 SDK x64, then rerun `Setup.bat` |
| `SQL Server Express LocalDB is not installed` | Install it (see section 1), then rerun |
| `Could not start LocalDB instance` | In a terminal: `SqlLocalDB stop MSSQLLocalDB` then `SqlLocalDB start MSSQLLocalDB`; restart Windows if it persists |
| `NuGet restore failed` | Check the internet connection or proxy, then rerun |
| `Files are blocked by Windows` / build error `MSB3821` | Unblock the ZIP (section 2) and extract again |
| `RecallFrame is currently running` | Close the app, then rerun |
| OCR jobs show **Failed** | Install the VC++ x64 runtime (section 1) and restart the app |
| SmartScreen warns about the `.bat` files | **More info → Run anyway** (only for this trusted ZIP) |
| AI Description is disabled | Optional feature: `setx GEMINI_API_KEY "<key>"`, then restart the app |

Logs: `Deployment\Logs\setup_*.log` and `launch_*.log`.

---

More: `Docs/PROJECT_STRUCTURE.md`, `Docs/CONTRACTS.md`, `Docs/TEAM_WORKFLOW.md`, `DEPLOYMENT_AUDIT_REPORT.md`.
