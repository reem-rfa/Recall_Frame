# RecallFrame: Deployment Audit Report

**Date:** 26 Nov 2026 · **Scope:** isolated copy `_SUBMISSION_READY\RecallFrame Final Submission`
**Original project:** `RecallFrame_Final_Submission` is unmodified (checked with a recursive diff; see §4).


> **Update 26 Nov 2026, 20:05:** after Reem confirmed the copy works, all changes below were applied to the main project folder (`RecallFrame_Final_Submission`), and the temporary `_SUBMISSION_READY` copy was removed. References to "the copy" now mean this folder.
---

## 1. Audit findings (machine-specific dependencies)

| # | Area | Finding | Severity | Resolution |
|---|---|---|---|---|
| 1 | Connection string | `App.config` pointed to `localhost\SQLEXPRESS`. A new machine with Visual Studio normally has only LocalDB, so the app could not connect | **Blocker** | Changed to `(localdb)\MSSQLLocalDB` (+ `Connect Timeout=30` for LocalDB's cold start) |
| 2 | Database creation | Required manual SSMS/`sqlcmd` steps, and `000_RunAll.sql` needs SQLCMD mode + `-I` | **Blocker** | `Setup.bat` / launcher run `000_RunAll.sql` automatically, with no `sqlcmd` needed |
| 3 | `sqlcmd` | Not installed with Visual Studio or LocalDB | High | Not required: the setup interprets `:on error exit`, `:setvar`, `:r` and `GO` itself |
| 4 | LocalDB instance | `MSSQLLocalDB` may not exist or may be stopped | High | Setup creates it if missing and starts it |
| 5 | Mark of the Web | Downloaded `.resx` files fail the build (MSB3821); Visual Studio warns | High | Documented ZIP unblocking; setup detects blocked files and offers to unblock **only files in its own folder** (asks first). Execution-policy bypass applies only to the single PowerShell process |
| 6 | .NET | Projects target `net8.0` / `net8.0-windows` (`RollForward=LatestMajor`) | Medium | Setup checks SDK ≥ 8 and WindowsDesktop runtime ≥ 8 |
| 7 | Tesseract 5.2.0 native libs | Need the VC++ 2015–2022 x64 runtime | Medium | Checked (warning only, since the app still runs and only OCR fails) |
| 8 | tessdata | `eng`/`ara.traineddata` included; path resolved from `AppContext.BaseDirectory` | OK | Setup verifies both files in the build output |
| 9 | NuGet | `Tesseract 5.2.0`, `Microsoft.Data.SqlClient 5.2.2`, `System.Configuration.ConfigurationManager 8.0.0` | OK | Restored by setup (needs internet on first run) |
| 10 | Inconsistent connection paths | `ScreenshotRepository` (l.18) and `SearchRepository` (l.19) read `ConfigurationManager` themselves, with a hardcoded `localhost\SQLEXPRESS` fallback; all other repositories use `SqlConnectionFactory` | **High** | **Fixed (rev. 2):** both now use `SqlConnectionFactory.ConnectionString`; fallbacks removed (§2a) |
| 11 | User-profile paths | Settings/cache use `%LOCALAPPDATA%` / `My Pictures` via `Environment.GetFolderPath` | OK | Portable across Windows usernames |
| 12 | `.vs\` folder | Contains `C:\Users\study\...` paths | Low | Excluded from the copy |
| 13 | `bin\` / `obj\` | Build output from the developer machine | Low | Excluded from the copy; rebuilt by setup |
| 14 | `005_SeedDemoData.sql` | Deletes rows; contains `E:\RecallFrame_Sync_Test` paths | Info | Never run (excluded by `000_RunAll.sql` and blocked by the setup's safety scan) |
| 15 | Gemini AI | Needs `GEMINI_API_KEY` env var | Info | Optional; documented. All other features work without it |
| 16 | Debug vs Release | No configuration-specific settings | OK | Setup builds **Release**; Visual Studio F5 (Debug) also works |
| 17 | `Tools\` projects | Outside the solution; read the same `App.config` | OK | Unchanged; not built by setup |

## 2. Modifications (isolated copy only)

| File | Change |
|---|---|
| `RecallFrame.WinForms\App.config` | `Server=localhost\SQLEXPRESS` → `Server=(localdb)\MSSQLLocalDB`, added `Connect Timeout=30`; comment translated to English |
| `README.md` | Replaced with the submission README (old manual steps kept in §6) |
| `Setup.bat` | **New**: first-time setup |
| `Launch_RecallFrame.bat` | **New**: one-click launcher with DB init and validation |
| `Deployment\RecallFrame.Deploy.ps1` | **New**: shared engine (Windows PowerShell 5.1, `System.Data.SqlClient`, no extra modules) |
| `DEPLOYMENT_AUDIT_REPORT.md` | **New**: this report |

| `RecallFrame.DataAccess\Database\SqlConnectionFactory.cs` | **Rev. 2:** added read-only `ConnectionString` property (throws if `Initialize` was not called); `CreateConnection()` uses it |
| `RecallFrame.DataAccess\Repositories\ScreenshotRepository.cs` | **Rev. 2:** constructor fallback `ConfigurationManager … ?? "Server=localhost\SQLEXPRESS…"` → `SqlConnectionFactory.ConnectionString`; `using System.Configuration` removed |
| `RecallFrame.DataAccess\Repositories\SearchRepository.cs` | **Rev. 2:** same change |
| `Deployment\RecallFrame.Deploy.ps1` | **Rev. 2:** server, LocalDB instance and database are read from `App.config` (no hardcoded server); launcher rebuilds if the exe's config differs from `App.config`, and refuses to start if they still differ; connection test reports `@@SERVERNAME / DB_NAME()`; running-app check limited to this folder |

**Not changed:** any other `.cs`, `.Designer.cs`, `.resx`, `.csproj`, `.sln`, SQL script, schema, UI, theme, or business logic.

## 2a. Connection path audit (rev. 2)

**Single source of truth:** `RecallFrame.WinForms\App.config` → `RecallFrameDatabase`.

| Consumer | How it gets the connection string (after fix) |
|---|---|
| `Program.cs` | Reads `App.config` once → `SqlConnectionFactory.Initialize(...)` (the only `ConfigurationManager` call in the solution) |
| Collection, ContactMessage, ProcessingJob, ProcessingStatusRead, Source, Statistics, Tag repositories | `SqlConnectionFactory.CreateConnection()` (unchanged) |
| `ScreenshotRepository`, `SearchRepository` | `SqlConnectionFactory.ConnectionString` (was: own `ConfigurationManager` read + SQLEXPRESS fallback) |
| `OcrProcessingWorker`, `AutoDescriptionWorker`, `FolderMonitorService`, `ProcessingQueueService`, `SearchService` | No direct DB access; use the repositories above |
| `TesseractOcrService`, `GeminiImageDescriptionService` | No DB access |
| `Tools\RepositoryTests` | Reads `App.config` → `SqlConnectionFactory.Initialize` (unchanged; runs before constructing repositories) |
| `Setup.bat` / `Launch_RecallFrame.bat` | Parse `App.config` for server/instance/database; validate with the **built** `RecallFrame.WinForms.dll.config`, which must equal `App.config` |

Check: `grep -rn "SQLEXPRESS\|ConfigurationManager" --include=*.cs` now finds only `Program.cs` (`ConfigurationManager`), with no `SQLEXPRESS`. Every constructor call site (`Program.cs`, `MdiNavigationService`, `ImagePreviewForm`, `SearchResultsForm`, `SmartSearchForm`, `AutoDescriptionWorker`, `RepositoryTests`) runs after `Initialize`. If one ever ran before it, the app would now fail with a clear message instead of silently connecting to a different server.

### Safety guarantees built into the setup
- SQL comes only from the `:r` list in `Database\000_RunAll.sql`. `005_*` is refused by name.
- Each script is scanned before it runs. Any `DELETE`/`TRUNCATE`/`DROP` statement aborts setup.
- Row counts of all 8 tables are captured before and after. Any decrease aborts with **DATA PRESERVATION CHECK FAILED**.
- All scripts are idempotent (`IF ... IS NULL` / `IF NOT EXISTS`), so repeated runs only create what is missing.
- Launch mode skips the scripts entirely when the DB and all 8 tables already exist.
- The app's **own** connection string (from the built `RecallFrame.WinForms.dll.config`) is opened and queried before the app is started.
- The build refuses to run while RecallFrame is open (locked exe).

## 3. Test results

> **Rev. 2 status:** the connection-string consolidation was **not compiled or run**. No .NET SDK is reachable from my environment (nuget.org is blocked), and desktop control still can't show or type into Explorer/terminals. A second attempt on 26 Nov 19:52 also failed. It did show that a `RecallFrame.WinForms.exe` (probably your original build) was running, which is why the running-app check now only looks at this folder.
>
> **Rev. 1 status:** I could **not** run tests on Windows. My shell is a Linux VM, and computer-use control of your desktop failed: screenshots showed an empty desktop, and File Explorer and terminals allow clicks only. **None of the runtime tests below were executed.** Only the static checks in 3a ran.

### 3a. Executed (static)

| Test | Result |
|---|---|
| Original folder unchanged: `diff -rq` original vs copy (excluding `.vs`, `bin`, `obj`) | **PASS**: differences are only `App.config` plus the new files |
| Copy has no `bin`, `obj`, `.vs`; 141 source files present | **PASS** |
| `000_RunAll.sql` parse with the setup's rules → plan `001, 002, 003, 004, 006` | **PASS** |
| Every referenced script exists | **PASS** |
| `GO` batch split: 001=1, 002=2, 003=2, 004=3, 006=3 batches | **PASS** |
| Destructive-SQL scan: 001–006 (excluding 005) safe; **005 correctly rejected** | **PASS** |
| `.bat`/`.ps1` pure ASCII with CRLF line endings (required by cmd / PS 5.1) | **PASS** |
| Rev. 2: no `SQLEXPRESS` / stray `ConfigurationManager` left in any `.cs` | **PASS** (grep) |
| Rev. 2: original folder still unchanged | **PASS** (diff: only the copy's 6 changed + 4 new files differ) |
| Manual code review of the PS script for PS 5.1 pitfalls | Fixed: native stderr under `ErrorActionPreference=Stop`; comment-only batches; added global `trap` |

Python ports of the script's regexes were used for the SQL checks. The PowerShell script itself was **not executed**.

### 3b. Not executed: please run these on Windows (≈15 min)

| # | Scenario | How | Expected |
|---|---|---|---|
| 1 | Fresh setup, path with spaces, no bin/obj **(also compiles the rev. 2 C# change)** | Double-click `Setup.bat` in the copy | Ends with **SETUP COMPLETED**; log shows `Database: RecallFrameDb on (localdb)\MSSQLLocalDB (from App.config)` and 8 tables |
| 2 | No existing DB | Before #1, check `SqlLocalDB info MSSQLLocalDB` / SSMS for `RecallFrameDb` on `(localdb)\MSSQLLocalDB` | Log says *"does not exist - it will be created"* |
| 3 | Repeated setup | Run `Setup.bat` again | Succeeds; *"Existing records preserved"* |
| 4 | Launch | `Launch_RecallFrame.bat` | App opens; log shows *"Application connection OK: <PC>\LOCALDB#… / RecallFrameDb … identical connection string"* |
| 4b | Same DB for app and launcher (rev. 2) | Add a source + search in the app, close it, run the launcher again | Launcher log's screenshot count = images you added (proves Screenshot/Search repos hit the same LocalDB DB) |
| 5 | Monitoring + OCR | File → Screenshot sources → add `TestData\Screenshots` | 5 images appear; Processing Status reaches Completed |
| 6 | Search | Search a word visible in `Code.png` | Result found |
| 7 | Favorites / Collections | Favorite an image; create a collection and add it | Visible in Favorites / Collections |
| 8 | Contact Us | Help → Contact Us → submit | Row in `ContactMessages` |
| 9 | Data preservation | Close the app, run `Setup.bat` and `Launch_RecallFrame.bat` again | Row counts in the log ≥ previous; all data still in the app |
| 10 | Different directory | Copy the folder elsewhere (delete its `bin`/`obj`), run `Launch_RecallFrame.bat` directly | Builds automatically, then launches |
| 11 | Different Windows user / clean PC | Best: a second Windows account or a VM with VS 2022 | Same as #1–#4 (LocalDB is per-user, so a new user gets an empty DB, as expected) |
| 12 | Blocked ZIP | Zip the folder, download/copy it with MOTW, extract without unblocking | Setup reports blocked files and asks Y/N |

## 4. Remaining dependencies (cannot be bundled)
- .NET 8 SDK (or Visual Studio 2022 with .NET desktop development)
- SQL Server Express LocalDB
- VC++ 2015–2022 x64 runtime (OCR only)
- Internet access for the first NuGet restore

## 5. Unresolved issues / notes
1. **Runtime tests not executed** (§3b). This is the main open item before submission.
2. **Location of the copy:** permission to write in `Downloads` was not granted, so the copy sits inside the original folder under `_SUBMISSION_READY\`. Move `RecallFrame Final Submission` out (e.g. to `Downloads`) before zipping, and **don't zip the original folder** (it would include the copy). The nested location itself doesn't affect the build (the copy has its own `Directory.Build.props`).
3. LocalDB databases are **per Windows user**. Data you create while testing stays in your profile and is **not** part of the ZIP. The professor starts with an empty database, by design.
4. If the professor only has SQL Server Express (no LocalDB), setup stops with install instructions; README §6 shows the manual SQLEXPRESS alternative.
5. Test runs will create `bin\`, `obj\` and `Deployment\Logs\` inside the copy. Delete them before zipping (not required for the build, but keeps the ZIP small and free of your paths).

## 6. Rev. 3: database created by the app itself (26 Nov, 19:58)

**Trigger:** the screenshot showing *Cannot open database "RecallFrameDb"… Login failed for user 'LAPTOP-HVDPTNKL\study'* came from the **original** project (`RecallFrame_Final_Submission\RecallFrame.WinForms\bin\Debug`, built 19:55, `Server=localhost\SQLEXPRESS`), not from this copy (never built). It also showed a real gap: opening with F5 or the exe skipped the launcher, so nothing created the DB.

| File | Change |
|---|---|
| `RecallFrame.DataAccess\Database\DatabaseInitializer.cs` | **New.** On startup: connects to `master` with the App.config server (LocalDB auto-starts), checks the 8 tables; if any are missing, runs the `:r` scripts of `000_RunAll.sql` (005 refused, DELETE/TRUNCATE/DROP refused), then re-verifies. Does nothing if the DB is complete |
| `RecallFrame.WinForms\Program.cs` | Before `SqlConnectionFactory.Initialize`: reads App.config (clear message if missing), calls `DatabaseInitializer.EnsureCreated`, and shows an actionable error dialog and exits if it fails |
| `RecallFrame.WinForms\RecallFrame.WinForms.csproj` | Copies `Database\*.sql` (except 005) to `bin\…\Database\` |
| `README.md` | Visual Studio section updated |

**Test status:** not compiled or run (same environment limits as rev. 2). Verify with §3b #1–#4, plus: open **this copy's** `RecallFrame.sln` in Visual Studio and press F5 with no prior setup; the Home page should load without the database error.
