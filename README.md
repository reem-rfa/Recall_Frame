# RecallFrame

تطبيق Windows Forms للبحث في لقطات الشاشة (OCR محلي بـ Tesseract + SQL Server).

## التشغيل لأول مرة
1. ثبّتي .NET SDK (النسخة المحددة في `Directory.Build.props`) وVisual Studio مع Workload: **.NET desktop development**.
2. شغّلي سكربتات `Database/` بالترتيب 001 → 004 (SSMS أو `sqlcmd -I`).
3. ضعي `eng.traineddata` (و`ara.traineddata`) داخل `RecallFrame.WinForms/tessdata/` — من tessdata_fast في GitHub.
4. عدّلي Connection String في `RecallFrame.WinForms/App.config` إن لزم، ثم افتحي `RecallFrame.sln` وشغّلي.

## الحالة
Scaffold: الحل والعقود وSQL والتنقل المؤقت جاهزة. الصفحات الحالية (`TemporaryNavigationForm`) مؤقتة؛ Repositories وOCR والمراقبة والبحث لم تُنفَّذ بعد. لم يُثبَت Build كامل على كل الأجهزة بعد.

## ملاحظة قاعدة محلية قديمة
إن أنشأتِ القاعدة سابقًا من سكربت قديم، احذفيها (`DROP DATABASE RecallFrameDb`، بيانات اختبار فقط) ثم شغّلي 001 → 004.
`App.config` يستخدم `(localdb)\MSSQLLocalDB`؛ إن كان جهازك على instance آخر (مثل `ProjectModels`) فعدّلي السطر محليًا ولا تدفعيه (`git update-index --skip-worktree`).

التفاصيل: `Docs/PROJECT_STRUCTURE.md`، `Docs/CONTRACTS.md`، `Docs/TEAM_WORKFLOW.md`.
