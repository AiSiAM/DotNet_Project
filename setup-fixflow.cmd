
@echo off
setlocal

echo ========================================
echo       FIXFLOW - INITIAL STRUCTURE
echo ========================================

REM Verify repository root
if not exist "FIXFLOW.slnx" (
    echo ERROR: Run this script from FIXFLOW root.
    exit /b 1
)

if not exist "src\FIXFLOW\FIXFLOW.csproj" (
    echo ERROR: Existing MVC project not found.
    exit /b 1
)

if exist "src\FIXFLOW.Web" (
    echo ERROR: FIXFLOW.Web already exists. Stopping.
    exit /b 1
)

REM Check required .NET 10 SDK
dotnet --list-sdks | findstr /b "10.0.403" >nul
if errorlevel 1 (
    echo ERROR: .NET SDK 10.0.403 not found.
    echo Check: dotnet --list-sdks
    exit /b 1
)

REM Pin solution to .NET 10 SDK
if not exist "global.json" (
    dotnet new globaljson --sdk-version 10.0.403 --roll-forward latestFeature
    if errorlevel 1 goto :failed
)

REM Rename existing MVC project
dotnet sln FIXFLOW.slnx remove src\FIXFLOW\FIXFLOW.csproj
if errorlevel 1 goto :failed

ren "src\FIXFLOW" "FIXFLOW.Web"
if errorlevel 1 goto :failed

ren "src\FIXFLOW.Web\FIXFLOW.csproj" "FIXFLOW.Web.csproj"
if errorlevel 1 goto :failed

REM Create API project (HTTPS enabled, Controller based)
dotnet new webapi -n FIXFLOW.Api -o src\FIXFLOW.Api --framework net10.0 --use-controllers
if errorlevel 1 goto :failed

REM Create Class Library projects
dotnet new classlib -n FIXFLOW.BLL -o src\FIXFLOW.BLL --framework net10.0
if errorlevel 1 goto :failed

dotnet new classlib -n FIXFLOW.DAL -o src\FIXFLOW.DAL --framework net10.0
if errorlevel 1 goto :failed

dotnet new classlib -n FIXFLOW.Common -o src\FIXFLOW.Common --framework net10.0
if errorlevel 1 goto :failed

REM Remove default placeholder classes
if exist "src\FIXFLOW.BLL\Class1.cs" del "src\FIXFLOW.BLL\Class1.cs"
if exist "src\FIXFLOW.DAL\Class1.cs" del "src\FIXFLOW.DAL\Class1.cs"
if exist "src\FIXFLOW.Common\Class1.cs" del "src\FIXFLOW.Common\Class1.cs"

REM Remove default API demo files
if exist "src\FIXFLOW.Api\WeatherForecast.cs" del "src\FIXFLOW.Api\WeatherForecast.cs"
if exist "src\FIXFLOW.Api\Controllers\WeatherForecastController.cs" del "src\FIXFLOW.Api\Controllers\WeatherForecastController.cs"

REM Create folder structure
mkdir src\FIXFLOW.BLL\Interfaces
mkdir src\FIXFLOW.BLL\Services
mkdir src\FIXFLOW.BLL\Validators

mkdir src\FIXFLOW.DAL\Entities
mkdir src\FIXFLOW.DAL\Data
mkdir src\FIXFLOW.DAL\Repositories
mkdir src\FIXFLOW.DAL\Configurations
mkdir src\FIXFLOW.DAL\Migrations

mkdir src\FIXFLOW.Common\DTOs
mkdir src\FIXFLOW.Common\Enums

mkdir src\FIXFLOW.Api\Middleware
mkdir src\FIXFLOW.Web\Services

REM Add all projects to solution
dotnet sln FIXFLOW.slnx add src\FIXFLOW.Web\FIXFLOW.Web.csproj src\FIXFLOW.Api\FIXFLOW.Api.csproj src\FIXFLOW.BLL\FIXFLOW.BLL.csproj src\FIXFLOW.DAL\FIXFLOW.DAL.csproj src\FIXFLOW.Common\FIXFLOW.Common.csproj
if errorlevel 1 goto :failed

REM Project References - .NET 10 CLI syntax
REM API -> BLL, DAL, Common
dotnet reference add src\FIXFLOW.BLL\FIXFLOW.BLL.csproj src\FIXFLOW.DAL\FIXFLOW.DAL.csproj src\FIXFLOW.Common\FIXFLOW.Common.csproj --project src\FIXFLOW.Api\FIXFLOW.Api.csproj
if errorlevel 1 goto :failed

REM BLL -> DAL, Common
dotnet reference add src\FIXFLOW.DAL\FIXFLOW.DAL.csproj src\FIXFLOW.Common\FIXFLOW.Common.csproj --project src\FIXFLOW.BLL\FIXFLOW.BLL.csproj
if errorlevel 1 goto :failed

REM DAL -> Common
dotnet reference add src\FIXFLOW.Common\FIXFLOW.Common.csproj --project src\FIXFLOW.DAL\FIXFLOW.DAL.csproj
if errorlevel 1 goto :failed

REM Web -> Common (shared DTOs)
dotnet reference add src\FIXFLOW.Common\FIXFLOW.Common.csproj --project src\FIXFLOW.Web\FIXFLOW.Web.csproj
if errorlevel 1 goto :failed

REM Verify build
echo.
echo ========================================
echo           BUILDING SOLUTION
echo ========================================

dotnet build
if errorlevel 1 goto :failed

echo.
dotnet sln FIXFLOW.slnx list

echo.
echo ========================================
echo     FIXFLOW STRUCTURE CREATED!
echo ========================================
exit /b 0

:failed
echo.
echo ERROR: Setup stopped. Check the error above.
exit /b 1
