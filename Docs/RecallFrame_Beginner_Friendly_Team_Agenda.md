# 🧭 RecallFrame — دليل الفريق العملي (للمبتدئات)

> **RecallFrame — Smart Screenshot Search**
> **الإصدار:** 1.0 — 5 نوفمبر 2026 | **الفريق:** 4 طالبات | **المدة:** 5 أيام
> **التقنية:** C# Windows Forms (.NET 8) · SQL Server LocalDB · Tesseract OCR · GitHub
>
> ⚠️ **هذا الملف خطة تنفيذ، وليس تقريرًا بأن الأشياء انتهت.** كل حالة "موجود" تحت مبنية على فحص ملفات المشروع في 5 نوفمبر 2026 (فحص ملفات فقط، **بدون Build أو تشغيل**). وكل وصف للتصميم مبني على **12 لقطة Figma مرفقة** (لم أفتح رابط Figma نفسه).

---

## 📌 خلاصة في 60 ثانية

1. المشروع 4 مشاريع داخل Solution واحد: **WinForms** (الشاشات) · **Core** (العقود المشتركة) · **Services** (الشغل الفعلي) · **DataAccess** (SQL).
2. عندنا **12 Form**، لكل طالبة **3**. لا نزيد ولا ننقص.
3. **ممنوع SQL داخل الأزرار.** الفورم تنادي Interface، والـRepository يكتب SQL.
4. **ما نعدّل Core أو SQL بدون موافقة الليدر.**
5. كل وحدة تشتغل في **Branch خاص بها** وترفع Pull Request.
6. الهدف الأول: **رحلة صورة كاملة** تشتغل (اكتشاف ← OCR ← حفظ ← بحث ← تنظيم) قبل أي تجميل.

**رموز الحالة المستخدمة:**

| الرمز | المعنى |
|---|---|
| ✅ **موجود** | الملف موجود فعلًا في المشروع |
| 🆕 **ننشئه** | غير موجود، ولازم ينشأ |
| ✏️ **نعدّله** | موجود وفيه تنفيذ أولي، نكمل عليه (لا نعيد بناءه) |
| 👁️ **للاستخدام فقط** | موجود، تستدعينه ولا تعدّلينه |
| ❓ **يحتاج تحقق** | الفحص ما أثبت وجوده |

---

# 📂 أولًا: خلّونا نتعرف على مشروعنا — دليل المجلدات خطوة بخطوة

## 1.1 شجرة المشروع (الموجود فعلًا ✅ والمخطط 🆕)

```text
RecallFrame/
│
├── RecallFrame.sln                          ✅
├── Directory.Build.props                    ✅  (نسخة .NET من مكان واحد)
├── README.md  .gitignore                    ✅
│
├── RecallFrame.WinForms/                    ✅  ← الشاشات
│   ├── Program.cs                           ✅  (نقطة البداية)
│   ├── App.config                           ✅  (Connection String)
│   ├── Forms/
│   │   ├── Platform/
│   │   │   ├── MainForm (.cs/.Designer.cs/.resx)   ✅ فيه تنفيذ أولي
│   │   │   ├── ScreenshotSourcesForm        🆕
│   │   │   ├── ProcessingStatusForm         🆕
│   │   │   └── _.cs                         ❓ ملف فاضي زائد (يُحذف باتفاق الفريق)
│   │   ├── Content/                         ✅ مجلد فاضي
│   │   │   ├── ScreenshotDetailsForm        🆕
│   │   │   ├── OcrReaderForm                🆕
│   │   │   └── AiDescriptionForm            🆕
│   │   ├── Search/                          ✅ مجلد فاضي
│   │   │   ├── HomeForm                     🆕
│   │   │   ├── SmartSearchForm              🆕
│   │   │   └── ImagePreviewForm             🆕
│   │   └── Library/                         ✅ مجلد فاضي
│   │       ├── CollectionsForm              🆕
│   │       ├── FavoritesForm                🆕
│   │       └── StatisticsForm               🆕
│   ├── Navigation/
│   │   └── MdiNavigationService.cs          ✅ (صفحات مؤقتة TemporaryNavigationForm)
│   └── tessdata/                            ✅ مجلد + README (ملفات اللغة ناقصة 🆕)
│
├── RecallFrame.Core/                        ✅  ← العقود المشتركة
│   ├── Models/        ScreenshotItem, ScreenshotSource, ProcessingJob, Tag, Collection   ✅
│   ├── DTOs/          SearchCriteria, SearchResultDto, OcrResult, LibraryStatisticsDto   ✅
│   ├── Enums/         OcrStatus, SearchField, OcrLanguage                                ✅
│   └── Interfaces/    11 واجهة (كلها موجودة بتوقيعات)                                     ✅
│
├── RecallFrame.Services/                    ✅  ← الشغل الفعلي
│   ├── Monitoring/    FolderMonitorService, ProcessingQueueService     🆕
│   ├── OCR/           TesseractOcrService                              🆕
│   └── Search/        SearchService                                    🆕
│
├── RecallFrame.DataAccess/                  ✅  ← التخزين (SQL)
│   ├── Database/      SqlConnectionFactory.cs                          ✅
│   └── Repositories/  Screenshot, Tag, Source, ProcessingJob,
│                      Search, Collection, Statistics                   🆕 (7 ملفات)
│
├── Database/          001 → 004 .sql                                   ✅
├── TestData/Screenshots/                                               ✅ فاضي (صور الاختبار 🆕)
└── Docs/              PROJECT_STRUCTURE, CONTRACTS, TEAM_WORKFLOW      ✅
```

> 💡 **لا تنشئين `Designer.cs` أو `resx` يدويًا.** Visual Studio ينشئهم لما تضيفين Form.

## 1.2 كل مجلد: وش هو؟ وش فيه؟ ومين يشتغل فيه؟

### 🖥️ `RecallFrame.WinForms` — "اللي يشوفه المستخدم"

| المجلد/الملف | وش نحط فيه؟ | ليش نحتاجه؟ | مين؟ | غيري تعدّل؟ | مثال |
|---|---|---|---|---|---|
| `Forms/Platform` | الإطار العام: MainForm + مصادر الصور + حالة المعالجة | الشاشة الأم اللي تحتضن باقي الشاشات | الطالبة 2 | ❌ بإذن | `ScreenshotSourcesForm` |
| `Forms/Content` | شاشات محتوى الصورة | عرض/تعديل بيانات صورة واحدة | الطالبة 1 | ❌ | `OcrReaderForm` |
| `Forms/Search` | المعرض والبحث والمعاينة | الوصول السريع للصور | الطالبة 3 | ❌ | `HomeForm` |
| `Forms/Library` | المجموعات والمفضلة والإحصائيات | تنظيم المكتبة | الطالبة 4 | ❌ | `CollectionsForm` |
| `Navigation` | `MdiNavigationService`: **المكان الوحيد** اللي يقرر كيف تنفتح الشاشات | عشان ما نكرر `new Form().Show()` في كل مكان | الطالبة 2 | ❌ | `OpenHome()` |
| `Program.cs` | أول ما يشتغل التطبيق: يجهز الاتصال ويفتح `MainForm` | نقطة التجميع | الليدر + 2 | ❌ بالتنسيق | `SqlConnectionFactory.Initialize(...)` |
| `App.config` | Connection String لجهازك | كل جهاز له LocalDB مختلف | كل وحدة محليًا | ⚠️ لا ترفعين تعديلك الشخصي | `(localdb)\MSSQLLocalDB` |
| `tessdata` | ملفات لغة Tesseract (`eng`, `ara`) | بدونها OCR ما يشتغل | الطالبة 1 | ❌ | `ara.traineddata` |

### 📜 `RecallFrame.Core` — "الاتفاقيات المشتركة"

لا يحتوي شاشات ولا SQL. فقط **تعريفات** يشترك فيها الجميع.

| المجلد | الفرق بالبساطة | مثال من مشروعنا |
|---|---|---|
| `Models` | **شكل البيانات المحفوظة** (صف في جدول) | `ScreenshotItem` = صورة واحدة |
| `DTOs` | **شكل بيانات للنقل** بين طبقتين (مو جدول) | `SearchResultDto` = نتيجة بحث |
| `Enums` | **قائمة قيم ثابتة** | `OcrStatus` = Pending/Processing/Completed/Failed |
| `Interfaces` | **"عقد"**: وش لازم يسوي الكلاس، بدون ما نقول كيف | `IOcrService` = "عطني مسار صورة، أرجّع نص" |

> 🔒 **أي تغيير هنا يمس الجميع → تنسّقين مع الليدر أولًا.**

### ⚙️ `RecallFrame.Services` — "الشغل الفعلي"

| المجلد | وش فيه | مين | ليش مو داخل الفورم؟ |
|---|---|---|---|
| `Monitoring` | مراقبة المجلد + طابور المعالجة | الطالبة 2 | المراقبة تشتغل حتى لو ما فتحتي أي شاشة |
| `OCR` | `TesseractOcrService` | الطالبة 1 | OCR ثقيل؛ لو بالزر **يجمّد** البرنامج |
| `Search` | `SearchService` | الطالبة 3 | نفس منطق البحث تستعمله أكثر من شاشة |

### 🗄️ `RecallFrame.DataAccess` — "الكلام مع SQL Server"

| المجلد/الملف | وش فيه | ملاحظة |
|---|---|---|
| `Database/SqlConnectionFactory.cs` ✅ | يفتح الاتصال. **مصدر اتصال واحد** يستلم النص من `App.config` عن طريق `Program.cs` | لا تكتبين Connection String في أي فورم |
| `Repositories` | كل ملف `XxxRepository` فيه **كل** استعلامات SQL لمجاله | `SELECT/INSERT/UPDATE/DELETE` تكون هنا فقط |

### 📁 ملفات وأدلة أخرى

| الاسم | وش هو |
|---|---|
| `RecallFrame.sln` | ملف الـSolution؛ تفتحينه في Visual Studio وفيه المشاريع الأربعة |
| `Database/` | سكربتات SQL المشتركة 001→004؛ **هي المصدر الوحيد للجداول** |
| `TestData/` | صور اختبار آمنة (عربي/إنجليزي/مختلط/بدون نص) — بدون بيانات شخصية |
| `Docs/` | وثائق الفريق (هيكل، عقود، سير العمل) |
| `README.md` | طريقة التشغيل لأول مرة |
| `.gitignore` | يقول لـGit وش يتجاهل (`.vs`, `bin`, `obj`, `.mdf`, `.zip`...) |

## 1.3 امتدادات الملفات

| الامتداد | المعنى |
|---|---|
| `.cs` | كود C# |
| `.Designer.cs` | كود تصميم الفورم يولده Visual Studio |
| `.resx` | موارد الفورم (نصوص/صور) |
| `.sql` | سكربت قاعدة بيانات |
| `.csproj` | إعدادات المشروع (المراجع والحزم) |
| `.sln` | ملف الـSolution |
| `.md` | توثيق Markdown |
| `.gitignore` | قائمة الملفات اللي Git يتجاهلها |

**الفورم الواحدة = 3 ملفات مترابطة، وليست 3 فورمات:**

```text
HomeForm.cs            ← الكود اللي تكتبينه (الأزرار والمنطق)
HomeForm.Designer.cs   ← يولده Visual Studio من التصميم المرئي
HomeForm.resx          ← الموارد
```

> ⚠️ **لا تعدّلين `Designer.cs` يدويًا** إلا للضرورة. صمّمي من نافذة Designer (السحب والإفلات)، وVisual Studio يكتب الباقي.

## 1.4 كيف المشاريع تشتغل مع بعض؟

| الطبقة | بالتشبيه |
|---|---|
| **WinForms** | 🪟 الواجهة الأمامية للمطعم: اللي يشوفه الزبون |
| **Core** | 📋 قائمة الطعام المتفق عليها: الكل يتكلم نفس اللغة |
| **Services** | 👩‍🍳 الطباخات: يسوّون الشغل الفعلي |
| **DataAccess** | 🧺 أمينة المخزن: تجيب وتحفظ |
| **SQL Server** | 🏬 المخزن نفسه |

**رحلة لقطة شاشة:**

```text
المستخدم يختار مجلد ──► FolderMonitorService يكتشف صورة جديدة
        │
        ▼
ScreenshotRepository.InsertAsync  ──►  SQL Server (Screenshots)
        │
        ▼
ProcessingQueueService ينشئ Job (ProcessingJobs)
        │
        ▼
IOcrService ◄── TesseractOcrService (الطالبة 1) يرجّع OcrResult
        │
        ▼
Queue يحدّث: ScreenshotRepository.UpdateOcrTextAsync + حالة الـJob
        │
        ▼
HomeForm / SmartSearchForm تعرض وتبحث ──► المفضلة/المجموعات/الإحصائيات
```

**قاعدة الاتجاه:** `Form → Interface (Core) → Repository (DataAccess) → SQL`. الفورم **لا تعرف** أن SQL موجود.

## 1.5 وين أحط كودي؟

| أبغى أسوي... | أحطه في |
|---|---|
| شاشة نص OCR | `WinForms/Forms/Content/` |
| تنفيذ Tesseract | `Services/OCR/` |
| استعلامات SQL للصور | `DataAccess/Repositories/` |
| شاشة بحث | `WinForms/Forms/Search/` |
| شاشة مجموعات | `WinForms/Forms/Library/` |
| مراقبة مجلد | `Services/Monitoring/` |
| تغيير Interface أو Model أو جدول | **كلّمي الليدر أول** |

---

# 👭 ثانيًا: التوزيع النهائي — 12 Form

| الطالبة | المجال | الفورمات الثلاثة | غير الواجهات |
|---|---|---|---|
| **1 — الليدر** 👑 | OCR & Image Content | `ScreenshotDetailsForm` · `OcrReaderForm` · `AiDescriptionForm` | Tesseract · `ScreenshotRepository` · مراجعة الدمج |
| **2** | Platform & Monitoring | `MainForm` · `ScreenshotSourcesForm` · `ProcessingStatusForm` | MDI/Navigation · FileSystemWatcher · Queue · `SourceRepository` · `ProcessingJobRepository` |
| **3** | Home & Smart Search | `HomeForm` · `SmartSearchForm` · `ImagePreviewForm` | `SearchService` · `SearchRepository` |
| **4** | Library Management | `CollectionsForm` · `FavoritesForm` · `StatisticsForm` | `CollectionRepository` · `StatisticsRepository` · `TagRepository` |

**قرارات ثابتة:**
- ❌ لا `SearchResultsForm`. النتائج داخل `SmartSearchForm`، و`OpenSearchResults(criteria)` يفتح/يحدّث نفس الشاشة.
- ❌ لا جدول Favorites: نستخدم `Screenshots.IsFavorite`.
- ❌ لا Contact Us (بتوجيه الدكتورة كما نقلتِه)؛ مع التذكير أن ملف المتطلبات المكتوب ذكره، فيُؤكَّد كتابيًا.
- ⚙️ نافذة Settings الصغيرة داخل `MainForm` موجودة وليست فورمًا أساسيًا.
- 🤖 Gemini **اختياري ومؤجل**؛ الوصف اليدوي هو المطلوب.

---

# 📑 ثالثًا: ملفاتك — وش تنشئين؟ وش تعدّلين؟ ووين مكانها؟

### كيف أنشئ ملف في Visual Studio؟

| النوع | الخطوات |
|---|---|
| **Windows Form** | Solution Explorer ← كليك يمين على مجلدك (مثل `Forms/Content`) ← **Add → Form (Windows Forms)** ← اكتبي الاسم (مثل `OcrReaderForm.cs`) ← Add |
| **Service / Repository** | كليك يمين على المجلد ← **Add → Class** ← الاسم ← Add. ثم اكتبي `: IOcrService` مثلًا ودعي VS ينشئ الدوال (Ctrl + . ← Implement interface) |
| **ملف موجود** | افتحيه وعدّلي الدالة المناسبة. **لا تنشئين كلاس بنفس الاسم.** |

> ✋ **قبل لا تنشئين أي Interface أو Model: تأكدي أنه موجود في `Core`.** كلها موجودة، تُنفَّذ ولا تُعاد كتابتها.

## 👑 الطالبة 1 — الليدر

| الملف | المسار | الحالة | كيف؟ | الغرض | النتيجة المتوقعة |
|---|---|---|---|---|---|
| `ScreenshotDetailsForm` | `WinForms/Forms/Content/` | 🆕 | Add → Form | تفاصيل صورة وتعديل العنوان والوسوم | تفتح بـ`screenshotId` وتحفظ |
| `OcrReaderForm` | `WinForms/Forms/Content/` | 🆕 | Add → Form | عرض/تصحيح نص OCR | نص قابل للتعديل والحفظ |
| `AiDescriptionForm` | `WinForms/Forms/Content/` | 🆕 | Add → Form | وصف يدوي (Gemini لاحقًا) | حفظ الوصف في `AiDescription` |
| `TesseractOcrService.cs` | `Services/OCR/` | 🆕 | Add → Class، `: IOcrService` | OCR عربي/إنجليزي | يرجّع `OcrResult` |
| `ScreenshotRepository.cs` | `DataAccess/Repositories/` | 🆕 | Add → Class، `: IScreenshotRepository` | حفظ واسترجاع الصور | CRUD يعمل مع SQL |
| `IScreenshotRepository` · `IOcrService` | `Core/Interfaces/` | ✅ 👁️ | — | تُنفَّذ فقط | — |
| `ITagRepository` | `Core/Interfaces/` | ✅ 👁️ | — | تستدعينه في `ScreenshotDetailsForm` (التنفيذ عند الطالبة 4) | — |
| `ScreenshotItem` · `Tag` · `OcrResult` · `OcrLanguage` | `Core/...` | ✅ 👁️ | — | تستخدمينها | — |
| `SqlConnectionFactory.cs` | `DataAccess/Database/` | ✅ 👁️ | — | اتصال موحّد | `CreateConnection()` |
| `eng.traineddata` · `ara.traineddata` | `WinForms/tessdata/` | 🆕 | تنزيل من tessdata_fast ونسخ للمجلد | بدونها OCR ما يشتغل | تُنسخ بجانب الـexe تلقائيًا |
| صور اختبار (عربي/إنجليزي/مختلط/بدون نص) | `TestData/Screenshots/` | 🆕 | نسخ ملفات | اختبار OCR | 4 صور على الأقل |
| `Core/*` · `Database/*.sql` | — | ✅ | — | **أنتِ تعتمدين التعديلات عليها** | — |

**قبل ما تبدئين — تأكدي من ملفاتك:**
- [ ] فتحت `RecallFrame.sln` ونجح **Rebuild Solution**
- [ ] وصلت لـ`Forms/Content` و`Services/OCR` و`Repositories`
- [ ] تأكدت أن الـInterfaces موجودة ولن أنشئها من جديد
- [ ] نزّلت `eng.traineddata` و`ara.traineddata`
- [ ] أنشأت Branch `feature/ocr-content`

## 👩‍💻 الطالبة 2 — Platform & Monitoring

| الملف | المسار | الحالة | كيف؟ | الغرض | النتيجة المتوقعة |
|---|---|---|---|---|---|
| `MainForm` (.cs/.Designer.cs/.resx) | `WinForms/Forms/Platform/` | ✏️ | افتحيه وكمّلي | الإطار الأم (MDI + MenuStrip + Sidebar + Settings) | **لا تعيدين بناءه** |
| `MdiNavigationService.cs` | `WinForms/Navigation/` | ✏️ | افتحيه | استبدال `TemporaryNavigationForm` بالفورمات الحقيقية تدريجيًا | كل `OpenXxx` يفتح شاشته الحقيقية بدون نسخ مكررة |
| `ScreenshotSourcesForm` | `WinForms/Forms/Platform/` | 🆕 | Add → Form | اختيار مجلد + مراقبة | يحفظ في `ScreenshotSources` |
| `ProcessingStatusForm` | `WinForms/Forms/Platform/` | 🆕 | Add → Form | جدول المهام وRetry | حالات صحيحة |
| `FolderMonitorService.cs` | `Services/Monitoring/` | 🆕 | Add → Class | `FileSystemWatcher` + Scan | يكتشف مرة واحدة |
| `ProcessingQueueService.cs` | `Services/Monitoring/` | 🆕 | Add → Class، `: IProcessingQueueService` | طابور + ينادي `IOcrService` | مهمة واحدة نشطة لكل صورة |
| `SourceRepository.cs` | `DataAccess/Repositories/` | 🆕 | Add → Class، `: ISourceRepository` | حفظ المصدر | Get/Save/Delete |
| `ProcessingJobRepository.cs` | `DataAccess/Repositories/` | 🆕 | Add → Class، `: IProcessingJobRepository` | سجل المهام | Insert/Mark*/Retry |
| `_.cs` | `Forms/Platform/` | ❓ | — | كلاس فاضي زائد | يُحذف باتفاق الفريق |
| `Program.cs` | `WinForms/` | ✏️ 👁️ | بالتنسيق مع الليدر | التجميع (Composition Root) | — |
| Interfaces المذكورة + `IOcrService` + `IScreenshotRepository` | `Core/Interfaces/` | ✅ 👁️ | — | تستخدمينها | **لا OCR ولا ScreenshotRepository ثانية** |

**قبل ما تبدئين:**
- [ ] Rebuild Solution ناجح، وشغّلت البرنامج ورأيت MainForm
- [ ] عرفت وين `MdiNavigationService` و`TemporaryNavigationForm`
- [ ] أعرف الـInterfaces اللي أنفّذها (`ISourceRepository`, `IProcessingJobRepository`, `IProcessingQueueService`)
- [ ] لن أنشئ OCR أو ScreenshotRepository
- [ ] Branch `feature/platform-monitoring`

## 👩‍💻 الطالبة 3 — Home & Smart Search

| الملف | المسار | الحالة | كيف؟ | الغرض | النتيجة المتوقعة |
|---|---|---|---|---|---|
| `HomeForm` | `WinForms/Forms/Search/` | 🆕 | Add → Form | أحدث الصور | بيانات حقيقية من SQL |
| `SmartSearchForm` | `WinForms/Forms/Search/` | 🆕 | Add → Form | بحث + نتائج بداخلها | مقتطف ونوع التطابق |
| `ImagePreviewForm` | `WinForms/Forms/Search/` | 🆕 | Add → Form | الصورة الأصلية + تكبير | بدون تشويه |
| `SearchService.cs` | `Services/Search/` | 🆕 | Add → Class، `: ISearchService` | تحقق من `SearchCriteria` | يمنع البحث الفارغ |
| `SearchRepository.cs` | `DataAccess/Repositories/` | 🆕 | Add → Class، `: ISearchRepository` | استعلام البحث | يرجّع `SearchResultDto` |
| `SearchCriteria` · `SearchResultDto` · `SearchField` | `Core/` | ✅ 👁️ | — | تستخدمينها | — |
| `IScreenshotRepository` | `Core/Interfaces/` | ✅ 👁️ | — | `GetRecentAsync`, `GetByIdAsync` | **لا ScreenshotRepository ثانية** |

**قبل ما تبدئين:**
- [ ] Rebuild ناجح · [ ] وصلت لـ`Forms/Search` · [ ] أعرف أني **لا أنشئ** `SearchResultsForm`
- [ ] أعرف `ISearchService` و`ISearchRepository` · [ ] Branch `feature/home-search`

## 👩‍💻 الطالبة 4 — Library Management

| الملف | المسار | الحالة | كيف؟ | الغرض | النتيجة المتوقعة |
|---|---|---|---|---|---|
| `CollectionsForm` | `WinForms/Forms/Library/` | 🆕 | Add → Form | CRUD المجموعات | حذف المجموعة لا يحذف الصور |
| `FavoritesForm` | `WinForms/Forms/Library/` | 🆕 | Add → Form | عرض المفضلة | مبني على `IsFavorite` |
| `StatisticsForm` | `WinForms/Forms/Library/` | 🆕 | Add → Form | أرقام حقيقية | بدون أرقام ثابتة |
| `CollectionRepository.cs` | `DataAccess/Repositories/` | 🆕 | Add → Class، `: ICollectionRepository` | SQL المجموعات | 8 دوال في الواجهة |
| `StatisticsRepository.cs` | `DataAccess/Repositories/` | 🆕 | Add → Class، `: IStatisticsRepository` | إحصائيات | `GetStatisticsAsync` |
| `TagRepository.cs` | `DataAccess/Repositories/` | 🆕 | Add → Class، `: ITagRepository` | الوسوم وربطها بالصور (**الطالبة 1 تعتمد عليه**) | إضافة/إزالة/حذف وسم |
| `ICollectionRepository` · `IStatisticsRepository` · `ITagRepository` · `Collection` · `Tag` · `LibraryStatisticsDto` | `Core/` | ✅ 👁️ | — | تنفّذينها | — |
| `IScreenshotRepository.SetFavoriteAsync` | `Core/Interfaces/` | ✅ 👁️ | — | تغيير المفضلة | **لا تنفيذ ثانٍ** |

**قبل ما تبدئين:**
- [ ] Rebuild ناجح · [ ] وصلت لـ`Forms/Library` · [ ] أعرف أني **لا أنشئ جدول Favorites**
- [ ] أعرف أن حذف المجموعة **لا** يحذف الصور · [ ] Branch `feature/library-management`

---

# 🎨 رابعًا: دليل الفورمات الـ12 (الشكل + الوظيفة)

## 🖼️ ما الذي أكدته من Figma؟

اللقطات المرفقة **12 شاشة**، لكنها **ليست مطابقة 1:1** مع الفورمات الـ12:

| شاشة Figma | الفورم المقابلة |
|---|---|
| Home | `HomeForm` |
| Smart Search + **Search Results** | `SmartSearchForm` (دمجنا الاثنتين) |
| Image Preview | `ImagePreviewForm` |
| Screenshot Details · OCR Reader · AI Description | الفورمات الثلاثة للطالبة 1 |
| Screenshot Sources · Processing Status | فورمات الطالبة 2 |
| Collections · Favorites · Statistics | فورمات الطالبة 4 |
| (الـSidebar الظاهر في كل الشاشات) | `MainForm` |

**ما يتكرر في كل الشاشات (مؤكد):** شريط جانبي يسار فيه الشعار `RecallFrame / Smart Screenshot Search`، ثم: Home · Search · AI Tools · Collections · Favorites (شارة العدد) · Statistics، وفي الأسفل Settings و"Local library" مع شريط تقدم وعدد الصور. خلفية بيضاء، بطاقات بحدود خفيفة وزوايا مدوّرة، أزرار أساسية **زرقاء**، العنوان كبير غامق وتحته وصف رمادي، والشارة تلوّن الحالة (أصفر Pending · أخضر Completed · أحمر Failed).

> ⚠️ **تنبيهات مهمة:**
> - الأرقام في Figma (248، 8، 98%، 1.2 GB…) **أمثلة تصميمية**؛ لا تُكتب ثابتة في الكود.
> - شريط "Created with Figma Make" جزء من موقع المعاينة وليس من التصميم.
> - في WinForms نقرّب الشكل، ولا نضمن مطابقة البكسل أو التأثيرات المتقدمة.
> - ✅ = مؤكد من Figma · ➕ = اقتراح منا.

---

## 1) `MainForm` — الطالبة 2 ✏️

**A. وش هي؟** الإطار الأم للتطبيق (MDI) اللي تنفتح داخله باقي الشاشات.

**B. الشكل:** `MenuStrip` أعلى (File · Navigate · Window · Help) + Sidebar يسار بأزرار التنقل + منطقة MDI للصفحات + نافذة Settings صغيرة. **موجود فعلًا بتنفيذ أولي** — تكمّلين ولا تعيدين البناء.

**C. Figma:** ✅ الـSidebar (الشعار، 6 بنود، Settings، Local library). ➕ شريط التخزين أسفل Sidebar: لو ما نحسب الحجم، يظهر عدد الصور فقط من SQL.

**D. السلوك:** كل زر ينادي `INavigationService`؛ نفس الصفحة لا تنفتح مرتين؛ إغلاق صفحة فيها تعديل غير محفوظ يسأل أولًا؛ البند المختار في Sidebar يتبع الصفحة النشطة.

**E. مثال:** المستخدمة تضغط Collections ← تنفتح `CollectionsForm` داخل MDI ← تضغط ثانية ← تُفعَّل نفس الصفحة.

**F. الملفات:** `MainForm.*` · `MdiNavigationService.cs` · `Program.cs` (بالتنسيق).

**G. Done:**
- [ ] يفتح وMDI حقيقي (`IsMdiContainer = true`) · [ ] MenuStrip يشتغل
- [ ] كل `OpenXxx` يفتح الفورم الحقيقية (لا `TemporaryNavigationForm` للـ12)
- [ ] لا نسخ مكررة · [ ] تغيير حجم النافذة لا يكسر التخطيط · [ ] Build بدون أخطاء

## 2) `ScreenshotSourcesForm` — الطالبة 2 🆕

**A.** تحديد مجلد الصور المراقب وتشغيل المراقبة والفحص.

**B. الشكل:** رسالة معلومات علوية + مربع "Monitored folder" فيه مسار القراءة فقط وزر `Browse...` + خياران (Automatic sync · Include subfolders) + بطاقة "Scan this folder" وزر `Scan now` + سطر الصيغ المدعومة وآخر فحص.
عناصر WinForms: `TextBox (ReadOnly)`, `Button`, `CheckBox ×2`, `Label`, `FolderBrowserDialog`.

**C. Figma:** ✅ كل ما سبق. ➕ مفاتيح التبديل (Toggle) في Figma → نستخدم `CheckBox` عادي. ⚠️ Figma يعرض BMP؛ **الأجندة تقول png/jpg/jpeg** → قرار مفتوح (القسم 5.3). ➕ زر رجوع (←) غير ضروري داخل MDI.

**D. السلوك:** Browse ← يتحقق أن المجلد موجود ويمكن الوصول إليه ← يحفظ عبر `ISourceRepository.SaveAsync`. Automatic sync يشغّل/يوقف المراقبة. Scan now يفحص الصور الموجودة **بدون تكرار**. عند فتح الفورم: تُقرأ إعدادات `GetCurrentAsync`.

**E. مثال:** تختار `C:\Users\Maya\Pictures\Screenshots` ← يظهر المسار ← تضيف صورة جديدة ← تنشأ مهمة معالجة.

**F.** `ScreenshotSourcesForm` · `FolderMonitorService` · `SourceRepository`.

**G. Done:**
- [ ] يفتح ويقرأ المصدر المحفوظ · [ ] Validation للمجلد · [ ] Scan now لا يكرر
- [ ] الإعدادات تبقى بعد إعادة التشغيل · [ ] لا تجميد أثناء الفحص · [ ] Build ناجح

## 3) `ProcessingStatusForm` — الطالبة 2 🆕

**A.** عرض مهام OCR وحالاتها وإعادة المحاولة.

**B. الشكل:** 3 بطاقات عدّادات (Pending · Completed · Failed) + `DataGridView` (الصورة · الحالة · الوقت · زر Open/Retry) + زر Refresh + ملاحظة أن المعالجة تعمل أثناء فتح التطبيق.

**C. Figma:** ✅ كل ما سبق، والصف الفاشل يعرض رسالة خطأ قصيرة مثل "Could not read image text". ➕ لوّني الحالة بخلفية خفيفة.

**D. السلوك:** Refresh يعيد تحميل الجدول؛ Retry على Failed ينادي `IProcessingQueueService.RetryAsync(jobId)` **ولا ينشئ مهمة ثانية**؛ Open يفتح `OpenScreenshotDetails(id)`.

**E.** صورة فشل OCR ← تظهر Failed ← Retry ← ترجع Pending ثم Completed.

**F.** `ProcessingStatusForm` · `ProcessingJobRepository` · `ProcessingQueueService`.

**G. Done:**
- [ ] الأرقام من SQL · [ ] Retry يشتغل بدون تكرار · [ ] Open يفتح الصورة الصحيحة
- [ ] لا يتجمد · [ ] Build ناجح

> ⚠️ لعرض كل المهام تحتاجين دالة `GetRecentAsync` في `IProcessingJobRepository` (غير موجودة) → القسم 5.3.

## 4) `ScreenshotDetailsForm` — الطالبة 1 🆕

**A.** تفاصيل صورة واحدة مع تعديل العنوان والوسوم.

**B. الشكل:** صورة كبيرة يسار + بطاقة يمين: Title (قابل للتعديل) · Tags (شرائح × وزر Add tag) · Captured · Dimensions · File size · Location · OCR status + زرّان: `Open OCR text` و`AI description` + زر Favorite أعلى.
عناصر: `PictureBox`, `TextBox`, `FlowLayoutPanel` للوسوم, `Label`s, `Button`s.

**C. Figma:** ✅ كل ما سبق. ➕ زر "Save" صريح (Figma يعتمد قلم التعديل)، وزر حذف السجل من قائمة `...` — **حذف السجل فقط وليس ملف الصورة**.

**D. السلوك:** تفتح بـ`screenshotId` ← `GetByIdAsync` ← إن الملف مفقود تظهر رسالة لطيفة ولا تنهار. حفظ العنوان `UpdateTitleAsync` (يرفض الفارغ). Add tag ← `InsertAsync` ثم `AddToScreenshotAsync` (بدون وسم فارغ أو مكرر). Favorite ← `SetFavoriteAsync`. الأزرار تفتح `OpenOcrReader` و`OpenAiDescription`.

**E.** تفتحين "Project planning board" ← تغيّرين العنوان وتضيفين وسم `planning` ← حفظ ← يظهر في البحث.

**F.** `ScreenshotDetailsForm` · `ScreenshotRepository` · `ITagRepository` (تنفيذ الطالبة 4).

**G. Done:**
- [ ] تفتح بالـID الصحيح · [ ] تعالج ملفًا مفقودًا · [ ] Validation للعنوان والوسوم
- [ ] التعديل يظهر في الشاشات الأخرى وبعد إعادة التشغيل · [ ] صورة كبيرة بلا قفل ملف (`Dispose`) · [ ] Build ناجح

## 5) `OcrReaderForm` — الطالبة 1 🆕

**A.** عرض نص OCR وتصحيحه وحفظه.

**B. الشكل:** `SplitContainer`: يسار الصورة مع اسم الملف، يمين `RichTextBox` قابل للتعديل + عدّاد الأحرف + زر `Save text` + شارة الثقة (Confidence) + ملاحظة "OCR runs locally".

**C. Figma:** ✅ كل ما سبق. ⚠️ نص المثال في Figma يظهر فيه `\n` حرفيًا؛ هذا خطأ في العينة، لا تنسخيه. ➕ قائمة لغة OCR (Auto / English / Arabic / Arabic+English) لأن `IOcrService` يستقبل `OcrLanguage`؛ وزر "Re-run OCR" اختياري.

**D. السلوك:** يعرض `OcrText`. إن كان `null` يقول "لم تُعالَج بعد"؛ إن كان `""` يقول "لا يوجد نص في الصورة" (**ليس فشلًا**)؛ إن `Failed` يعرض الخطأ. Save ← `UpdateOcrTextAsync(id, text, Completed)`. عند الخروج بتعديل غير محفوظ: يسأل.

**E.** صورة فيها "Next meeting: Thursday 2:00 PM" ← تصحّحين كلمة خاطئة ← Save ← البحث بالكلمة الصحيحة يلقاها.

**F.** `OcrReaderForm` · `TesseractOcrService` · `ScreenshotRepository`.

**G. Done:**
- [ ] يعرض عربي وإنجليزي بشكل صحيح · [ ] النص الفارغ ≠ فشل · [ ] الحفظ يثبت بعد إعادة التشغيل
- [ ] لا يتجمد · [ ] Build ناجح

## 6) `AiDescriptionForm` — الطالبة 1 🆕

**A.** وصف نصي للصورة؛ **اليدوي أولًا**، وGemini اختياري ومؤجل.

**B. الشكل:** الصورة يسار + بطاقة يمين: `CheckBox` موافقة الإرسال + زر Generate + `TextBox` متعدد الأسطر للوصف + ملاحظة "You can also write this manually".

**C. Figma:** ✅ كل ما سبق. ➕ زر `Save description` (غير ظاهر في Figma لكنه لازم). **نسخة التسليم:** إن ما نفّذنا Gemini، يُخفى أو يُعطَّل Generate مع عبارة "غير مفعّل في هذه النسخة".

**D. السلوك:** الحفظ ← `UpdateAiDescriptionAsync`. Generate (إن فُعّل) **مقفل** حتى يُحدَّد CheckBox، **ولا يرسل الصورة إلا بعد موافقة صريحة على هذه الصورة**؛ فشل الاتصال **لا يمسح** الوصف الموجود.

**E.** تكتبين "مكتب خشبي عليه لابتوب وكوب قهوة" ← Save ← تبحثين بكلمة "قهوة" بنطاق Description ← تظهر الصورة.

**F.** `AiDescriptionForm` · `ScreenshotRepository` (· `GeminiDescriptionService` مؤجل).

**G. Done:**
- [ ] الوصف اليدوي يحفظ ويُسترجع · [ ] لا إرسال خارجي بلا موافقة (أو الربط غير موجود) · [ ] لا مسح عند الفشل · [ ] Build ناجح

## 7) `HomeForm` — الطالبة 3 🆕

**A.** الصفحة الرئيسية: أحدث اللقطات مع بحث سريع.

**B. الشكل:** عنوان + وصف + أزرار `Sync now` و`Screenshot sources` + مربع بحث وزر Search + بطاقة حالة المكتبة (`View processing`) + عنوان "Recent screenshots" + شبكة بطاقات (مصغرة، عنوان، تاريخ).
عناصر: `TextBox`, `Button`, `Panel`, `FlowLayoutPanel` + `PictureBox` لكل بطاقة.

**C. Figma:** ✅ كل ما سبق، وتبديل Grid/List. ➕ نبدأ بـGrid فقط. ➕ اسم التطبيق المصدر (Microsoft Edge…) **غير موجود في قاعدتنا** → لا نعرضه.

**D. السلوك:** Search/Enter ← `OpenSearchResults(criteria)`. النقر على بطاقة ← `OpenImagePreview(id)`. `View processing` ← `OpenProcessingStatus()`. `Screenshot sources` ← `OpenScreenshotSources()`. `Sync now` ← انظري القسم 5.3 (يحتاج واجهة للمراقبة؛ بديل بسيط: يفتح Sources).

**E.** تُضاف صورة ← تظهر أول الشبكة ← تضغطين عليها ← تُفتح المعاينة.

**F.** `HomeForm` · `IScreenshotRepository.GetRecentAsync`.

**G. Done:**
- [ ] بيانات حقيقية من SQL · [ ] حالة فارغة ("لا توجد صور بعد") · [ ] ملف مفقود لا يكسر البطاقة
- [ ] الصور تُحمَّل بدون تجميد · [ ] Build ناجح

## 8) `SmartSearchForm` — الطالبة 3 🆕

**A.** بحث بالنص مع اختيار الحقول، **والنتائج تظهر داخل نفس الفورم**.

**B. الشكل:** مربع بحث + Search + قسم "Search in" (بطاقات/CheckBoxes: OCR text · AI descriptions · Tags) + **منطقة النتائج**: صف لكل نتيجة (مصغرة، شارة نوع التطابق، العنوان، مقتطف مع **تظليل** الكلمة، التاريخ) + رسالة "N matches for ...".
عناصر: `TextBox`, `CheckBox`es, `ListView`/`FlowLayoutPanel`, `RichTextBox` للتظليل.

**C. Figma:** ✅ شاشتان: Smart Search (الحقول والبحث الأخير) وSearch Results (الصفوف والشارات). ➕ Figma يعرض 3 حقول؛ عقدنا فيه 4 (`Title`) → نضيف CheckBox للعنوان. ❌ "Recent searches" و"Any date" و"Sorted by relevance": لا يوجد لها جدول/حقل في `SearchCriteria` → **P3 اختيارية**، لا ننشئ جداول لها.

**D. السلوك:** `SearchService` يتحقق: نص غير فارغ + حقل واحد على الأقل؛ كلمات متعددة = كل الكلمات مطلوبة (والعبارة الكاملة أعلى ترتيبًا). نتيجة فارغة ← رسالة واضحة. النقر على صف ← `OpenImagePreview`. `OpenSearchResults(criteria)` يملأ هذه الفورم بالـcriteria.

**E.** تكتبين "meeting" ← OCR text ← تظهر "Project planning board" مع تظليل الكلمة ← تضغطين ← المعاينة.

**F.** `SmartSearchForm` · `SearchService` · `SearchRepository`.

**G. Done:**
- [ ] يبحث في العنوان/OCR/الوسوم/الوصف · [ ] مقتطف وشارة مطابقة · [ ] حالة فارغة وValidation
- [ ] لا تجميد · [ ] `OpenSearchResults` بدون فورم رابع · [ ] SQL Parameters فقط · [ ] Build ناجح

## 9) `ImagePreviewForm` — الطالبة 3 🆕

**A.** عرض الصورة الأصلية بحجم مريح مع نص التطابق.

**B. الشكل:** منطقة صورة كبيرة (تكبير/تصغير بدون تشويه) + لوحة يمين "Matched text" (مقتطف مظلّل · Match 1 of N · Previous/Next) + زر `Open screenshot details` + زر Back to results + Add to favorites.

**C. Figma:** ✅ كل ما سبق. ➕ التكبير/التصغير (الأجندة تطلبه، غير ظاهر في Figma). ⚠️ لوحة Matched text تحتاج نص البحث، و`OpenImagePreview(int)` لا يحمله → القسم 5.3؛ **بدون ذلك تُعرض الصورة وزر التفاصيل فقط (MVP)**.

**D. السلوك:** `GetByIdAsync` ← ملف مفقود = رسالة لطيفة. Add to favorites ← `SetFavoriteAsync`. Open details ← `OpenScreenshotDetails(id)`. Back ← يعيد/يفعّل `SmartSearchForm`.

**E.** من النتائج تفتحين المعاينة ← تكبّرين ← تضغطين التفاصيل.

**F.** `ImagePreviewForm` · `IScreenshotRepository`.

**G. Done:**
- [ ] صورة صحيحة بنسبة صحيحة · [ ] تكبير/تصغير · [ ] ملف مفقود لا ينهار · [ ] `Dispose` للصورة (لا قفل ملف) · [ ] Build ناجح

## 10) `CollectionsForm` — الطالبة 4 🆕

**A.** إنشاء المجموعات وتنظيم الصور فيها.

**B. الشكل:** عنوان + زر `New collection` + بطاقات مجموعات (كولاج صور، الاسم، عدد الصور) + ملاحظة "Collections do not move your files".
عناصر: `FlowLayoutPanel` + بطاقات، `ContextMenuStrip` للتسمية/الحذف.

**C. Figma:** ✅ البطاقات والملاحظة وزر New collection وقائمة `...`. ➕ شاشة "محتوى المجموعة" وإضافة/إزالة صور **غير موجودة في Figma** → نقترح `SplitContainer`: المجموعات يسار وصورها يمين، مع زرّي Add/Remove.

**D. السلوك:** New ← اسم (غير فارغ ولا مكرر) ← `InsertAsync`. Rename ← `UpdateNameAsync`. Delete ← **تأكيد** ← `DeleteAsync` (يحذف العضويات فقط). Add/Remove ← `AddScreenshotAsync`/`RemoveScreenshotAsync` (لا تكرار في المجموعة نفسها، ويُشترط اختيار عنصر قبل الإزالة).

**E.** تنشئين "University" ← تضيفين صورتين ← تحذفين المجموعة ← الصورتان باقيتان في Home.

**F.** `CollectionsForm` · `CollectionRepository`.

**G. Done:**
- [ ] CRUD كامل · [ ] صورة في أكثر من مجموعة · [ ] حذف المجموعة لا يحذف الصور · [ ] Validation وتأكيد حذف
- [ ] تبقى بعد إعادة التشغيل · [ ] Build ناجح

## 11) `FavoritesForm` — الطالبة 4 🆕

**A.** عرض الصور اللي وضعتِ عليها نجمة.

**B. الشكل:** عنوان "N favorites · Most recently added first" + شبكة بطاقات بنجمة على كل واحدة + ترتيب Date added.

**C. Figma:** ✅ كل ما سبق. ➕ Grid فقط بالبداية.

**D. السلوك:** تحميل المفضلة من SQL. النقر على النجمة ← `SetFavoriteAsync(id, false)` ← تختفي البطاقة. النقر على البطاقة ← `OpenImagePreview(id)`.

**E.** تضيفين صورة للمفضلة من Details ← تظهر هنا ← تزيلينها ← تختفي.

**F.** `FavoritesForm` · `IScreenshotRepository`.

**G. Done:**
- [ ] يعرض `IsFavorite = 1` فقط · [ ] الإزالة تحدّث الواجهة والـSQL · [ ] حالة فارغة · [ ] شارة Sidebar تُحدَّث (إن نفّذناها) · [ ] Build ناجح

> ⚠️ لا توجد دالة "جلب المفضلة" في `IScreenshotRepository` → القسم 5.3.

## 12) `StatisticsForm` — الطالبة 4 🆕

**A.** ملخص حقيقي لمكتبة الصور.

**B. الشكل:** 4 بطاقات علوية (Total · Searchable with OCR · Favorites · Collections) + بطاقتان: Processing overview وStorage overview + ملاحظة "calculated locally".
عناصر: `Panel`/`TableLayoutPanel` و`Label`s.

**C. Figma:** ✅ كل ما سبق. ⚠️ **ما يغطيه `LibraryStatisticsDto` الحالي:** Total · Completed · Failed · Favorite · Collection. **غير مغطى:** Pending · With AI descriptions · grouped items · حجم الملفات/المتوسط/الأقدم/+this month. ❌ "Search index 32 MB" لا يخصنا → نحذفه.

**D. السلوك:** `GetStatisticsAsync` ← كل رقم من SQL. تُحدَّث عند فتح الشاشة (ويمكن عند تغيّر المكتبة).

**E.** تضيفين صورة وتفضّلينها ← تفتحين Statistics ← الأرقام تغيّرت فعلًا.

**F.** `StatisticsForm` · `StatisticsRepository` · `LibraryStatisticsDto`.

**G. Done:**
- [ ] لا أرقام ثابتة · [ ] تطابق بيانات SQL (تحققي بـSELECT يدوي) · [ ] قاعدة فارغة تعرض أصفارًا بلا خطأ · [ ] Build ناجح

---

# 🧱 خامسًا: حدود المسؤولية والعقود المشتركة

## 5.1 جدول الملكية

| | الطالبة 1 👑 | الطالبة 2 | الطالبة 3 | الطالبة 4 |
|---|---|---|---|---|
| **تملك** | محتوى الصورة + OCR + `ScreenshotRepository` | MainForm + المراقبة + الطابور | Home + البحث + المعاينة | المجموعات + المفضلة + الإحصائيات + `TagRepository` |
| **تنفّذ** | `IOcrService` `IScreenshotRepository` | `IProcessingQueueService` `ISourceRepository` `IProcessingJobRepository` | `ISearchService` `ISearchRepository` | `ICollectionRepository` `IStatisticsRepository` `ITagRepository` |
| **لا تعدّل بدون إذن** | `MainForm`، Search، Collections | Models/Interfaces/SQL، ملفات الباقيات | `MainForm`، الجداول، Core | OCR، Search، `MainForm`، SQL |
| **تعتمد عليها** | 2 و3 و4 (يستدعون `ScreenshotRepository`) | الجميع (التنقل والبيانات) | — | — |
| **تستخدم من غيرها** | `ISourceRepository` فقط عبر النظام | `IOcrService`، `IScreenshotRepository` | `IScreenshotRepository`، بيانات 1 و2 | `IScreenshotRepository.SetFavoriteAsync` |
| **تسلّم للليدر** | PR + صور اختبار + دليل OCR | PR + دليل اكتشاف وطابور | PR + لقطة بحث ناجح | PR + دليل CRUD وإحصائيات |

## 5.2 قواعد بدون تعقيد 😊

- 🔒 **Core وSQL مشتركة:** أي دالة جديدة؟ اكتبي الطلب للمالكة والليدر، وبعد الموافقة يضيفها شخص واحد.
- 👤 **ملف الطالبة هو ملفها:** لا تعدّلين ملف زميلة مباشرة؛ اطلبي منها.
- 🚫 **لا تكرار:** `ScreenshotRepository` واحد، OCR واحد، Queue واحد.
- 🔁 **التسلسل:** 2 تكتشف وتديـر الطابور ← 1 تقرأ النص ← 2 تحدّث الحالة ← 3 و4 تعرضان.

## 5.3 ⚠️ ملاحظات على العقود (تحتاج قرار الليدر قبل ما يبدأ الشغل)

فحصت الواجهات الحالية مع الشاشات، وهذه الفجوات الفعلية:

| # | الفجوة | من يحتاجها | الاقتراح |
|---|---|---|---|
| 1 | لا توجد دالة جلب المفضلة | الطالبة 4 (`FavoritesForm`) | `Task<IReadOnlyList<ScreenshotItem>> GetFavoritesAsync()` في `IScreenshotRepository` |
| 2 | لا توجد طريقة تتحقق من وجود صورة بمسارها | الطالبة 2 (منع التكرار) | `Task<ScreenshotItem?> GetByPathAsync(string filePath)`؛ ويحمينا أيضًا فهرس UNIQUE في SQL |
| 3 | لا توجد دالة تسرد المهام | الطالبة 2 (`ProcessingStatusForm`) | `GetRecentAsync(int count)` في `IProcessingJobRepository` |
| 4 | `Sync now` / `Scan now` / تشغيل المراقبة بلا واجهة في Core | الطالبتان 2 و3 | `IFolderMonitorService { Start(); Stop(); Task ScanNowAsync(); }`. **البديل الأبسط:** `Sync now` في Home يفتح Sources فقط |
| 5 | `OpenImagePreview(int)` لا يحمل نص البحث | الطالبة 3 (لوحة Matched text) | تحويلها إلى `OpenImagePreview(int id, string? highlightQuery = null)`. **البديل:** MVP بدون لوحة التظليل |
| 6 | `LibraryStatisticsDto` أقل من شاشة Statistics | الطالبة 4 | إضافة `PendingCount` و`WithAiDescriptionCount` (و`GroupedItemsCount` اختياري). الباقي P3 |
| 7 | كيف تصل Repositories للفورمات؟ (`MainForm` الآن ينشئ `MdiNavigationService(this)` بدون أي خدمة) | الجميع | كلاس صغير `AppServices` في WinForms ينشئه `Program.cs`، تستلمه `MainForm` ثم `MdiNavigationService` ويمرره للفورمات. الطالبة 2 تجهّزه **اليوم 1** |
| 8 | Figma يدعم BMP والأجندة لا | الطالبة 2 | القرار: البقاء على png/jpg/jpeg، وإضافة BMP سهلة إذا رغبتِ |
| 9 | Recent searches / Any date في Figma | الطالبة 3 | **P3**: لا جدول جديد؛ تُهمل أو تُخزَّن في الذاكرة فقط |

> 📝 كل تعديل يُسجَّل في `Docs/CONTRACTS.md` ثم يُنفَّذ في Core بشخص واحد.

---

# 🪜 سادسًا: خطوات التنفيذ للمبتدئات

## 6.1 الخطوات العامة (كل طالبة)

1. افتحي `RecallFrame.sln` في Visual Studio.
2. اسحبي آخر `main` وأنشئي Branch خاصًا بك.
3. شغّلي **Rebuild Solution** وتأكدي أنه ينجح قبل أي تعديل.
4. افتحي المشروع المناسب وابحثي عن مجلدك.
5. أنشئي الفورم (Add → Form) أو الكلاس (Add → Class).
6. صمّمي الفورم من Designer، وسمّي العناصر بأسماء واضحة: `txtTitle`, `btnSave`, `dgvJobs`.
7. اكتبي أحداث الأزرار (دبل كليك على الزر).
8. اكتبي الـService/Repository المسؤولة عنه.
9. اربطي الفورم بالمنطق عبر **Interface** وليس SQL.
10. جرّبي ببيانات اختبار.
11. تحققي من SQL بنفسك (SELECT في SSMS).
12. شغّلي Build.
13. Commit على Branch الخاص بك.
14. افتحي Pull Request وأرسلي للليدر لقطة Build ونتيجة تجربة.

## 6.2 أمثلة صغيرة

**أ) فورم تستلم ID وInterface (لا SQL داخلها):**

```csharp
public partial class ScreenshotDetailsForm : Form
{
    private readonly int _screenshotId;
    private readonly IScreenshotRepository _screenshots;

    public ScreenshotDetailsForm(int screenshotId, IScreenshotRepository screenshots)
    {
        InitializeComponent();
        _screenshotId = screenshotId;
        _screenshots = screenshots;
    }

    private async void ScreenshotDetailsForm_Load(object? sender, EventArgs e)
    {
        try
        {
            var item = await _screenshots.GetByIdAsync(_screenshotId);
            if (item is null) { MessageBox.Show("Screenshot not found."); Close(); return; }
            txtTitle.Text = item.Title;
            if (File.Exists(item.FilePath)) pictureBox.ImageLocation = item.FilePath;
        }
        catch (Exception ex) { MessageBox.Show($"Unable to load: {ex.Message}"); }
    }
}
```

**ب) Repository يستعمل Parameters (يمنع SQL Injection):**

```csharp
public async Task UpdateTitleAsync(int screenshotId, string title)
{
    using var conn = SqlConnectionFactory.CreateConnection();
    await conn.OpenAsync();
    using var cmd = new SqlCommand(
        "UPDATE Screenshots SET Title = @title WHERE ScreenshotId = @id", conn);
    cmd.Parameters.AddWithValue("@title", title);
    cmd.Parameters.AddWithValue("@id", screenshotId);
    await cmd.ExecuteNonQueryAsync();
}
```

**ج) الطالبة 1 — فكرة Tesseract (OCR):**

```csharp
// tessdataPath = مجلد tessdata بجانب الـexe
using var engine = new TesseractEngine(tessdataPath, "ara+eng", EngineMode.Default);
using var img = Pix.LoadFromFile(imagePath);
using var page = engine.Process(img);
var text = page.GetText();
var confidence = page.GetMeanConfidence(); // 0..1
```
> ⚠️ جرّبي العربية مبكرًا (اليوم 1): دقتها أقل من الإنجليزية خصوصًا مع الخطوط الصغيرة. لهذا نعطي المستخدمة **تصحيح النص يدويًا** في `OcrReaderForm`. ولا تشغّلينه داخل زر على UI Thread؛ استخدمي `Task.Run`.

**د) الطالبة 2 — المراقبة:** `FileSystemWatcher` قد يطلق **عدة أحداث** للصورة الواحدة والملف قد يكون **ما اكتمل حفظه**؛ انتظري حتى يُفتح الملف للقراءة بنجاح قبل التسجيل، والفهرس UNIQUE على `FilePath` هو خط الدفاع الأخير.

> ❌ تجنّبي: تغييرات معمارية، إعادة بناء `MainForm`، أو SQL داخل الأحداث.

---

# 📅 سابعًا: خطة 5 أيام (MVP أولًا)

> الخطة **مقترحة**. Gemini والتأثيرات البصرية **خارج المسار الحرج**. عدّلي الأيام حسب موعد التسليم.

### اليوم 1 — توحيد البيئة والعقود
| الطالبة | المهام |
|---|---|
| الليدر | اعتماد التقسيم وقرارات 5.3، تثبيت `main`، **ابدئي بـ`ScreenshotRepository` (Insert/GetById/GetRecent) أولًا لأن 2 و3 و4 تعتمد عليه**، تجربة OCR عربي/إنجليزي |
| 2 | `AppServices`، `ScreenshotSourcesForm` + `SourceRepository` |
| 3 | `HomeForm` و`SmartSearchForm` بتصميم أولي |
| 4 | `CollectionsForm` و`CollectionRepository` |
| **الجميع** | Clone ← Restore ← **Rebuild ناجح** ← LocalDB + سكربتات 001→004 |

**مخرجات اليوم:** الكل يبني ويشغّل نفس النسخة، وكل قاعدة محلية مطابقة. **مراجعة الليدر:** قرارات العقود، Build على جهازين على الأقل.

### اليوم 2 — الخدمات والواجهات
| الطالبة | المهام | تعتمد على |
|---|---|---|
| 1 | `TesseractOcrService`، إكمال `ScreenshotRepository` | — |
| 2 | `FolderMonitorService`، `ProcessingJobRepository`، `ProcessingStatusForm` | `ScreenshotRepository.InsertAsync` (1) |
| 3 | `SearchRepository`/`SearchService`، `ImagePreviewForm` | بيانات في SQL |
| 4 | CRUD المجموعات + `TagRepository` (الليدر تحتاجه للتفاصيل) + `StatisticsRepository` | `GetRecentAsync` (1) للعرض |

**مخرجات:** إدخال صورة وقراءتها من SQL. **مراجعة:** PRs الأولى.

### اليوم 3 — ربط الشاشات (بوابة المسار)
- [ ] إزالة `TemporaryNavigationForm` تدريجيًا · [ ] 1 + 2 يربطان OCR بالطابور · [ ] 3 تعرض بيانات حقيقية · [ ] 4 تربط المجموعات والمفضلة
- **بوابة:** مسار **صورة ← OCR ← SQL ← Home ← Search** يعمل. إن فشل نهاية اليوم → **أوقفوا Gemini والتحسينات** وركّزوا على المسار.

### اليوم 4 — التكامل والأخطاء
- [ ] صورة حقيقية في مجلد مراقب بدون تكرار · [ ] OCR عربي وإنجليزي ومختلط · [ ] فشل OCR وRetry · [ ] البحث وفتح الصورة الصحيحة · [ ] المفضلة والمجموعات والإحصائيات · [ ] Validation واختبار `INSERT/SELECT/UPDATE/DELETE`
- **مراجعة الليدر:** Pull Requests، دمج، قائمة العيوب.

### اليوم 5 — تثبيت وعرض
- [ ] إغلاق العيوب الحرجة · [ ] تجربة العرض كاملة من جهاز الليدر · [ ] MDI وMenuStrip · [ ] صور اختبار مناسبة للعرض · [ ] تحديث README · [ ] Tag/Release للنسخة

---

# 🌿 ثامنًا: قواعد GitHub وSQL Server

## GitHub

```text
main
├── feature/ocr-content          (الطالبة 1)
├── feature/platform-monitoring  (الطالبة 2)
├── feature/home-search          (الطالبة 3)
└── feature/library-management   (الطالبة 4)
```

- كل واحدة تشتغل **في Branch خاصتها**، ولا Commit مباشر على `main`.
- Pull Request يراجعه الليدر وتدمجه بعد تشغيل Build.
- لا تعدّلين Interfaces أو سكربتات SQL بدون موافقة.
- أرفقي لقطة Build/تجربة في الـPR.

**أوامر أساسية:**
```text
git checkout main
git pull
git checkout -b feature/home-search      # مرة واحدة
git add .
git status --short                       # راجعي القائمة قبل الـCommit
git commit -m "Add HomeForm layout"
git push -u origin feature/home-search
```
(وإن فضّلتِ: نافذة Git Changes داخل Visual Studio.)

> ⚠️ **المشروع الآن داخل OneDrive\Desktop.** مزامنة OneDrive مع `.git` و`bin/obj` تسبب أقفال ملفات وتعارضات. الأفضل ينقل كل جهاز نسخة العمل إلى مسار مثل `C:\dev\RecallFrame`، ويكون GitHub هو المصدر المشترك.

## SQL Server

- كل واحدة تستعمل **LocalDB خاصتها** بنفس المخطط، وقاعدة باسم `RecallFrameDb` (أحرفها غير حساسة).
- شغّلي `Database/001 → 004` **بالترتيب** (آمنة للتكرار).
- **البيانات المحلية لا تنتقل** بين الأجهزة؛ GitHub يشارك الكود والسكربتات فقط.
- اسم LocalDB قد يختلف (`MSSQLLocalDB` أو `ProjectModels`): عدّلي `App.config` محليًا ولا ترفعيه (`git update-index --skip-worktree RecallFrame.WinForms/App.config`).
- لو أنشأتِ القاعدة من سكربت قديم: `DROP DATABASE RecallFrameDb` (بيانات اختبار) ثم شغّلي 001→004.
- ❌ لا ترفعين `.mdf` أو `.ldf` أو أسرار أو `.zip`.
- ✅ اختبري `INSERT/SELECT/UPDATE/DELETE` بنفسك.

## نظافة المشروع

لا تُرفع: `.vs/` · `bin/` · `obj/` · `*.user` · أسرار/API Keys · ملفات قاعدة محلية. ملف `.gitignore` يمنعها **لكن فقط لما ترفعين عبر Git**؛ رفع ZIP يدويًا يتجاوزه، فلا ترفعين ملفات مضغوطة.

---

# 🔄 تاسعًا: رحلة الصورة كاملة — من المسؤولة عن كل خطوة؟

| # | الخطوة | المسؤولة |
|---|---|---|
| 1 | المستخدمة تختار مجلدًا وتحفظه | 👩‍💻 2 |
| 2 | `FileSystemWatcher` يكتشف صورة جديدة (بعد اكتمال الملف) | 👩‍💻 2 |
| 3 | تسجيل الصورة مرة واحدة + إنشاء `ProcessingJob` | 👩‍💻 2 (يستدعي `ScreenshotRepository` للطالبة 1) |
| 4 | `IOcrService` يستخرج النص العربي/الإنجليزي ويرجّع `OcrResult` | 👑 1 |
| 5 | حفظ النص وتحديث حالة الصورة والمهمة | 👩‍💻 2 تنادي `UpdateOcrTextAsync` (1) و`ProcessingJobRepository` (2) |
| 6 | ظهور الصورة في Home | 👩‍💻 3 |
| 7 | البحث بكلمة من النص | 👩‍💻 3 |
| 8 | النتائج داخل `SmartSearchForm` | 👩‍💻 3 |
| 9 | فتح المعاينة | 👩‍💻 3 |
| 10 | إضافة لمفضلة أو مجموعة | 👩‍💻 4 (المفضلة عبر `SetFavoriteAsync` للطالبة 1) |
| 11 | الإحصائيات من SQL | 👩‍💻 4 |

**بدون تكرار:** الطابور عند 2 فقط، OCR عند 1 فقط، `ScreenshotRepository` عند 1 فقط.

---

# ✅ عاشرًا: قائمة القبول النهائية

**الفرق بين الحالات:**
- ✅ **مُنفَّذ ومُتحقَّق:** جرّبناه وله دليل (Build/لقطة/Commit).
- 🟡 **مُنفَّذ بدون اختبار:** الكود موجود ولم يثبت عمله.
- ⬜ **مخطط/غير مُنفَّذ.**

> لا نكتب ✅ بدون دليل. **هذه الحالة الأولية** (5 نوفمبر) بحسب فحص الملفات.

| الاختبار | الحالة | الدليل |
|---|---|---|
| Visual Studio Build ناجح (`0 failed`) على كل الأجهزة | ⬜ | لم يُثبَت بعد |
| MainForm وMDI حقيقي | 🟡 | `IsMdiContainer = true` في الكود، لم يُشغَّل في فحصنا |
| MenuStrip وظيفي | 🟡 | موجود في الكود، لم يُختبر |
| اختيار المجلد | ⬜ | — |
| اكتشاف `FileSystemWatcher` | ⬜ | — |
| طابور المعالجة وRetry | ⬜ | — |
| OCR عربي | ⬜ | — |
| OCR إنجليزي | ⬜ | — |
| عمليات SQL للصور | ⬜ | — |
| معرض Home | ⬜ | — |
| Smart Search | ⬜ | — |
| معاينة الصورة | ⬜ | — |
| CRUD المجموعات | ⬜ | — |
| المفضلة | ⬜ | — |
| إحصائيات من SQL | ⬜ | — |
| Validation المدخلات | ⬜ | — |
| تكامل عمل الطالبات الأربع | ⬜ | — |

**اختبار نهاية-إلى-نهاية (للعرض):** اختيار مجلد ← إضافة لقطة ← تُكتشف مرة واحدة ← OCR ← تصحيح نص وحفظ ← بحث بالنص المصحح ← معاينة وتفاصيل ← مفضلة ← مجموعة ← حذف المجموعة والصورة باقية ← إحصائيات ← إغلاق وإعادة تشغيل (تبقى البيانات والفحص يلقى صورًا فاتت).

---

# 📊 حادي عشر: متابعة التقدم

## جدول المهام

| الطالبة | المهمة | الأولوية | الحالة | الاعتماد | المخرج |
|---|---|---|---|---|---|
| 1 | اعتماد قرارات العقود (5.3) | P0 | To Do | — | `CONTRACTS.md` محدّث |
| 1 | `ScreenshotRepository` (Insert/GetById/GetRecent) | P0 | To Do | — | PR + اختبار SQL |
| 1 | تجهيز Tesseract + ملفات اللغة | P0 | To Do | — | OCR يعمل |
| 1 | اختبار عربي/إنجليزي/مختلط | P1 | To Do | Tesseract | صور اختبار ونتائج |
| 1 | بقية دوال `ScreenshotRepository` | P1 | To Do | — | PR |
| 1 | `ScreenshotDetailsForm` | P1 | To Do | Repos + `TagRepository` (4) | لقطة تشغيل |
| 1 | `OcrReaderForm` | P1 | To Do | OCR | لقطة + حفظ |
| 1 | `AiDescriptionForm` (يدوي) | P2 | To Do | Repo | حفظ الوصف |
| 2 | `AppServices` + ربط `MainForm`/Navigation | P0 | To Do | — | الفورمات تستلم Repos |
| 2 | `ScreenshotSourcesForm` + `SourceRepository` | P1 | To Do | `SqlConnectionFactory` | مجلد محفوظ |
| 2 | `FolderMonitorService` | P1 | To Do | `ScreenshotRepository` (1) | اكتشاف بدون تكرار |
| 2 | `ProcessingJobRepository` + `ProcessingQueueService` | P1 | To Do | OCR (1) | Job واحد لكل صورة |
| 2 | `ProcessingStatusForm` + Retry | P1 | To Do | Job repo | حالات صحيحة |
| 2 | استبدال `TemporaryNavigationForm` | P2 | To Do | الفورمات الجاهزة | تنقل حقيقي |
| 3 | `HomeForm` ببيانات حقيقية | P1 | To Do | `GetRecentAsync` | معرض |
| 3 | `SearchRepository` + `SearchService` | P1 | To Do | بيانات SQL | بحث صحيح |
| 3 | `SmartSearchForm` + النتائج | P1 | To Do | Search | مقتطف وتطابق |
| 3 | `ImagePreviewForm` | P2 | To Do | — | تكبير/تصغير |
| 4 | `CollectionRepository` | P1 | To Do | — | CRUD |
| 4 | `TagRepository` | P1 | To Do | — | PR (1 تحتاجه لشاشة التفاصيل) |
| 4 | `CollectionsForm` | P1 | To Do | Repo | لقطة |
| 4 | `FavoritesForm` | P2 | To Do | `GetFavoritesAsync` | المفضلة |
| 4 | `StatisticsRepository` + `StatisticsForm` | P2 | To Do | قرار DTO | أرقام حقيقية |
| الجميع | اختبار نهاية-إلى-نهاية | P0 | To Do | كل ما سبق | قائمة القبول |

## قالب التحديث اليومي (انسخيه كل يوم)

```markdown
### تحديث يوم __ — الطالبة __
- ✅ وش أنجزت اليوم؟
- 🧪 وش اختبرت؟ (وكيف؟)
- 📁 وش الملفات اللي عدّلتها؟
- 🔨 هل نجح Build؟ (نعم/لا + لقطة)
- ⚠️ وش المشكلة اللي تواجهني؟
- 🤝 وش أحتاجه من زميلة؟
- ➡️ وش خطوتي الجاية؟
- 🔗 رابط Commit / PR:
```

### بطاقة مهمة (لـGitHub أو Notion)

```markdown
- [ ] **المهمة:** ...
  - **المسؤولة:** الطالبة ...
  - **الملفات:** ...
  - **الاعتماد:** يحتاج ... من الطالبة ...
  - **معيار الإنجاز:** ...
  - **الدليل:** رابط PR / نتيجة Build / لقطة تشغيل
  - **الحالة:** To Do / In Progress / Review / Done
```

---

# 🚫 قائمة ما لا نفعله

- لا نزيد الفورمات عن **12**.
- لا نكرر `ScreenshotRepository` أو Queue أو OCR.
- لا نغيّر Interfaces أو أعمدة SQL من أنفسنا.
- لا SQL داخل الفورمات.
- لا نعرض أرقام Figma كأنها نتائج حقيقية.
- لا نعيد بناء `MainForm`.
- لا نرسل صور إلى Gemini بدون موافقة صريحة.
- لا نرفع `.vs` ولا `bin` ولا `obj` ولا `.mdf` ولا مفاتيح ولا ZIP.

---

**🎯 قرار العمل:** 4 طالبات × 3 فورمات = **12 فورم**. الليدر تنفّذ OCR & Image Content وتراجع الدمج. الهدف الأول: رحلة صورة كاملة تعمل من الاكتشاف إلى البحث والتنظيم — **ثم** نحسّن الشكل.

بالتوفيق 💙
