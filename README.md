# Sport Motion Analysis System

[![Platform](https://img.shields.io/badge/Platform-Windows-blue)]()
[![.NET](https://img.shields.io/badge/.NET-9.0-purple)]()
[![Python](https://img.shields.io/badge/Python-3.11-yellow)]()
[![License](https://img.shields.io/badge/License-Academic-green)]()

نظام تحليل الحركة الرياضية ثنائي الأبعاد — Desktop Application لطلاب وأساتذة كليات التربية الرياضية.

## 🏗️ المعمارية

```
Windows Forms (.NET 9) ←→ HTTP JSON ←→ Python FastAPI (localhost:5000)
                                              ↓
                                         MediaPipe Pose
                                         (33 Landmarks)
```

## ⚡ البدء السريع

### المتطلبات
- Windows 10/11 (64-bit)
- Python 3.11.x
- .NET 9.0 Runtime

### إعداد Python Server
```batch
cd src\python_server
setup_env.bat
```

### تشغيل Python Server
```batch
cd src\python_server
.venv\Scripts\activate
python main.py
```

### تشغيل WinForms App
```batch
cd src\SportMotionAnalysis
dotnet run
```

## 📁 هيكل المشروع

```
SportMotionAnalysis/
├── src/
│   ├── python_server/          # FastAPI + MediaPipe AI Engine
│   │   ├── main.py
│   │   ├── pose_detector.py
│   │   ├── angle_calculator.py
│   │   ├── config.py
│   │   ├── requirements.txt
│   │   └── setup_env.bat
│   ├── SportMotionAnalysis/    # WinForms .NET 9
│   │   ├── Core/
│   │   │   ├── Models/
│   │   │   ├── Services/
│   │   │   ├── Interfaces/
│   │   │   └── Validators/
│   │   ├── Data/
│   │   ├── Forms/
│   │   └── UI/
│   └── tests/
├── database/
├── reports/
├── docs/
└── installer/
```

## 📊 الميزات الرئيسية

- 🤖 **AI Auto-tracking**: MediaPipe Pose (33 نقطة، 20+ FPS)
- 📐 **تحليل الزوايا**: 10 مفاصل رئيسية في الزمن الفعلي
- 📹 **تحليل الفيديو**: Live Camera + Video Files
- 📊 **تقارير PDF**: عربية RTL احترافية
- 🔐 **Authentication**: Admin/Student/Professor
- 🌐 **ثنائي اللغة**: العربية + الإنجليزية

## 👥 المستهدفون

طلاب وأساتذة كليات التربية الرياضية في الجامعات العربية.
