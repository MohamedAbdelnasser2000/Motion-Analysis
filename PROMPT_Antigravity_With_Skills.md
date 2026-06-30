
# 🎯 PROMPT: نظام تحليل الحركة الرياضية (Sport Motion Analysis System)

## 📋 نظرة عامة

أريد بناء نظام Sport Motion Analysis System — تطبيق Desktop على Windows Forms (.NET 8) لتحليل الحركة الرياضية 2D باستخدام الذكاء الاصطناعي. النظام مصمم لطلاب وأساتذة كليات التربية الرياضية.

## 🔧 استخدام Skills

أستخدم antigravity-awesome-skills الموجودة في:
`C:\Users\moham\.agents\skills`

استخدم هذه Skills في التنفيذ:
- **C# Skill**: لكتابة كود C# نظيف ومنظم
- **WinForms Skill**: لبناء واجهة المستخدم
- **Database Skill**: لإدارة SQLite + EF Core
- **API Skill**: لبناء Python FastAPI Server
- **Testing Skill**: لكتابة Unit Tests و Integration Tests
- **Documentation Skill**: لتوثيق الكود

## 🏗️ المعمارية التقنية

| المكون | التقنية | السبب |
|--------|---------|-------|
| **AI Engine** | Python FastAPI (localhost:5000) | MediaPipe Python رسمي ومستقر 100% على Windows |
| **الاتصال** | HTTP JSON | أسرع وأكثر موثوقية من IPC stdin/stdout |
| **UI** | Windows Forms .NET 8 | سرعة تطوير + أداء ممتاز |
| **معالجة الفيديو** | OpenCvSharp4 | أخف + أسرع |
| **قاعدة البيانات** | SQLite + EF Core 8 | لا يحتاج خادم + ملف واحد |
| **الرسوم البيانية** | ScottPlot.WinForms | Native GDI+ + أخف |
| **تقارير PDF** | QuestPDF | مجاني + Fluent API + دعم العربية |
| **الرسوميات** | SkiaSharp | أداء أفضل + Animation |
| **الحسابات** | System.Numerics + Math.NET | موثوقية + تصفية |
| **Logging** | Serilog + Seq | Structured Logging |
| **Validation** | FluentValidation | Validation للمدخلات |
| **Export** | ClosedXML | Excel Export |

## 📦 حزم NuGet المطلوبة

```
OpenCvSharp4.Windows (4.9.x)
System.Net.Http.Json (8.x)
ScottPlot.WinForms (5.x)
QuestPDF (2024.x)
Microsoft.EntityFrameworkCore.Sqlite (8.x)
Microsoft.EntityFrameworkCore.Tools (8.x)
SkiaSharp.Views.WindowsForms (2.88.x)
Math.NET Numerics (5.x)
Serilog (3.x)
Serilog.Sinks.Seq (6.x)
FluentValidation (11.x)
ClosedXML (0.102.x)
System.Text.Json (8.x)
```

## 🐍 حزم Python المطلوبة

```
fastapi (0.110.x)
uvicorn (0.29.x)
mediapipe (0.10.x)
opencv-python (4.9.x)
numpy (1.26.x)
pydantic (2.6.x)
python-multipart (0.0.9)
```

## 🗄️ قاعدة البيانات (SQLite)

### الجداول:

```sql
Users (Id, Username, PasswordHash, Role, FullName, Email, IsActive, CreatedAt)
Athletes (Id, UserId, Name, Age, Gender, Weight, Height, Sport, PhotoPath, CreatedAt)
Sessions (Id, AthleteId, MovementType, RecordedAt, VideoPath, Notes, CalibrationId, Score, CreatedBy)
PoseFrames (Id, SessionId, FrameNumber, Timestamp, LandmarksJson)
JointAngles (Id, SessionId, FrameNumber, JointName, Angle, Deviation, Velocity, Acceleration, Timestamp)
Calibrations (Id, Name, PixelsPerCm, ReferenceObjectCm, CameraIndex, LensDistortionCoeffs, IsPerspective, CreatedAt)
ReferenceMovements (Id, MovementName, SportType, Description, AnglesJson, IsCustom, CreatedBy)
AppSettings (Key PK, Value, UpdatedAt)
ActivityLog (Id, UserId, Action, Details, Timestamp)
```

### النماذج المرجعية الافتراضية:

| المفصل | النطاق المثالي | الوزن |
|--------|---------------|-------|
| ركبة يسار | 130° — 160° | 15% |
| ركبة يمين | 130° — 160° | 15% |
| ورك يسار | 160° — 180° | 10% |
| ورك يمين | 160° — 180° | 10% |
| كتف يسار | 160° — 180° | 10% |
| كتف يمين | 160° — 180° | 10% |
| كوع يسار | 140° — 170° | 10% |
| كوع يمين | 140° — 170° | 10% |
| كاحل يسار | 85° — 100° | 5% |
| كاحل يمين | 85° — 100° | 5% |

## 📁 هيكل المشروع

```
SportMotionAnalysis.sln
│
├── src/
│   ├── SportMotionAnalysis/ (WinForms .NET 8)
│   │   ├── Core/
│   │   │   ├── Models/ (User, Athlete, Session, PoseFrame, JointAngle, Calibration, ReferenceMovement, PoseLandmark)
│   │   │   ├── Enums/ (JointName, MovementType, UserRole, AnalysisStatus)
│   │   │   ├── Services/ (PoseDetectorService, AngleCalculator, KinematicsCalculator, CalibrationService, PerspectiveCalibrationService, LensDistortionService, ComparisonService, SmoothingService, TrajectoryService, VideoService, ReportGenerator, ExportService, BackupService, AuthService)
│   │   │   ├── Interfaces/ (IPoseDetector, IAngleCalculator, ICalibrationService, IComparisonService, IReportGenerator, IExportService, IAuthService)
│   │   │   └── Validators/ (AthleteValidator, SessionValidator, UserValidator)
│   │   ├── Data/ (AppDbContext, Migrations, Repositories)
│   │   ├── Forms/ (LoginForm, MainForm, AnalysisForm, VideoAnalysisForm, CalibrationForm, PerspectiveCalibrationForm, LensDistortionForm, AthleteForm, ReportForm, DashboardForm, SettingsForm, SetupWizardForm, UserManagementForm, ExportForm)
│   │   ├── UI/Controls/ (VideoPlayerControl, SkeletonRendererControl, AngleGaugeControl, AnglePanelControl, TrajectoryOverlayControl, DualVideoControl, TimelineControl, ToastNotification)
│   │   ├── UI/Themes/ (AppTheme, ColorPalette, FontManager)
│   │   ├── Reports/Templates/ (SessionReportTemplate, ProgressReportTemplate, ComparisonReportTemplate)
│   │   ├── Localization/ (Resources.ar.resx, Resources.en.resx, LocalizationManager)
│   │   └── ReferenceData/ (ReferenceAngles.json)
│   │
│   ├── python_server/ (FastAPI + MediaPipe)
│   │   ├── main.py
│   │   ├── pose_detector.py
│   │   ├── angle_calculator.py
│   │   ├── config.py
│   │   └── requirements.txt
│   │
│   └── tests/ (Unit, Integration, UI)
│
├── database/ (sport_motion.db)
├── reports/ (PDF output)
├── docs/ (UserManual_AR.pdf, DeveloperGuide.md, Troubleshooting.md)
└── installer/ (setup.iss, build.bat)
```

## 📋 المراحل التنفيذية (40-55 يوم)

### المرحلة 1: الإعداد والبنية التحتية (3-4 أيام)
- [ ] إنشاء Solution WinForms .NET 8
- [ ] إنشاء هيكل المجلدات الكامل
- [ ] تثبيت جميع NuGet Packages
- [ ] إعداد Python venv + تثبيت packages
- [ ] إنشاء AppDbContext + 9 Models + Fluent API
- [ ] EF Core Migrations + Seed Data
- [ ] AppTheme (ألوان #1A4D8F + #C9A84C) + Localization (AR/EN)
- [ ] Git Repository + .gitignore
- [ ] اختبار DB Connection

### المرحلة 2: Python FastAPI Server (4-5 أيام)
- [ ] FastAPI Skeleton (main.py + routers + models)
- [ ] Pose Detector (MediaPipe Pose + 33 landmarks)
- [ ] Angle Calculator (10 زوايا رئيسية + NumPy)
- [ ] API Endpoints (/analyze POST image → JSON, /health GET)
- [ ] Error Handling + Logging
- [ ] Performance Test (هدف: 20+ FPS على CPU)
- [ ] Packaging (PyInstaller أو Embedded Python)

**⚠️ نقطة حرجة: Proof of Concept**
قبل متابعة أي شيء: اختبار Python Server على صورة + فيديو. إذا أقل من 15 FPS أو غير دقيق → توقف ومراجعه المعمارية.

### المرحلة 3: محرك C# + الاتصال (5-7 أيام)
- [ ] IPoseDetector Interface
- [ ] FastApiPoseDetector (HttpClient + JSON + Retry + Health Check)
- [ ] AngleCalculator (33 نقطة → 10 زوايا)
- [ ] KinematicsCalculator (Velocity + Acceleration Linear + Angular)
- [ ] SmoothingService (Moving Average Window=5 + Outlier Rejection)
- [ ] TrajectoryService (مسار النقطة عبر الزمن)
- [ ] CalibrationService (Linear + Perspective 4-point + Lens Distortion)
- [ ] ComparisonService (فعلي vs مرجعي + Score 0-100 + Deviation)
- [ ] Unit Tests (AngleCalc + Kinematics + Comparison)

### المرحلة 4: الواجهة الرسومية الكاملة (15-20 يوم)

#### 4.1 LoginForm + UserManagement (1.5 يوم)
- [ ] LoginForm (Username + Password + Role)
- [ ] UserManagementForm (CRUD Users + Roles: Admin/Student/Professor)
- [ ] AuthService (PasswordHash + Validation)

#### 4.2 MainForm + Navigation (2 يوم)
- [ ] SplitContainer Layout (يسار 200px Navigation + يمين Content)
- [ ] Navigation Panel (أيقونات + ألوان + Animation)
- [ ] StatusStrip (Camera + FPS + User + Time)
- [ ] Theme Application (AppTheme على كل Controls)

#### 4.3 VideoPlayerControl + SkeletonRenderer (4 يوم)
- [ ] VideoPlayerControl (PictureBox + DoubleBuffer + Mat→Bitmap)
- [ ] SkeletonRendererControl (SkiaSharp + 33 نقطة + خطوط)
- [ ] Color Coding (أزرق #1A4D8F / ذهبي #C9A84C / رمادي حسب visibility)
- [ ] FPS Counter Overlay
- [ ] TrajectoryOverlayControl (مسار النقطة عبر الزمن)

#### 4.4 AngleGaugeControl + AnglePanel (3.5 يوم)
- [ ] Gauge Shape (نصف دائرة 180° + Arc ملون)
- [ ] Color Zones (أخضر=مثالي / أصفر=تحذير ±15° / أحمر=خطأ ±30°+)
- [ ] Smooth Animation (TargetAngle + Timer ±2° per tick)
- [ ] AnglePanel (10 Gauges + Labels + Scroll)

#### 4.5 AnalysisForm — التحليل المباشر (5.5 يوم)
- [ ] Layout SplitContainer 70/30
- [ ] Camera Selection (ComboBox + Preview)
- [ ] Athlete + Movement Selection (ComboBox + إضافة طالب)
- [ ] BackgroundWorker Camera Loop (VideoCapture → HTTP → Analysis)
- [ ] UI Thread Safety (Control.Invoke على كل شيء)
- [ ] Start/Stop/Save (Session + DB + PDF)
- [ ] Live Comparison (Gauges تتغير لحظياً)
- [ ] Manual Tracking Mode (نقر على المفصل + تتبع)

#### 4.6 VideoAnalysisForm (4.25 يوم)
- [ ] File Picker (mp4, avi, mov, mkv)
- [ ] Video Controls (Play/Pause + Scrubbing TrackBar + Speed 0.25x-2x)
- [ ] Frame-by-Frame Navigation (← → + رقم الإطار)
- [ ] Batch Analysis (BackgroundWorker + ProgressBar)
- [ ] Export Video (VideoWriter + Skeleton Overlay)
- [ ] Dual Screen (فيديو فعلي + مرجعي Side-by-Side)

#### 4.7 CalibrationForms (3.5 يوم)
- [ ] CalibrationForm (Linear: نقطتين + بعد حقيقي)
- [ ] PerspectiveCalibrationForm (4 نقاط + تحويل المنظور)
- [ ] LensDistortionForm (Checkerboard + OpenCV calibrateCamera)
- [ ] Save/Load Calibrations (Repository + DataGridView)

#### 4.8 AthleteForm + Dashboard + ReportForm + Settings (5.5 يوم)
- [ ] AthleteForm (CRUD + Search + Photo + Sessions)
- [ ] DashboardForm (Cards + ScottPlot Charts + Filters)
- [ ] ReportForm (List + Preview + Export)
- [ ] SettingsForm (Camera + AI + Alerts + Language)

### المرحلة 5: التقارير والتصدير (5-7 أيام)
- [ ] SessionReportTemplate (QuestPDF: Header + Table + Charts + Footer)
- [ ] ProgressReportTemplate (مقارنة N جلسات + Line Chart)
- [ ] ComparisonReportTemplate (فعلي vs مرجعي + Radar Chart)
- [ ] Arabic RTL (Fonts: Cairo/Amiri + Direction + Text)
- [ ] CSV Export (JointAngles + PoseFrames)
- [ ] Excel Export (ClosedXML + Formatting)
- [ ] Video Export (Analyzed Video with Overlay)

### المرحلة 6: الاختبار والجودة (5-7 أيام)
- [ ] Unit Tests (Services + Validators + Models)
- [ ] Integration Tests (C# → Python → DB → PDF)
- [ ] Performance Tests (FPS + RAM + CPU + 30min Stability)
- [ ] UI Tests (Forms + Controls + Thread Safety)
- [ ] Camera Tests (Built-in + Logitech + DroidCam)
- [ ] PDF Tests (Arabic + Colors + Charts + Size)
- [ ] Clean Machine Test (VM بدون .NET/Python)
- [ ] Security Tests (Auth + SQL Injection + XSS)

### المرحلة 7: النشر والتوثيق (3-5 أيام)
- [ ] Self-Contained Publish (dotnet publish -r win-x64)
- [ ] Inno Setup Installer (.NET + Python + Shortcuts)
- [ ] First-Run Wizard (Camera + AI + Folder + Language)
- [ ] User Manual AR (PDF: خطوات + صور + FAQs)
- [ ] Developer Guide (Architecture + API + Extension)
- [ ] Troubleshooting Guide (مشاكل شائعة + حلول)
- [ ] GitHub Release v1.0.0 (Changelog + Screenshots)

## 🎯 المميزات الفريدة (Unique Selling Points)

1. **AI Auto-tracking مجاني**: MediaPipe مجاني — Simi يكلف €11,400+
2. **Arabic RTL كامل**: لا يوجد نظام عربي متكامل — Simi لا يدعم العربية
3. **Authentication**: Login + Roles (Admin/Student/Professor) — لا يوجد في Kinovea أو Simi
4. **توصيات ذكية بالعربية**: "ثني الركبة أكثر بـ 15°" — لا يوجد في أي نظام آخر
5. **سهولة "اضغط Start وشاهد"**: لا يوجد تدريب مطلوب — Kinovea يحتاج تدريب
6. **Backup/Restore تلقائي**: حماية البيانات — لا يوجد في Kinovea أو Simi
7. **مجاني تماماً**: لا يوجد تراخيص — مثالي للجامعات المحدودة الميزانية

## ⚠️ المخاطر والحلول

| الخطر | الاحتمالية | الحل |
|-------|-----------|------|
| Python Server يتعطل | متوسطة | Health Check كل 5 ثواني + Auto-restart |
| MediaPipe بطيء | متوسطة | model_complexity=0 + Frame Skip |
| CrossThread Exception | عالية | Control.Invoke على كل UI update |
| DB تكبر | متوسطة | Archiving بعد 30 يوم + حذف تلقائي |
| الكاميرا تنقطع | منخفضة | Auto-reconnect كل 3 ثواني |
| الكشف غير دقيق | عالية | Manual Mode + تنبيه الإضاءة |
| Memory Leak | منخفضة | Dispose() على كل Mat + Bitmap |
| Arabic PDF مشكلة | متوسطة | اختبار QuestPDF مع Cairo/Amiri |

## 📊 متطلبات النظام

| المكون | الحد الأدنى | الموصى به |
|--------|-------------|-----------|
| المعالج | Intel Core i5 جيل 8 | Intel Core i7 جيل 10+ |
| الذاكرة | 8 GB RAM | 16 GB RAM |
| التخزين | 5 GB | 20 GB+ |
| الكاميرا | 720p 30fps | 1080p 60fps |
| Windows | 10 (1903+) | 11 |
| الإضاءة | 300 lux | 500+ lux |

## 🚀 خطة البدء

1. **التحقق من Python**: تثبيت Python 3.11+ + FastAPI + MediaPipe + OpenCV
2. **PoC في 1-2 يوم**: كاميرا → Python Server → زاوية واحدة → 20+ FPS
3. **إذا نجح**: البدء بالمرحلة 1 (الإعداد)
4. **إذا فشل**: مراجعة المعمارية أو استبدال MediaPipe

## 📝 ملاحظات مهمة

- **الأولوية القصوى**: Arabic RTL في كل شيء (UI + PDF + Reports)
- **الأداء**: هدف 20+ FPS على CPU — إذا أقل، خفض model_complexity
- **الأمان**: PasswordHash (BCrypt) + SQL Parameterization + لا يوجد Plain Text
- **الصيانة**: Serilog Logging + Activity Log + Clean Architecture
- **التوسع**: هيكلية تدعم 3D (كاميرتين) مستقبلاً

## 🔧 تعليمات التنفيذ باستخدام Skills

1. **استخدم C# Skill** لكتابة Models و Services و Interfaces
2. **استخدم WinForms Skill** لبناء Forms و Controls
3. **استخدم Database Skill** لإعداد SQLite + EF Core + Migrations
4. **استخدم API Skill** لبناء Python FastAPI Server
5. **استخدم Testing Skill** لكتابة Tests لكل Service
6. **استخدم Documentation Skill** لتوثيق الكود

**ابدأ بتنفيذ المرحلة 1 فوراً. لا تتجاوز أي خطوة. اقرأ كل Task بدقة قبل التنفيذ.**
