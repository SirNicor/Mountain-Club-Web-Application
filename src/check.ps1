#Requires -Version 5.1
Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

$script:Pass = 0; $script:Fail = 0
function Check {
    param([string]$name, [bool]$cond, [string]$detail = '')
    if ($cond) { $script:Pass++; Write-Host "  [PASS] $name" -ForegroundColor Green }
    else       { $script:Fail++; Write-Host "  [FAIL] $name $(if($detail){"- $detail"})" -ForegroundColor Red }
}
function Has    { param($p,$s) (Select-String -Path $p -Pattern $s -SimpleMatch -Quiet) }
function NotHas { param($p,$s) -not (Select-String -Path $p -Pattern $s -SimpleMatch -Quiet) }

if (-not (Test-Path 'MountainClub.slnx')) { throw 'Запусти из корня репозитория (нет MountainClub.slnx).' }

Write-Host "`n=== 1. Файловая структура ===" -ForegroundColor Cyan
Check 'Domain/Constants/RbacKeys.cs'        (Test-Path 'src/Domain/Constants/RbacKeys.cs')
Check 'Domain/Constants/BusinessRules.cs'   (Test-Path 'src/Domain/Constants/BusinessRules.cs')
Check 'Contracts/Events/EventDto.cs'        (Test-Path 'src/Application/Contracts/Events/EventDto.cs')
Check 'Contracts/Events/CreateEventRequest.cs' (Test-Path 'src/Application/Contracts/Events/CreateEventRequest.cs')
Check 'Contracts/Events/EventRegistrationDto.cs' (Test-Path 'src/Application/Contracts/Events/EventRegistrationDto.cs')
Check 'Contracts/Events/CreateRegistrationRequest.cs' (Test-Path 'src/Application/Contracts/Events/CreateRegistrationRequest.cs')
Check 'Contracts/Identity/UserDto.cs'       (Test-Path 'src/Application/Contracts/Identity/UserDto.cs')
Check 'Contracts/Identity/RegisterUserRequest.cs' (Test-Path 'src/Application/Contracts/Identity/RegisterUserRequest.cs')
Check 'Contracts/Content/ArticleDto.cs'     (Test-Path 'src/Application/Contracts/Content/ArticleDto.cs')
Check 'Contracts/Content/CreateArticleRequest.cs' (Test-Path 'src/Application/Contracts/Content/CreateArticleRequest.cs')
Check 'Contracts/Media/PhotoAlbumDto.cs'    (Test-Path 'src/Application/Contracts/Media/PhotoAlbumDto.cs')
Check 'Contracts/Audit/NotificationDto.cs'  (Test-Path 'src/Application/Contracts/Audit/NotificationDto.cs')
Check 'Services/IEventService.cs'           (Test-Path 'src/Application/Services/IEventService.cs')
Check 'Services/IEventRegistrationService.cs' (Test-Path 'src/Application/Services/IEventRegistrationService.cs')
Check 'Services/IArticleService.cs'         (Test-Path 'src/Application/Services/IArticleService.cs')
Check 'Services/IAuthenticationService.cs'  (Test-Path 'src/Application/Services/IAuthenticationService.cs')
Check 'Services/INotificationService.cs'    (Test-Path 'src/Application/Services/INotificationService.cs')

Write-Host "`n=== 2. Сигнатуры контрактов ===" -ForegroundColor Cyan
$ef  = 'src/Domain/Abstractions/Repositories/Events/EventFilter.cs'
$ier = 'src/Domain/Abstractions/Repositories/Events/IEventRegistrationRepository.cs'
$ieq = 'src/Domain/Abstractions/Repositories/Events/IEquipmentRepository.cs'
$iev = 'src/Domain/Abstractions/Repositories/Events/IEventRepository.cs'
$le  = 'src/Domain/Common/LookupEntity.cs'
$pr  = 'src/Domain/Common/PagedResult.cs'
$iap = 'src/Domain/Abstractions/Repositories/Lookups/IAccessPageRepository.cs'
$iaa = 'src/Domain/Abstractions/Repositories/Lookups/IAccessActivityRepository.cs'
$iet = 'src/Domain/Abstractions/Repositories/Lookups/IEventTypeRepository.cs'
$idl = 'src/Domain/Abstractions/Repositories/Lookups/IDifficultyLevelRepository.cs'

Check 'EventFilter: нет SportCategoryId'       (NotHas $ef 'SportCategoryId')
Check 'MarkAttendanceAsync: attendedAt'        (Has $ier 'DateTime attendedAt')
Check 'MarkAttendanceAsync: markedByUserId'    (Has $ier 'int markedByUserId')
Check 'IEquipmentRepository: ChangeAvailabilityAsync' (Has $ieq 'ChangeAvailabilityAsync')
Check 'IEquipmentRepository: нет UpdateAvailabilityAsync' (NotHas $ieq 'UpdateAvailabilityAsync')
Check 'IEventRepository: CancelAsync reason обязательный' (Has $iev 'CancelAsync(int eventId, string reason')
Check 'IEventRepository: нет reason = null'    (NotHas $iev 'reason = null')
Check 'LookupEntity: Description MaxLength(500)' (Has $le 'MaxLength(500)')
Check 'LookupEntity: нет MaxLength(255)'       (NotHas $le 'MaxLength(255)')
Check 'PagedResult: HasPrevious с TotalPages'  (Has $pr 'TotalPages > 0 && Page > 1')
Check 'IAccessPageRepository: GetByKeyAsync'   (Has $iap 'GetByKeyAsync')
Check 'IAccessPageRepository: нет GetByCodeAsync' (NotHas $iap 'GetByCodeAsync')
Check 'IAccessPageRepository: нет GetOrderedAsync' (NotHas $iap 'GetOrderedAsync')
Check 'IAccessActivityRepository: GetByKeyAsync' (Has $iaa 'GetByKeyAsync')
Check 'IAccessActivityRepository: нет GetByCodeAsync' (NotHas $iaa 'GetByCodeAsync')
Check 'IAccessActivityRepository: нет GetOrderedAsync' (NotHas $iaa 'GetOrderedAsync')
Check 'IEventTypeRepository: нет GetOrderedAsync' (NotHas $iet 'GetOrderedAsync')
Check 'IDifficultyLevelRepository: нет GetOrderedAsync' (NotHas $idl 'GetOrderedAsync')

Write-Host "`n=== 3. Запрещённые зависимости ===" -ForegroundColor Cyan
$domainForbidden = @(Get-ChildItem -Recurse -File -Filter *.cs -Path 'src/Domain' |
    Select-String -Pattern 'System\.Data|using Dapper|using Npgsql|Microsoft\.AspNetCore' -AllMatches)
Check 'Domain: нет System.Data / Dapper / Npgsql / AspNetCore' ($domainForbidden.Count -eq 0) "найдено $($domainForbidden.Count)"

$appForbidden = @(Get-ChildItem -Recurse -File -Filter *.cs -Path 'src/Application' |
    Select-String -Pattern 'System\.Data|using Dapper|using Npgsql|Microsoft\.AspNetCore' -AllMatches)
Check 'Application: нет System.Data / Dapper / Npgsql / AspNetCore' ($appForbidden.Count -eq 0) "найдено $($appForbidden.Count)"

Write-Host "`n=== 4. Сборка ===" -ForegroundColor Cyan
$buildLog = dotnet build MountainClub.slnx --nologo 2>&1 | Out-String
Check 'dotnet build exit 0' ($LASTEXITCODE -eq 0) "exit=$LASTEXITCODE"
Check 'нет CS ошибок' ((@($buildLog | Select-String -Pattern ': error CS' -SimpleMatch).Count) -eq 0)

if ($script:Fail -gt 0) {
    Write-Host "`n--- хвост build-лога ---" -ForegroundColor DarkGray
    $lines = @($buildLog -split "`r?`n" | Where-Object { $_.Trim() -ne '' })
    if ($lines.Count -gt 0) {
        $take = [Math]::Min(25, $lines.Count)
        ($lines[-$take..-1] -join "`n") | Write-Host
    } else {
        Write-Host 'build log empty'
    }
}

Write-Host "`n================ РЕЗЮМЕ ================" -ForegroundColor Cyan
Write-Host "PASS: $script:Pass   FAIL: $script:Fail" -ForegroundColor $(if($script:Fail -eq 0){'Green'}else{'Red'})
exit $script:Fail