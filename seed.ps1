<#
.SYNOPSIS
    Crea la base Regions y ejecuta los scripts 01_Schema, 02_StoredProcedures y 03_Seed.
.DESCRIPTION
    Requiere sqlcmd. Usa -f 65001 para leer el seed en UTF-8 (tildes/ñ).
.PARAMETER Server
    Instancia de SQL Server. Por defecto (localdb)\MSSQLLocalDB.
.PARAMETER Database
    Nombre de la base. Por defecto Regions.
.PARAMETER SqlCmdPath
    Ruta a sqlcmd.exe.
.EXAMPLE
    .\seed.ps1
.EXAMPLE
    .\seed.ps1 -Server "localhost" -Database "Regions"
#>
[CmdletBinding()]
param(
    [string]$Server = "(localdb)\MSSQLLocalDB",
    [string]$Database = "Regions",
    [string]$SqlCmdPath = "C:\Program Files\Microsoft SQL Server\Client SDK\ODBC\170\Tools\Binn\SQLCMD.EXE"
)

$ErrorActionPreference = "Stop"

if (-not (Test-Path -LiteralPath $SqlCmdPath)) {
    throw "sqlcmd no encontrado en '$SqlCmdPath'. Indica la ruta con -SqlCmdPath."
}

$base = [System.IO.Path]::GetFullPath((Join-Path $PSScriptRoot "Regions.Data\Sql"))

foreach ($file in @("01_Schema.sql", "02_StoredProcedures.sql", "03_Seed.sql")) {
    $path = Join-Path $base $file
    if (-not (Test-Path -LiteralPath $path)) {
        throw "No se encontro '$path'."
    }
}

Write-Host "Creando base '$Database' en '$Server'..." -ForegroundColor Cyan
& $SqlCmdPath -S $Server -b -Q "IF DB_ID(N'$Database') IS NULL CREATE DATABASE [$Database];"

foreach ($file in @("01_Schema.sql", "02_StoredProcedures.sql", "03_Seed.sql")) {
    Write-Host "Ejecutando $file..." -ForegroundColor Cyan
    & $SqlCmdPath -S $Server -d $Database -b -f 65001 -i (Join-Path $base $file)
}

Write-Host "Seed completado." -ForegroundColor Green