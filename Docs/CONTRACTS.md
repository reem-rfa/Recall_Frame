# العقود المشتركة

الكود الفعلي في `RecallFrame.Core` (Models / DTOs / Enums / Interfaces) هو المرجع؛ أي تعديل عليه يمر بمراجعة الأطراف المستهلكة.

## قرارات ثابتة
- المعرفات `int` في كل الطبقات (SQL: `INT IDENTITY`).
- `OcrStatus` يُخزَّن في SQL **نصًا** مع CHECK (Pending / Processing / Completed / Failed).
- الوصف (`AiDescription`) حقل واحد داخل `Screenshots`؛ لا جدول مستقل.
- `OcrText`: `NULL` = لم يُعالَج، `""` = معالَج بلا نص (ليس فشلًا).
- تحديثات جزئية فقط (`UpdateTitleAsync`, `UpdateOcrTextAsync`…) — لا `UpdateAsync` كامل.
- `Microsoft.Data.SqlClient` فقط، وParameterized Queries دائمًا.

## الحالة الحالية
كل الواجهات في `RecallFrame.Core/Interfaces` لها توقيعات الآن (الكود هو المرجع). فروقات عن الدليل الأصلي معتمدة:
- `IOcrService.ExtractTextAsync` يأخذ `OcrLanguage language = Auto` (enum جديد).
- `INavigationService` زاد `OpenScreenshotSources / OpenProcessingStatus / OpenSmartSearch`.
- `SearchResultDto` زاد `FilePath`؛ `ProcessingJob` زاد `StartedAt` و`AttemptCount` (موجودان في SQL 002).

## مصدر SQL الوحيد
`Database/001 → 004` فقط. أي تغيير في الأعمدة يُعدَّل هناك ويُراجَع مع Core.

## الاتصال
Connection String واحد في `RecallFrame.WinForms/App.config`، و`Program.cs` يمرره لـ`SqlConnectionFactory.Initialize(...)`.
