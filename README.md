# RecallFrame

تطبيق Windows Forms للبحث في لقطات الشاشة (OCR محلي بـ Tesseract + SQL Server).

## التشغيل لأول مرة
1. ثبّتي .NET SDK (النسخة المحددة في `Directory.Build.props`) وVisual Studio مع Workload: **.NET desktop development**.
2. شغّلي سكربتات `Database/` بالترتيب 001 → 004 (SSMS أو `sqlcmd -I`).
3. ضعي `eng.traineddata` (و`ara.traineddata`) داخل `RecallFrame.WinForms/tessdata/` — من tessdata_fast في GitHub.
4. عدّلي Connection String في `RecallFrame.WinForms/App.config` إن لزم، ثم افتحي `RecallFrame.sln` وشغّلي.

التفاصيل: `Docs/PROJECT_STRUCTURE.md`، `Docs/CONTRACTS.md`، `Docs/TEAM_WORKFLOW.md`.
