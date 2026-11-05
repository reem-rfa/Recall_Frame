# هيكل المشروع والملكية

الشجرة الكاملة والملكية: «دليل التنفيذ والتقسيم الرسمي» §3 و§5 (هو المرجع).

| الطالبة | الفورمات | الخدمات / المستودعات |
|---|---|---|
| 1 (الليدر) | ScreenshotDetailsForm, OcrReaderForm, AiDescriptionForm | TesseractOcrService, ScreenshotRepository |
| 2 | MainForm, ScreenshotSourcesForm, ProcessingStatusForm | MdiNavigationService, FolderMonitorService, ProcessingQueueService, SourceRepository, ProcessingJobRepository |
| 3 | HomeForm, SmartSearchForm, ImagePreviewForm | SearchService, SearchRepository |
| 4 | CollectionsForm, FavoritesForm, StatisticsForm | CollectionRepository, StatisticsRepository, TagRepository |

12 فورم فقط؛ لا `SearchResultsForm` (النتائج داخل SmartSearchForm). التفاصيل: `RecallFrame_Beginner_Friendly_Team_Agenda.md`.

## ما أُنشئ وما تُرك عمدًا
- **أُنشئ:** الحل، المشاريع الأربعة + المراجع، عقود Core، سكربتات SQL 001–004، `MainForm` فارغ (يبني Designer).
- **تُرك للفريق:** باقي الفورمات (من Designer فقط)، `SqlConnectionFactory` والـRepositories والـServices، `005_SeedDemoData.sql`، `AiDescription.cs`، `GeminiDescriptionService.cs`، `ScreenshotContentService.cs`، مجلد `Controls/` — كلها اختيارية في الدليل.
- **MDI + MenuStrip:** تُضبط في جلسة التأسيس (ساعة 3) داخل Designer.
