# العقود المشتركة

الكود الفعلي في `RecallFrame.Core` (Models / DTOs / Enums / Interfaces) هو المرجع؛ أي تعديل عليه يمر بمراجعة الأطراف المستهلكة.

## قرارات ثابتة
- المعرفات `int` في كل الطبقات (SQL: `INT IDENTITY`).
- `OcrStatus` يُخزَّن في SQL **نصًا** مع CHECK (Pending / Processing / Completed / Failed).
- الوصف (`AiDescription`) حقل واحد داخل `Screenshots`؛ لا جدول مستقل.
- `OcrText`: `NULL` = لم يُعالَج، `""` = معالَج بلا نص (ليس فشلًا).
- تحديثات جزئية فقط (`UpdateTitleAsync`, `UpdateOcrTextAsync`…) — لا `UpdateAsync` كامل.
- `Microsoft.Data.SqlClient` فقط، وParameterized Queries دائمًا.

## واجهات بلا توقيعات بعد (تُعتمد بمراجعة جماعية)
ISourceRepository, IProcessingJobRepository, ITagRepository, ICollectionRepository, ISearchRepository, IStatisticsRepository.
سجّلي التوقيعات المعتمدة هنا قبل كتابتها في Core.
