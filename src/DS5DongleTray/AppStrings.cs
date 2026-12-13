using System.Globalization;

namespace DS5DongleTray;

internal enum AppLanguage
{
    English,
    Korean
}

/// <summary>
/// UI strings in code rather than .resx, so a single-file publish never produces satellite
/// assembly folders (ko/). Korean is used when the Windows UI language is Korean, English
/// otherwise; <c>--lang en|ko</c> overrides it. Log messages, JSON keys and protocol
/// identifiers stay in English and are not routed through this class.
/// </summary>
internal static class AppStrings
{
    public static AppLanguage Language { get; private set; } = Detect(CultureInfo.CurrentUICulture);

    public static bool IsKorean => Language == AppLanguage.Korean;

    /// <summary>Applies <c>--lang en</c> / <c>--lang ko</c> (also <c>--lang=ko</c>) when present.</summary>
    public static void Initialize(string[] args)
    {
        for (var i = 0; i < args.Length; i++)
        {
            string? value = null;
            if (string.Equals(args[i], "--lang", StringComparison.OrdinalIgnoreCase) && i + 1 < args.Length)
            {
                value = args[i + 1];
            }
            else if (args[i].StartsWith("--lang=", StringComparison.OrdinalIgnoreCase))
            {
                value = args[i]["--lang=".Length..];
            }

            if (value is null)
            {
                continue;
            }

            if (string.Equals(value, "ko", StringComparison.OrdinalIgnoreCase))
            {
                Language = AppLanguage.Korean;
            }
            else if (string.Equals(value, "en", StringComparison.OrdinalIgnoreCase))
            {
                Language = AppLanguage.English;
            }
        }
    }

    internal static AppLanguage Detect(CultureInfo culture)
    {
        return string.Equals(culture.TwoLetterISOLanguageName, "ko", StringComparison.OrdinalIgnoreCase)
            ? AppLanguage.Korean
            : AppLanguage.English;
    }

    private static string T(string english, string korean) => IsKorean ? korean : english;

    // ---- common -----------------------------------------------------------

    public static string Unknown => T("Unknown", "알 수 없음");
    public static string UnknownValue(byte value) => T($"Unknown ({value})", $"알 수 없음 ({value})");
    public static string Close => T("Close", "닫기");
    public static string Save => T("Save", "저장");
    public static string Cancel => T("Cancel", "취소");
    public static string OpenRelease => T("Open Release", "릴리스 열기");
    public static string ErrorTitle => T("DS5DongleTray Error", "DS5DongleTray 오류");

    // ---- battery / power state -------------------------------------------

    public static string PowerDisconnected => T("Disconnected", "연결 끊김");
    public static string PowerDischarging => T("Discharging", "방전 중");
    public static string PowerCharging => T("Charging", "충전 중");
    public static string PowerComplete => T("Complete", "충전 완료");
    public static string PowerAbnormalVoltage => T("Abnormal Voltage", "전압 이상");
    public static string PowerAbnormalTemperature => T("Abnormal Temperature", "온도 이상");
    public static string PowerChargingError => T("Charging Error", "충전 오류");

    public static string ControllerDisconnectedMenu => T("Controller: disconnected", "컨트롤러: 연결 끊김");
    public static string BatteryUnknownMenu => T("Battery: unknown", "배터리: 알 수 없음");
    public static string BatteryNotConnectedMenu => T("Battery: not connected", "배터리: 연결 안 됨");
    public static string BatteryUnsupportedMenu => T("Battery: unsupported", "배터리: 지원 안 됨");
    public static string BatteryMenu(byte percent, string state) => T($"Battery: {percent}% - {state}", $"배터리: {percent}% - {state}");

    // ---- tray tooltip / menu ---------------------------------------------

    public static string TooltipStarting => T("DS5Dongle: starting", "DS5Dongle: 시작 중");
    public static string TooltipNotConnected => T("DS5Dongle: not connected", "DS5Dongle: 연결 안 됨");
    public static string TooltipBatteryUnsupported => T("DS5Dongle: battery unsupported by firmware", "DS5Dongle: 펌웨어가 배터리를 지원하지 않음");
    public static string TooltipBatteryUnknown => T("DS5Dongle: battery unknown", "DS5Dongle: 배터리 알 수 없음");
    public static string TooltipControllerDisconnected => T("DS5Dongle Controller: disconnected", "DS5Dongle 컨트롤러: 연결 끊김");
    public static string TooltipBattery(byte percent, string state) => T($"DS5Dongle Battery: {percent}% - {state}", $"DS5Dongle 배터리: {percent}% - {state}");
    public static string TooltipBatteryLevelUnknown => T("DS5Dongle Battery: unknown", "DS5Dongle 배터리: 알 수 없음");
    public static string TooltipWakeStandby => T("May be in keyboard-only wake standby", "키보드 전용 대기 모드일 수 있음");

    public static string AudioNotConnected => T("Audio: not connected", "오디오: 연결 안 됨");
    public static string AudioUnknown => T("Audio: unknown", "오디오: 알 수 없음");
    public static string AudioShort(bool micActive, bool speakerActive) =>
        T($"Mic: {Active(micActive)}, Speaker: {Active(speakerActive)}", $"마이크: {Active(micActive)}, 스피커: {Active(speakerActive)}");
    public static string AudioMenu(string shortText) => T($"Audio: {shortText}", $"오디오: {shortText}");
    private static string Active(bool active) => active ? T("active", "사용 중") : T("idle", "대기");

    public static string FirmwareMenu(string? version) => T($"Firmware: {version ?? "unknown"}", $"펌웨어: {version ?? "알 수 없음"}");
    public static string RssiMenu(int? rssi) => T($"RSSI: {rssi?.ToString() ?? "unknown"}", $"RSSI: {rssi?.ToString() ?? "알 수 없음"}");
    public static string MenuRefreshNow => T("Refresh now", "지금 새로 고침");
    public static string MenuSettings => T("Settings...", "설정...");
    public static string MenuUpdateFirmware => T("Update Firmware...", "펌웨어 업데이트...");
    public static string MenuUpdateApp => T("Update App...", "앱 업데이트...");
    public static string MenuOpenConfigPage => T("Open Config Page", "설정 페이지 열기");
    public static string MenuOpenRepository => T("Open GitHub Repository", "GitHub 저장소 열기");
    public static string MenuExit => T("Exit", "종료");

    public static string FirmwareUpdateChecking => T("Firmware update: checking...", "펌웨어 업데이트: 확인 중...");
    public static string FirmwareUpdateAutoCheckOff => T("Firmware update: auto-check off", "펌웨어 업데이트: 자동 확인 꺼짐");
    public static string FirmwareUpdateCheckFailed => T("Firmware update: check failed", "펌웨어 업데이트: 확인 실패");
    public static string FirmwareUpdateUpToDate => T("Firmware update: up to date", "펌웨어 업데이트: 최신 버전");
    public static string FirmwareUpdateNotChecked => T("Firmware update: not checked yet", "펌웨어 업데이트: 아직 확인 안 함");
    public static string FirmwareUpdateUnknown => T("Firmware update: unknown", "펌웨어 업데이트: 알 수 없음");
    public static string FirmwareUpdateAvailable(string tag) => T($"Update available: {tag}", $"업데이트 있음: {tag}");
    public static string AppUpdateChecking => T("App update: checking...", "앱 업데이트: 확인 중...");
    public static string AppUpdateAutoCheckOff => T("App update: auto-check off", "앱 업데이트: 자동 확인 꺼짐");
    public static string AppUpdateCheckFailed => T("App update: check failed", "앱 업데이트: 확인 실패");
    public static string AppUpdateUpToDate => T("App update: up to date", "앱 업데이트: 최신 버전");
    public static string AppUpdateNotChecked => T("App update: not checked yet", "앱 업데이트: 아직 확인 안 함");
    public static string AppUpdateUnknown => T("App update: unknown", "앱 업데이트: 알 수 없음");
    public static string AppUpdateAvailableMenu(string tag) => T($"App update available: {tag}", $"앱 업데이트 있음: {tag}");
    public static string SettingsFailedTitle => T("DS5Dongle Settings Failed", "DS5Dongle 설정 창 오류");
    public static string FirmwareUpdateFailedTitle => T("DS5Dongle Firmware Update Failed", "DS5Dongle 펌웨어 업데이트 창 오류");
    public static string AppUpdateWindowFailedTitle => T("DS5DongleTray App Update Failed", "DS5DongleTray 앱 업데이트 창 오류");

    // ---- config display ---------------------------------------------------

    public static string PollingRealTime => T("Real-time", "실시간");
    public static string ControllerModeAuto => T("Auto", "자동");

    // ---- settings window --------------------------------------------------

    public static string SettingsTitle => T("DS5Dongle Settings", "DS5Dongle 설정");
    public static string TabGeneral => T("General", "일반");
    public static string TabFirmware => T("Firmware", "펌웨어");
    public static string TabOverlay => T("Overlay", "오버레이");

    public static string GroupFeedback => T("Feedback output", "피드백 출력");
    public static string GroupPerformance => T("Performance", "성능");
    public static string GroupGpio => T("GPIO integration", "GPIO 연동");
    public static string GroupPower => T("Power && indicators", "전원 및 표시등");
    public static string GroupCompatibility => T("Compatibility", "호환성");
    public static string GroupProfiles => T("Profiles", "프로필");

    public static string HapticsGain => T("Haptics gain", "햅틱 강도");
    public static string SpeakerGain => T("Speaker gain (0=auto)", "스피커 게인 (0=자동)");
    public static string TriggerReduction => T("Trigger feedback reduction", "트리거 피드백 감소");
    public static string AudioBufferLength => T("Audio buffer length", "오디오 버퍼 길이");
    public static string LockVolume => T("Lock volume", "볼륨 잠금");
    public static string PollingRateMode => T("Polling rate mode", "폴링 레이트 모드");
    public static string SinglePacketMode => T("Single packet mode", "단일 패킷 모드");
    public static string StatusGpioPin => T("Status GPIO pin", "상태 GPIO 핀");
    public static string StatusGpioMode => T("Status GPIO mode", "상태 GPIO 모드");
    public static string InactiveTime => T("Inactive time (0=disabled)", "미사용 시간 (0=사용 안 함)");
    public static string DisconnectOnDock => T("Disconnect on dock", "충전 독 거치 시 연결 해제");
    public static string DisablePicoLed => T("Disable Pico LED", "Pico LED 끄기");
    public static string WakeOnPs => T("Wake host on PS press", "PS 버튼으로 PC 깨우기");
    public static string Microphone => T("Microphone", "마이크");
    public static string SpeakerHeadset => T("Speaker / headset", "스피커 / 헤드셋");
    public static string ControllerMode => T("Controller mode", "컨트롤러 모드");
    public static string EnableUsbSerial => T("Enable USB serial number", "USB 일련번호 사용");

    public static string Hz250 => "250 Hz";
    public static string Hz500 => "500 Hz";
    public static string Hz1000 => "1000 Hz";
    public static string RouteAuto => T("Auto", "자동");
    public static string RouteBuiltIn => T("Built-in", "내장");
    public static string RouteHeadphone => T("Headphone", "헤드폰");
    public static string RouteDisabled => T("Disabled", "사용 안 함");
    public static string GpioDisabled => T("Disabled (255)", "사용 안 함 (255)");
    public static string GpioPinName(byte pin) => $"GPIO {pin}";
    public static string GpioModeHigh => T("High while connected", "연결 중 High 유지");
    public static string GpioModePulse => T("200ms pulse on connect", "연결 시 200ms 펄스");

    public static string Preset => T("Preset", "프리셋");
    public static string ProfileLoad => T("Load", "불러오기");
    public static string ProfileSaveCurrent => T("Save current", "현재 설정 저장");
    public static string ProfileDelete => T("Delete", "삭제");
    public static string Refresh => T("Refresh", "새로 고침");
    public static string Apply => T("Apply", "적용");
    public static string ReconnectUsb => T("Reconnect USB", "USB 재연결");
    public static string ResetDefaults => T("Reset Defaults", "기본값 복원");

    public static string RequiresV080 => T("Requires firmware v0.8.0+", "펌웨어 v0.8.0 이상이 필요합니다.");
    public static string SelectGpioPinFirst => T("Select a status GPIO pin first.", "먼저 상태 GPIO 핀을 선택하세요.");
    public static string FirmwareLayout(string layout) => T($"Firmware layout: {layout}", $"펌웨어 레이아웃: {layout}");
    public static string FirmwareLayoutNotDetected(string layout) =>
        T($"Firmware layout: not detected (showing {layout} fields)", $"펌웨어 레이아웃: 감지 안 됨 ({layout} 항목 표시 중)");

    public static string LoadingConfig => T("Loading config...", "설정을 불러오는 중...");
    public static string ConfigLoaded => T("Config loaded.", "설정을 불러왔습니다.");
    public static string ConfigUnavailable => T("Config is unavailable or unsupported.", "설정을 읽을 수 없거나 지원하지 않는 펌웨어입니다.");
    public static string ApplyingConfig => T("Applying config...", "설정을 적용하는 중...");
    public static string SavingConfig => T("Saving config...", "설정을 저장하는 중...");
    public static string AppliedToRam => T("Applied to RAM.", "RAM에 적용했습니다.");
    public static string SavedToFlash => T("Saved to flash.", "플래시에 저장했습니다.");
    public static string ReadBackFailed => T("Could not read the config back to confirm.", "적용 결과를 다시 읽어 확인하지 못했습니다.");
    public static string GpioRejected(byte pin) =>
        T($"GPIO {pin} was rejected by the firmware (reserved or unavailable on this board); status GPIO is now Disabled (255).",
          $"펌웨어가 GPIO {pin}을(를) 거부했습니다(이 보드에서 예약되었거나 사용할 수 없는 핀). 상태 GPIO가 사용 안 함(255)으로 바뀌었습니다.");
    public static string ValuesAdjusted =>
        T("Some values were adjusted by the firmware; the form shows the values now in use.", "펌웨어가 일부 값을 조정했습니다. 화면에는 현재 적용된 값이 표시됩니다.");
    public static string ReconnectRequiredNote =>
        T("Reconnect USB is required for polling/controller/USB descriptor changes.", "폴링/컨트롤러/USB 디스크립터 변경을 반영하려면 USB 재연결이 필요합니다.");
    public static string ReconnectingUsb => T("Reconnecting USB...", "USB 재연결 중...");
    public static string UsbReconnectRequested => T("USB reconnect requested.", "USB 재연결을 요청했습니다.");
    public static string Failed => T("Failed.", "실패했습니다.");
    public static string DefaultsLoaded => T("Defaults loaded. Click Apply or Save to send them to the dongle.", "기본값을 불러왔습니다. 동글에 보내려면 적용 또는 저장을 누르세요.");
    public static string ReconnectRequiredTitle => T("Reconnect USB Required", "USB 재연결 필요");
    public static string ReconnectRequiredPrompt =>
        T("A USB descriptor setting changed. Windows will not observe it until USB is reconnected.\n\nReconnect USB now?",
          "USB 디스크립터 설정이 바뀌었습니다. USB를 재연결해야 Windows에 반영됩니다.\n\n지금 USB를 재연결할까요?");

    public static string ProfilesTitle => T("Profiles", "프로필");
    public static string SelectProfileFirst => T("Select a saved profile first.", "먼저 저장된 프로필을 선택하세요.");
    public static string BuiltInProfileReadOnly => T("Built-in profiles cannot be overwritten. Choose a different name.", "기본 제공 프로필은 덮어쓸 수 없습니다. 다른 이름을 고르세요.");
    public static string BuiltInProfileUndeletable => T("Built-in profiles cannot be deleted.", "기본 제공 프로필은 삭제할 수 없습니다.");
    public static string DeleteProfileTitle => T("Delete Profile", "프로필 삭제");
    public static string DeleteProfilePrompt(string name) => T($"Delete profile '{name}'?", $"'{name}' 프로필을 삭제할까요?");
    public static string ProfileLoaded(string name) => T($"Profile loaded: {name}", $"프로필을 불러왔습니다: {name}");
    public static string ProfileSaved(string name) => T($"Profile saved: {name}", $"프로필을 저장했습니다: {name}");
    public static string ProfileDeleted(string name) => T($"Profile deleted: {name}", $"프로필을 삭제했습니다: {name}");
    public static string SaveProfileTitle => T("Save Profile", "프로필 저장");
    public static string ProfileName => T("Profile name", "프로필 이름");
    public static string EnterProfileName => T("Enter a profile name.", "프로필 이름을 입력하세요.");

    // General tab
    public static string GroupWindowsStartup => T("Windows startup", "Windows 시작");
    public static string StartWithWindows => T("Start DS5DongleTray when I sign in to Windows", "Windows에 로그인하면 DS5DongleTray 시작");
    public static string AutoFirmwareUpdateCheck => T("Check for firmware updates automatically", "펌웨어 업데이트 자동 확인");
    public static string AutoAppUpdateCheck => T("Check for app updates automatically", "앱 업데이트 자동 확인");
    public static string StartupEnabled(string command) => T($"Enabled for current user.\nCommand: {command}", $"현재 사용자에 대해 켜져 있습니다.\n명령: {command}");
    public static string StartupDisabled =>
        T("Disabled. This setting uses the current user's Windows Run registry key and does not require administrator rights.",
          "꺼져 있습니다. 이 설정은 현재 사용자의 Windows Run 레지스트리 키를 사용하며 관리자 권한이 필요하지 않습니다.");
    public static string WindowsStartupTitle => T("Windows Startup", "Windows 시작");
    public static string GroupPlanned => T("Planned", "예정 기능");
    public static string PlannedAudioGuard =>
        T("TODO: Audio Guard / Audio Check for detecting DS5Dongle speaker and microphone default-device issues.",
          "예정: DS5Dongle 스피커와 마이크의 기본 장치 문제를 감지하는 Audio Guard / Audio Check.");

    // Overlay tab
    public static string GroupOverlayTriggers => T("Overlay triggers", "오버레이 표시 조건");
    public static string OverlayOnLowBattery => T("Show overlay when battery is low", "배터리가 부족하면 오버레이 표시");
    public static string OverlayOnPsButton => T("Show overlay when PS button is pressed", "PS 버튼을 누르면 오버레이 표시");
    public static string OverlayOnChargingChanged => T("Show overlay when charging state changes", "충전 상태가 바뀌면 오버레이 표시");
    public static string OverlayOnTrayClick => T("Show overlay on tray icon left-click", "트레이 아이콘을 왼쪽 클릭하면 오버레이 표시");
    public static string GroupOverlayBehavior => T("Overlay behavior", "오버레이 동작");
    public static string LowBatteryThreshold => T("Low battery threshold (%)", "배터리 부족 기준 (%)");
    public static string DisplayDuration => T("Display duration (sec)", "표시 시간 (초)");
    public static string OverlayHint =>
        T("Overlay settings are saved immediately. PS button overlay uses lightweight input-report polling and can be disabled here.",
          "오버레이 설정은 즉시 저장됩니다. PS 버튼 오버레이는 가벼운 입력 리포트 폴링을 사용하며 여기서 끌 수 있습니다.");

    // ---- firmware tab help (balloon tooltips) -----------------------------

    public static string HelpHapticsGain => T("Default: 1.0", "기본값: 1.0");
    public static string HelpSpeakerGain =>
        T("Makes the speaker louder.\n0: Auto mode; some games will set this value automatically.",
          "스피커 소리를 더 크게 만듭니다.\n0: 자동 모드. 일부 게임은 이 값을 자동으로 설정합니다.");
    public static string HelpTriggerReduction =>
        T("0: Auto mode. Higher values reduce adaptive trigger feedback more.\nCurrent testing shows the reduction mainly affects automatic rifle triggers; other effects are less noticeable.",
          "0: 자동 모드. 값이 클수록 적응형 트리거 피드백이 더 많이 줄어듭니다.\n현재 테스트 결과로는 주로 자동 소총류 트리거에 영향을 주며, 다른 효과에서는 차이가 덜 느껴집니다.");
    public static string HelpAudioBufferLength =>
        T("Lower values reduce latency, but may cause occasional audio stutters. Higher values are more stable. Used for: HD rumble, speaker, and headphone jack.",
          "값이 낮을수록 지연이 줄지만 가끔 소리가 끊길 수 있습니다. 값이 높을수록 안정적입니다. 적용 대상: HD 진동, 스피커, 헤드폰 단자.");
    public static string HelpLockVolume =>
        T("Ignore volume settings from games or software.", "게임이나 소프트웨어가 보내는 볼륨 설정을 무시합니다.");
    public static string HelpPollingRate =>
        T("1000 Hz keeps a 1 ms USB report interval. Real-time forwards each controller report as soon as it arrives and may cause gyro jitter. 500 Hz is recommended.",
          "1000 Hz는 1 ms USB 리포트 간격을 유지합니다. 실시간은 컨트롤러 리포트를 도착하는 즉시 전달하며 자이로 떨림이 생길 수 있습니다. 500 Hz를 권장합니다.");
    public static string HelpSinglePacket =>
        T("Send one audio frame per Bluetooth packet instead of two. Recommended when the audio buffer length is below 32.",
          "블루투스 패킷 하나에 오디오 프레임을 두 개 대신 하나만 보냅니다. 오디오 버퍼 길이가 32 미만일 때 권장합니다.");
    public static string HelpStatusGpioPin =>
        T("Pico 2 W supports GPIO 2-22 and 26-28 here. GPIO 0/1 are reserved for UART; 23/24/25/29 are used by wireless hardware or VSYS. 255 disables the output.",
          "Pico 2 W에서는 GPIO 2~22, 26~28을 사용할 수 있습니다. GPIO 0/1은 UART용으로 예약되어 있고, 23/24/25/29는 무선 하드웨어나 VSYS가 사용합니다. 255는 출력을 끕니다.");
    public static string HelpStatusGpioMode =>
        T("Keep the output high while a controller is connected, or emit a 200 ms pulse when it connects.",
          "컨트롤러가 연결되어 있는 동안 출력을 High로 유지하거나, 연결될 때 200 ms 펄스를 한 번 내보냅니다.");
    public static string HelpInactiveTime =>
        T("Idle auto-disconnect\n0 disables it.", "미사용 시 자동 연결 해제\n0이면 사용하지 않습니다.");
    public static string HelpDisconnectOnDock =>
        T("Drop the Bluetooth link when the controller is placed on a charger or dock.",
          "컨트롤러를 충전기나 독에 올려놓으면 블루투스 연결을 끊습니다.");
    public static string HelpDisablePicoLed =>
        T("Turns off the always-on PICO LED. It will still blink when the controller battery is low.",
          "항상 켜져 있는 PICO LED를 끕니다. 컨트롤러 배터리가 부족하면 여전히 깜박입니다.");
    public static string HelpWakeOnPs =>
        T("Enable USB wake.\nNote: after enabling, USB will stay continuously connected.",
          "USB 깨우기를 사용합니다.\n참고: 켜면 USB 연결이 계속 유지됩니다.");
    public static string HelpAudioRoute =>
        T("0: Auto\n1: Built-in\n2: Headphone\n3: Disabled", "0: 자동\n1: 내장\n2: 헤드폰\n3: 사용 안 함");
    public static string HelpControllerMode =>
        T("Selects how the dongle identifies the controller over USB (DS5, DualSense Edge, or Auto).\nRequires USB reconnect.",
          "동글이 USB에서 컨트롤러를 어떤 장치로 알릴지 선택합니다(DS5, DualSense Edge, 자동).\nUSB 재연결이 필요합니다.");
    public static string HelpUsbSerial =>
        T("Exposes a USB serial number string to the host so apps can identify the device consistently.\nRequires USB reconnect.",
          "호스트에 USB 일련번호 문자열을 노출해 앱이 장치를 일관되게 식별할 수 있게 합니다.\nUSB 재연결이 필요합니다.");

    // ---- overlay ------------------------------------------------------------

    public static string OverlayReasonBattery => T("Battery", "배터리");
    public static string OverlayReasonChargingChanged => T("Charging state changed", "충전 상태 변경");
    public static string OverlayReasonLowBattery => T("Low battery", "배터리 부족");
    public static string OverlayReasonPsButton => T("PS button", "PS 버튼");
    public static string OverlayNotConnected => T("DS5Dongle not connected", "DS5Dongle 연결 안 됨");
    public static string OverlayBatteryUnknown => T("Battery unknown", "배터리 알 수 없음");

    // ---- firmware update window ---------------------------------------------

    public static string FirmwareUpdateTitle => T("DS5Dongle Firmware Update", "DS5Dongle 펌웨어 업데이트");
    public static string LatestReleaseChecking => T("Latest release: checking...", "최신 릴리스: 확인 중...");
    public static string CurrentFirmwareChecking => T("Current firmware: checking...", "현재 펌웨어: 확인 중...");
    public static string FirmwareAssetChecking => T("Firmware asset: checking...", "펌웨어 파일: 확인 중...");
    public static string Browse => T("Browse...", "찾아보기...");
    public static string UpdateLatest => T("Update Latest", "최신 버전 설치");
    public static string DownloadLatest => T("Download Latest", "최신 버전 받기");
    public static string InstallLocalUf2 => T("Install Local UF2", "로컬 UF2 설치");
    public static string EnterBootloader => T("Enter Bootloader", "부트로더 진입");
    public static string LatestReleaseWithRepo(string tag, string repository) => T($"Latest release: {tag} ({repository})", $"최신 릴리스: {tag} ({repository})");
    public static string CurrentFirmware(string? version) => T($"Current firmware: {version ?? "not detected"}", $"현재 펌웨어: {version ?? "감지 안 됨"}");
    public static string CurrentFirmwareUnknown => T("Current firmware: unknown", "현재 펌웨어: 알 수 없음");
    public static string FirmwareAsset(string name) => T($"Firmware asset: {name}", $"펌웨어 파일: {name}");
    public static string OfficialUpdateAvailable => T("Official update available. Download only; flash manually with BOOTSEL.", "공식 업데이트가 있습니다. 다운로드만 지원하며, BOOTSEL로 직접 플래싱하세요.");
    public static string OfficialUpToDate => T("Current official firmware is already up to date.", "현재 공식 펌웨어가 이미 최신 버전입니다.");
    public static string OfficialNotDetected => T("Current firmware could not be checked. Official release download is available only after detection.", "현재 펌웨어를 확인하지 못했습니다. 공식 릴리스 다운로드는 펌웨어가 감지된 뒤에만 가능합니다.");
    public static string FirmwareUpToDate => T("Current firmware is already up to date.", "현재 펌웨어가 이미 최신 버전입니다.");
    public static string FirmwareNotDetectedConnect => T("Current firmware could not be checked. Connect DS5Dongle before updating.", "현재 펌웨어를 확인하지 못했습니다. 업데이트 전에 DS5Dongle을 연결하세요.");
    public static string CustomUpdateAvailable => T("Update available. The dongle will reboot into UF2 mode.", "업데이트가 있습니다. 동글이 UF2 모드로 재부팅됩니다.");
    public static string CouldNotCheckReleases(string message) => T($"Could not check releases: {message}", $"릴리스를 확인하지 못했습니다: {message}");
    public static string ConfirmCustomUpdate => T("The dongle will reboot into UF2 bootloader mode, then the app will copy the latest firmware to it. Continue?", "동글이 UF2 부트로더 모드로 재부팅된 뒤 앱이 최신 펌웨어를 복사합니다. 계속할까요?");
    public static string ConfirmOfficialDownload => T("The latest official firmware will be downloaded to your Downloads folder. Flashing is not automated for original firmware. Continue?", "최신 공식 펌웨어를 다운로드 폴더에 받습니다. 공식 펌웨어는 자동 플래싱을 지원하지 않습니다. 계속할까요?");
    public static string FirmwareUpdateDialogTitle => T("Firmware Update", "펌웨어 업데이트");
    public static string UpdatedWith(string asset) => T($"Updated with {asset}.", $"{asset}(으)로 업데이트했습니다.");
    public static string DownloadedFlashManually(string asset) => T($"Downloaded {asset}. Flash manually with BOOTSEL.", $"{asset}을(를) 받았습니다. BOOTSEL로 직접 플래싱하세요.");
    public static string UpdateFailed(string message) => T($"Update failed: {message}", $"업데이트 실패: {message}");
    public static string FirmwareUpdateFailedDialogTitle => T("Firmware Update Failed", "펌웨어 업데이트 실패");
    public static string SelectUf2Title => T("Select DS5Dongle UF2 Firmware", "DS5Dongle UF2 펌웨어 선택");
    public static string Uf2Filter => T("UF2 firmware (*.uf2)|*.uf2|All files (*.*)|*.*", "UF2 펌웨어 (*.uf2)|*.uf2|모든 파일 (*.*)|*.*");
    public static string OpeningFilePicker => T("Opening file picker...", "파일 선택 창을 여는 중...");
    public static string ReadyToInstallUf2 => T("Ready to install selected UF2.", "선택한 UF2를 설치할 준비가 되었습니다.");
    public static string FileSelectionCanceled => T("File selection canceled.", "파일 선택을 취소했습니다.");
    public static string FilePickerFailed(string message) => T($"File picker failed: {message}", $"파일 선택 창 오류: {message}");
    public static string FilePickerFailedTitle => T("File Picker Failed", "파일 선택 창 오류");
    public static string SelectUf2First => T("Select a UF2 file or paste its full path first.", "먼저 UF2 파일을 선택하거나 전체 경로를 붙여 넣으세요.");
    public static string LocalFirmwareTitle => T("Local Firmware", "로컬 펌웨어");
    public static string ConfirmInstallLocal(string path) => T(
        $"The dongle will reboot into UF2 bootloader mode, then the app will copy this firmware file to it:\n\n{path}\n\nContinue?",
        $"동글이 UF2 부트로더 모드로 재부팅된 뒤 앱이 이 펌웨어 파일을 복사합니다:\n\n{path}\n\n계속할까요?");
    public static string InstallSelectedFirmwareTitle => T("Install Selected Firmware", "선택한 펌웨어 설치");
    public static string InstalledTo(string file, string destination) => T($"Installed {file} to {destination}.", $"{file}을(를) {destination}에 설치했습니다.");
    public static string ManualUpdateFailed(string message) => T($"Manual update failed: {message}", $"수동 업데이트 실패: {message}");
    public static string ManualUpdateFailedTitle => T("Manual Firmware Update Failed", "수동 펌웨어 업데이트 실패");
    public static string ConfirmEnterBootloader => T(
        "The dongle will reboot into UF2 bootloader mode without copying firmware.\n\nDS5Dongle will stop working until you copy a UF2 firmware file or unplug and reconnect the Pico. Continue?",
        "펌웨어를 복사하지 않고 동글을 UF2 부트로더 모드로 재부팅합니다.\n\nUF2 펌웨어 파일을 복사하거나 Pico를 뽑았다 다시 꽂을 때까지 DS5Dongle이 동작하지 않습니다. 계속할까요?");
    public static string EnterBootloaderTitle => T("Enter Bootloader", "부트로더 진입");
    public static string BootloaderFailed(string message) => T($"Bootloader entry failed: {message}", $"부트로더 진입 실패: {message}");
    public static string BootloaderFailedTitle => T("Bootloader Entry Failed", "부트로더 진입 실패");

    // FirmwareUpdater / DongleHidClient messages that reach the UI
    public static string NoStandardFirmwareAsset => T("Latest release does not contain a standard .uf2 firmware asset.", "최신 릴리스에 표준 .uf2 펌웨어 파일이 없습니다.");
    public static string CheckingLatestRelease => T("Checking latest release...", "최신 릴리스를 확인하는 중...");
    public static string Downloading(string name) => T($"Downloading {name}...", $"{name} 받는 중...");
    public static string DownloadedTo(string path) => T($"Downloaded to {path}.", $"{path}에 받았습니다.");
    public static string FirmwarePathEmpty => T("Firmware path is empty.", "펌웨어 경로가 비어 있습니다.");
    public static string FirmwareFileNotFound => T("Firmware file was not found.", "펌웨어 파일을 찾을 수 없습니다.");
    public static string SelectUf2File => T("Please select a .uf2 firmware file.", ".uf2 펌웨어 파일을 선택하세요.");
    public static string RequestingBootloader => T("Requesting UF2 bootloader...", "UF2 부트로더를 요청하는 중...");
    public static string WaitingForUf2Drive => T("Waiting for UF2 drive...", "UF2 드라이브를 기다리는 중...");
    public static string Uf2DriveNotDetected => T("UF2 bootloader drive was not detected. This firmware may not support bootloader entry yet.", "UF2 부트로더 드라이브가 감지되지 않았습니다. 이 펌웨어는 아직 부트로더 진입을 지원하지 않을 수 있습니다.");
    public static string Uf2DriveDetected => T("UF2 bootloader drive detected.", "UF2 부트로더 드라이브를 감지했습니다.");
    public static string CopyingFirmwareTo(string drive) => T($"Copying firmware to {drive}...", $"{drive}에 펌웨어를 복사하는 중...");
    public static string FirmwareCopiedWaiting => T("Firmware copied. Waiting for device reboot...", "펌웨어를 복사했습니다. 장치 재부팅을 기다리는 중...");
    public static string DongleNotFound => T("DS5Dongle was not found.", "DS5Dongle을 찾을 수 없습니다.");
    public static string BootloaderRequiresCustom(string? version) => T(
        $"Firmware update requires custom firmware with '-custom' in the version string. Current firmware: {version ?? "unknown"}.",
        $"펌웨어 업데이트는 버전 문자열에 '-custom'이 들어간 커스텀 펌웨어에서만 가능합니다. 현재 펌웨어: {version ?? "알 수 없음"}.");

    // ---- app update window --------------------------------------------------

    public static string AppUpdateTitle => T("DS5DongleTray App Update", "DS5DongleTray 앱 업데이트");
    public static string CurrentApp(string version) => T($"Current app: {version}", $"현재 앱: {version}");
    public static string LatestRelease(string tag) => T($"Latest release: {tag}", $"최신 릴리스: {tag}");
    public static string AssetChecking => T("Asset: checking...", "파일: 확인 중...");
    public static string Asset(string name) => T($"Asset: {name}", $"파일: {name}");
    public static string UpdateApp => T("Update App", "앱 업데이트");
    public static string Download => T("Download", "다운로드");
    public static string AppUpdateAvailableRestart => T("Update available. The app will restart after updating.", "업데이트가 있습니다. 업데이트 후 앱이 다시 시작됩니다.");
    public static string AppUpdateAvailableNoSelfUpdate(string reason) => T($"Update available. Automatic replacement is unavailable: {reason}", $"업데이트가 있습니다. 자동 교체를 사용할 수 없습니다: {reason}");
    public static string AppUpToDate => T("Current app is already up to date.", "현재 앱이 이미 최신 버전입니다.");
    public static string CouldNotCheckAppReleases(string message) => T($"Could not check app releases: {message}", $"앱 릴리스를 확인하지 못했습니다: {message}");
    public static string AppUpdateDialogTitle => T("App Update", "앱 업데이트");
    public static string ConfirmAppUpdate => T("DS5DongleTray will download the latest exe, close itself, replace the current exe, and restart. Continue?", "DS5DongleTray가 최신 exe를 받은 뒤 종료하고, 현재 exe를 교체한 다음 다시 시작합니다. 계속할까요?");
    public static string UpdateAppTitle => T("Update App", "앱 업데이트");
    public static string StartingUpdater => T("Starting updater...", "업데이트 도구를 시작하는 중...");
    public static string AppUpdateFailed(string message) => T($"App update failed: {message}", $"앱 업데이트 실패: {message}");
    public static string AppUpdateFailedTitle => T("App Update Failed", "앱 업데이트 실패");
    public static string DownloadFailed(string message) => T($"Download failed: {message}", $"다운로드 실패: {message}");
    public static string AppDownloadFailedTitle => T("App Download Failed", "앱 다운로드 실패");

    // AppUpdater messages that reach the UI
    public static string NoWindowsExeAsset => T("Latest release does not contain a Windows x64 .exe asset.", "최신 릴리스에 Windows x64 .exe 파일이 없습니다.");
    public static string VerifyingSha256 => T("Verifying SHA256...", "SHA256을 확인하는 중...");
    public static string NotStandaloneExe => T("The app is not running as a standalone exe.", "앱이 단일 exe로 실행되고 있지 않습니다.");
    public static string UnexpectedExecutableName(string name) => T($"Unexpected executable name: {name}", $"예상과 다른 실행 파일 이름: {name}");
    public static string ExeDirectoryUnknown => T("The executable directory could not be determined.", "실행 파일 폴더를 확인할 수 없습니다.");
    public static string ExeDirectoryNotWritable(string message) => T($"The executable directory is not writable: {message}", $"실행 파일 폴더에 쓸 수 없습니다: {message}");
    public static string ExePathUnknown => T("The current executable path could not be determined.", "현재 실행 파일 경로를 확인할 수 없습니다.");
    public static string ChecksumInvalid => T("SHA256 checksum file did not contain a valid hash.", "SHA256 체크섬 파일에 올바른 해시가 없습니다.");
    public static string ChecksumMismatch => T("Downloaded app update failed SHA256 verification.", "받은 앱 업데이트가 SHA256 검증에 실패했습니다.");
    public static string StartupKeyUnavailable => T("Could not open the current-user startup registry key.", "현재 사용자 시작 프로그램 레지스트리 키를 열 수 없습니다.");
}
