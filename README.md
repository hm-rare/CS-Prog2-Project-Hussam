# مشروع مقرر البرمجة 2 (Computer Programming 2 - C#.NET)
**رمز المقرر:** 803325-3 | **قسم الهندسة الكهربائية — جامعة الطائف**  
**أستاذ المقرر:** د. تامر أحمد فراج

---

## 1. بيانات المجموعة (Group Information)

| م | اسم الطالب الرباعي | الرقم الجامعي | الدور في المشروع |
| :---: | :--- | :---: | :--- |
| 1 | حسام إبراهيم السفياني | 44602991 | تصميم قاعدة البيانات + بناء كلاسات OOP + عمليات ADO.NET + الواجهة والإحصائيات |

---

## 2. فكرة النظام (System Overview)
* **اسم النظام:** نظام إدارة مخزون متجر (Store Inventory Management System)
* **وصف مختصر:** يواجه أصحاب المتاجر الصغيرة صعوبة في متابعة المنتجات والكميات المتوفرة وقيمة المخزون عند الاعتماد على الورق أو ملفات Excel متفرقة. يقدم هذا النظام تطبيق Windows Forms مرتبطًا بقاعدة بيانات SQL Server عبر ADO.NET، يمكّن المستخدم من:
  * إدارة **الفئات** (Categories) و**المنتجات** (Products) بالكامل: عرض، إضافة، تعديل، حذف.
  * **البحث** عن المنتجات بالاسم و/أو بالفئة.
  * تمييز المنتجات **منخفضة المخزون** (5 قطع أو أقل) والمنتجات **النافدة** بالألوان.
  * عرض **إحصائيات محسوبة برمجيًا داخل C#**: إجمالي قيمة المخزون، متوسط السعر، الانحراف المعياري للأسعار، أغلى وأرخص منتج، وتوزيع قيمة المخزون على الفئات بالنسبة المئوية.

---

## 3. تصميم قاعدة البيانات (Database Schema)
* **اسم قاعدة البيانات:** `ProjectDB`
* **ملف الإنشاء:** [`database/schema_and_data.sql`](database/schema_and_data.sql)، ويمكن تشغيله أكثر من مرة لأنه يحذف قاعدة البيانات القديمة أولًا.
* **الجداول والعلاقات:**
  1. الجدول الأول (`Categories`): المفتاح الأساسي `PK` هو `CategoryID`، وبقية الحقول `CategoryName` (UNIQUE) و `Description`.
  2. الجدول الثاني (`Products`): المفتاح الأساسي `PK` هو `ProductID`، والمفتاح الأجنبي `FK` هو `CategoryID` المرتبط بالجدول الأول.
* **نوع العلاقة:** واحد إلى متعدد (1 : N)، أي أن الفئة الواحدة تحتوي على عدة منتجات.

```mermaid
erDiagram
    Categories ||--o{ Products : "has"
    Categories {
        int CategoryID PK "IDENTITY(1,1)"
        nvarchar CategoryName "NOT NULL, UNIQUE"
        nvarchar Description "NULL"
    }
    Products {
        int ProductID PK "IDENTITY(1,1)"
        nvarchar ProductName "NOT NULL"
        decimal Price "CHECK >= 0"
        int Quantity "CHECK >= 0"
        int CategoryID FK "-> Categories"
        datetime CreatedAt "DEFAULT GETDATE()"
    }
```

| القيد (Constraint) | الجدول | الغرض |
| :--- | :--- | :--- |
| `PK_Categories` / `PK_Products` | كلاهما | مفتاح أساسي فريد لكل صف |
| `FK_Products_Categories` | Products | يمنع إضافة منتج لفئة غير موجودة، ويمنع حذف فئة بها منتجات |
| `UQ_Categories_Name` | Categories | يمنع تكرار اسم الفئة |
| `CK_Products_Price` / `CK_Products_Quantity` | Products | يمنع السعر والكمية السالبة |
| `DF_Products_CreatedAt` | Products | يسجل تاريخ الإضافة تلقائيًا |

---

## 4. هيكلة الكود (Code Structure)

```
src/
├── StoreInventorySystem.sln
└── StoreInventorySystem/
    ├── App.config                     ← Connection String
    ├── Program.cs                     ← نقطة البداية + معالجة الأخطاء العامة
    ├── Models/
    │   ├── Category.cs                ← كلاس الفئة (Encapsulation + Constructors)
    │   └── Product.cs                 ← كلاس المنتج (Encapsulation + Constructors + خصائص محسوبة)
    ├── Data/
    │   ├── DbHelper.cs                ← إنشاء SqlConnection واختبار الاتصال
    │   ├── CategoryRepository.cs      ← SELECT / INSERT / UPDATE / DELETE للفئات
    │   └── ProductRepository.cs       ← SELECT (JOIN) / SEARCH / INSERT / UPDATE / DELETE للمنتجات
    ├── Services/
    │   └── InventoryStatistics.cs     ← العمليات الحسابية والإحصائية داخل C#
    └── Forms/
        ├── MainForm.cs                ← منطق الواجهة والأحداث
        └── MainForm.Designer.cs       ← تصميم الواجهة
```

### 4.1 البرمجة الكائنية (OOP)
* **Encapsulation (التغليف):** جميع الحقول `private` (مثل `_price`) ولا يتم الوصول إليها إلا عبر `Properties` تتحقق من صحة القيمة. مثال: السعر والكمية لا يقبلان قيمًا سالبة، والاسم لا يقبل أن يكون فارغًا. القيمة الخاطئة ترمي `ArgumentException`.
* **Constructors (الكونستركتورز):** كل كلاس يحتوي على أكثر من كونستركتور (Constructor Overloading): كونستركتور افتراضي، وآخر لإنشاء سجل جديد بدون ID، وكونستركتور كامل لقراءة السجل من قاعدة البيانات، مع استخدام `: this(...)` لتجنب تكرار الكود.
* **Read-only Calculated Properties:** في كلاس `Product` الخاصية `TotalValue = Price × Quantity` والخاصية `IsLowStock`.
* **فصل المسؤوليات (Separation of Concerns):** الواجهة (Forms) لا تكتب SQL مباشرة، بل تستدعي كلاسات `Repository`، والإحصائيات في كلاس مستقل `InventoryStatistics`.

### 4.2 عمليات ADO.NET
| العملية | الكلاس / الدالة | الأداة المستخدمة |
| :--- | :--- | :--- |
| SELECT (عرض مع JOIN) | `ProductRepository.GetAll()` | `SqlDataReader` + `ExecuteReader()` |
| SELECT (بحث) | `ProductRepository.Search(keyword, categoryId)` | `LIKE` + `SqlParameter` |
| INSERT | `ProductRepository.Add()` / `CategoryRepository.Add()` | `ExecuteScalar()` + `SCOPE_IDENTITY()` |
| UPDATE | `ProductRepository.Update()` / `CategoryRepository.Update()` | `ExecuteNonQuery()` |
| DELETE | `ProductRepository.Delete()` / `CategoryRepository.Delete()` | `ExecuteNonQuery()` |
| COUNT | `CategoryRepository.GetProductCount()` | `ExecuteScalar()` |

* جميع الاستعلامات تستخدم **`SqlParameter`** لمنع هجمات **SQL Injection**.
* جميع الاتصالات داخل **`using`** لضمان إغلاق الاتصال تلقائيًا حتى عند حدوث خطأ.

### 4.3 العمليات الحسابية والإحصائية (داخل C#)
تتم في الكلاس `InventoryStatistics` بحلقات `foreach` على قائمة المنتجات:

| الإحصائية | المعادلة |
| :--- | :--- |
| إجمالي قيمة المخزون | Σ (Price × Quantity) |
| متوسط السعر | Σ Price ÷ n |
| الانحراف المعياري للأسعار | √( Σ (Price − Average)² ÷ n ) |
| أغلى / أرخص منتج | البحث عن Max / Min |
| المنتج الأعلى قيمة مخزون | Max (Price × Quantity) |
| منخفض المخزون / نافد | Quantity ≤ 5 / Quantity = 0 |
| نسبة كل فئة من القيمة الكلية | (قيمة الفئة ÷ القيمة الكلية) × 100 |

### 4.4 معالجة الأخطاء (try-catch)
| نوع الاستثناء | متى يحدث | طريقة المعالجة |
| :--- | :--- | :--- |
| `ArgumentException` | إدخال غير صحيح (اسم فارغ، سعر سالب، لم يتم اختيار فئة) | رسالة تحذير للمستخدم |
| `InvalidOperationException` | محاولة حذف فئة تحتوي على منتجات | رسالة توضح عدد المنتجات المرتبطة |
| `SqlException` (547) | مخالفة قيد FK أو CHECK | رسالة واضحة بدل رسالة SQL الأصلية |
| `SqlException` (2627 / 2601) | تكرار اسم فئة (UNIQUE) | "This name already exists" |
| `SqlException` (4060 / 18456 / 53 / -2) | قاعدة البيانات أو السيرفر غير متاح | إرشاد المستخدم لتشغيل ملف SQL أو تعديل App.config |
| `Exception` | أي خطأ غير متوقع | رسالة عامة + `Application.ThreadException` في `Program.cs` |

---

## 5. خطوات التشغيل (How to Run)
**المتطلبات:** Visual Studio 2019/2022 (Workload: .NET desktop development) + SQL Server (Express أو LocalDB) + SSMS.

1. افتح برنامج **SQL Server Management Studio (SSMS)** ونفّذ ملف `database/schema_and_data.sql` لإنشاء قاعدة البيانات والجداول والبيانات التجريبية.
2. افتح ملف الحل `src/StoreInventorySystem.sln` باستخدام **Visual Studio**.
3. عدّل اسم السيرفر في جملة الاتصال (`Connection String`) داخل ملف `App.config` ليطابق جهازك، مثل `.\SQLEXPRESS` أو `(localdb)\MSSQLLocalDB` أو `.`:
   ```xml
   <add name="ProjectDB"
        connectionString="Data Source=.\SQLEXPRESS;Initial Catalog=ProjectDB;Integrated Security=True" />
   ```
4. شغّل البرنامج (`F5`) وجرّب عمليات الإضافة والعرض والتعديل والحذف والبحث وتبويب الإحصائيات.

---

## 6. لقطات من تشغيل البرنامج (Screenshots)

![Main Screen](screenshots/main_screen.png)
