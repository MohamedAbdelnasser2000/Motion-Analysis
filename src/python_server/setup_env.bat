@echo off
chcp 65001 > nul
echo ==========================================
echo  Sport Motion Analysis - Environment Setup
echo ==========================================
echo.

REM --- Find Python 3.11 ---
set PY311=
for %%P in (
    "%LOCALAPPDATA%\Programs\Python\Python311\python.exe"
    "C:\Python311\python.exe"
    "C:\Program Files\Python311\python.exe"
) do (
    if exist %%P (
        set PY311=%%P
        goto :found_python
    )
)

REM Try py launcher
py -3.11 --version >nul 2>&1
if %errorlevel% == 0 (
    set PY311=py -3.11
    goto :found_python
)

echo [ERROR] Python 3.11 not found!
echo Please install Python 3.11 from: https://www.python.org/downloads/release/python-3119/
echo Or run: winget install Python.Python.3.11
pause
exit /b 1

:found_python
echo [OK] Found Python 3.11: %PY311%
%PY311% --version
echo.

REM --- Create venv ---
set VENV_DIR=%~dp0.venv
echo [INFO] Creating virtual environment at: %VENV_DIR%
if exist "%VENV_DIR%" (
    echo [INFO] venv already exists, skipping creation.
) else (
    %PY311% -m venv "%VENV_DIR%"
    if %errorlevel% neq 0 (
        echo [ERROR] Failed to create venv!
        pause
        exit /b 1
    )
    echo [OK] venv created successfully.
)
echo.

REM --- Activate and install packages ---
call "%VENV_DIR%\Scripts\activate.bat"
echo [INFO] venv activated: %VIRTUAL_ENV%
echo.

echo [INFO] Upgrading pip...
python -m pip install --upgrade pip --quiet
echo.

echo [INFO] Installing packages from requirements.txt...
pip install -r "%~dp0requirements.txt"
if %errorlevel% neq 0 (
    echo [ERROR] Package installation failed!
    pause
    exit /b 1
)
echo.
echo [OK] All packages installed successfully.
echo.

REM --- Test imports ---
echo [INFO] Testing imports...
python -c "
import mediapipe as mp
import cv2
import fastapi
import uvicorn
import numpy as np
print('[OK] mediapipe:', mp.__version__)
print('[OK] opencv:', cv2.__version__)
print('[OK] fastapi:', fastapi.__version__)
print('[OK] numpy:', np.__version__)
print()
print('[SUCCESS] All imports OK! Environment is ready.')
"
if %errorlevel% neq 0 (
    echo [ERROR] Import test failed!
    pause
    exit /b 1
)
echo.

REM --- Quick MediaPipe test ---
echo [INFO] Testing MediaPipe Pose model...
python -c "
import mediapipe as mp
import numpy as np
mp_pose = mp.solutions.pose
with mp_pose.Pose(static_image_mode=True, model_complexity=1) as pose:
    dummy = np.zeros((480, 640, 3), dtype='uint8')
    result = pose.process(dummy)
    print('[OK] MediaPipe Pose model loaded and tested successfully!')
    print('[INFO] model_complexity=1 works on this machine.')
"
if %errorlevel% neq 0 (
    echo [WARNING] MediaPipe Pose test failed. Try model_complexity=0
) else (
    echo [OK] MediaPipe Pose ready!
)
echo.

echo ==========================================
echo  Setup Complete! Environment is ready.
echo  To activate manually: 
echo  call src\python_server\.venv\Scripts\activate.bat
echo ==========================================
pause
