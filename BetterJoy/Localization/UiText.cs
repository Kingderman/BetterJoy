using System.Globalization;
using System.Resources;

namespace BetterJoy.Localization;

internal static class UiText
{
    private static readonly ResourceManager ResourceManager = new("BetterJoy.Localization.UiText", typeof(UiText).Assembly);

    public static string Get(string name)
    {
        return ResourceManager.GetString(name, CultureInfo.CurrentUICulture) ?? name;
    }

    public static string? TryGet(string name)
    {
        return ResourceManager.GetString(name, CultureInfo.CurrentUICulture);
    }

    public static string Format(string name, params object?[] args)
    {
        return string.Format(CultureInfo.CurrentUICulture, Get(name), args);
    }

    public static string Main_Title => Get(nameof(Main_Title));

    public static string Main_ConnectedControllers => Get(nameof(Main_ConnectedControllers));

    public static string Main_Github => Get(nameof(Main_Github));

    public static string Main_StartInTray => Get(nameof(Main_StartInTray));

    public static string Main_StartOnBoot => Get(nameof(Main_StartOnBoot));

    public static string Main_AddControllers => Get(nameof(Main_AddControllers));

    public static string Main_Configuration => Get(nameof(Main_Configuration));

    public static string Main_Apply => Get(nameof(Main_Apply));

    public static string Main_Calibrate => Get(nameof(Main_Calibrate));

    public static string Main_Select => Get(nameof(Main_Select));

    public static string Main_Remap => Get(nameof(Main_Remap));

    public static string Main_Locate => Get(nameof(Main_Locate));

    public static string Main_Show => Get(nameof(Main_Show));

    public static string Main_Exit => Get(nameof(Main_Exit));

    public static string Main_ConfigTip => Get(nameof(Main_ConfigTip));

    public static string Main_JoinSplitTip => Get(nameof(Main_JoinSplitTip));

    public static string Main_TrayBalloon => Get(nameof(Main_TrayBalloon));

    public static string Main_TrayTitle => Get(nameof(Main_TrayTitle));

    public static string Language_Restart => Get(nameof(Language_Restart));

    public static string Setting_ConfigKey => Get(nameof(Setting_ConfigKey));

    public static string Reassign_Title => Get(nameof(Reassign_Title));

    public static string Reassign_Capture => Get(nameof(Reassign_Capture));

    public static string Reassign_Home => Get(nameof(Reassign_Home));

    public static string Reassign_SlLeft => Get(nameof(Reassign_SlLeft));

    public static string Reassign_SrLeft => Get(nameof(Reassign_SrLeft));

    public static string Reassign_SlRight => Get(nameof(Reassign_SlRight));

    public static string Reassign_SrRight => Get(nameof(Reassign_SrRight));

    public static string Reassign_Shake => Get(nameof(Reassign_Shake));

    public static string Reassign_Inputs => Get(nameof(Reassign_Inputs));

    public static string Reassign_Actions => Get(nameof(Reassign_Actions));

    public static string Reassign_RecentreGyro => Get(nameof(Reassign_RecentreGyro));

    public static string Reassign_ActivateGyro => Get(nameof(Reassign_ActivateGyro));

    public static string Reassign_SwapAB => Get(nameof(Reassign_SwapAB));

    public static string Reassign_SwapXY => Get(nameof(Reassign_SwapXY));

    public static string Reassign_Ok => Get(nameof(Reassign_Ok));

    public static string Reassign_Tip => Get(nameof(Reassign_Tip));

    public static string Action_None => Get(nameof(Action_None));

    public static string Action_Disabled => Get(nameof(Action_Disabled));

    public static string ThirdParty_Title => Get(nameof(ThirdParty_Title));

    public static string ThirdParty_Settings => Get(nameof(ThirdParty_Settings));

    public static string ThirdParty_Type => Get(nameof(ThirdParty_Type));

    public static string ThirdParty_Close => Get(nameof(ThirdParty_Close));

    public static string ThirdParty_AllDevices => Get(nameof(ThirdParty_AllDevices));

    public static string ThirdParty_SwitchControllers => Get(nameof(ThirdParty_SwitchControllers));

    public static string ThirdParty_Add => Get(nameof(ThirdParty_Add));

    public static string ThirdParty_Remove => Get(nameof(ThirdParty_Remove));

    public static string ThirdParty_Refresh => Get(nameof(ThirdParty_Refresh));

    public static string Button_DpadDown => Get(nameof(Button_DpadDown));

    public static string Button_DpadRight => Get(nameof(Button_DpadRight));

    public static string Button_DpadLeft => Get(nameof(Button_DpadLeft));

    public static string Button_DpadUp => Get(nameof(Button_DpadUp));

    public static string Button_SL => Get(nameof(Button_SL));

    public static string Button_SR => Get(nameof(Button_SR));

    public static string Button_Minus => Get(nameof(Button_Minus));

    public static string Button_Home => Get(nameof(Button_Home));

    public static string Button_Plus => Get(nameof(Button_Plus));

    public static string Button_Capture => Get(nameof(Button_Capture));

    public static string Button_Stick => Get(nameof(Button_Stick));

    public static string Button_Shoulder1 => Get(nameof(Button_Shoulder1));

    public static string Button_Shoulder2 => Get(nameof(Button_Shoulder2));

    public static string Button_B => Get(nameof(Button_B));

    public static string Button_A => Get(nameof(Button_A));

    public static string Button_Y => Get(nameof(Button_Y));

    public static string Button_X => Get(nameof(Button_X));

    public static string Button_Stick2 => Get(nameof(Button_Stick2));

    public static string Button_Shoulder21 => Get(nameof(Button_Shoulder21));

    public static string Button_Shoulder22 => Get(nameof(Button_Shoulder22));

    public static string Controller_JoyconLeft => Get(nameof(Controller_JoyconLeft));

    public static string Controller_JoyconRight => Get(nameof(Controller_JoyconRight));

    public static string Controller_Pro => Get(nameof(Controller_Pro));

    public static string Controller_SNES => Get(nameof(Controller_SNES));

    public static string Controller_NES => Get(nameof(Controller_NES));

    public static string Controller_FamicomI => Get(nameof(Controller_FamicomI));

    public static string Controller_FamicomII => Get(nameof(Controller_FamicomII));

    public static string Controller_N64 => Get(nameof(Controller_N64));

    public static string Controller_Generic => Get(nameof(Controller_Generic));

    public static string Log_ErrorInitLog => Get(nameof(Log_ErrorInitLog));

    public static string Log_CannotGetRunOnBoot => Get(nameof(Log_CannotGetRunOnBoot));

    public static string Log_Closing => Get(nameof(Log_Closing));

    public static string Log_Resume => Get(nameof(Log_Resume));

    public static string Log_Suspend => Get(nameof(Log_Suspend));

    public static string Log_CannotSetRunOnBoot => Get(nameof(Log_CannotSetRunOnBoot));

    public static string Log_ConfigApplied => Get(nameof(Log_ConfigApplied));

    public static string Log_ConfigWriteError => Get(nameof(Log_ConfigWriteError));

    public static string Log_ClickToCalibrate => Get(nameof(Log_ClickToCalibrate));

    public static string Log_ClickToLocate => Get(nameof(Log_ClickToLocate));

    public static string Log_NoMotionData => Get(nameof(Log_NoMotionData));

    public static string Log_NoStickData => Get(nameof(Log_NoStickData));

    public static string Log_CalibrationDisconnected => Get(nameof(Log_CalibrationDisconnected));

    public static string Log_CalibratingMotion => Get(nameof(Log_CalibratingMotion));

    public static string Log_KeepFlat => Get(nameof(Log_KeepFlat));

    public static string Log_CalibrationStartsIn => Get(nameof(Log_CalibrationStartsIn));

    public static string Log_MotionCalibrationDone => Get(nameof(Log_MotionCalibrationDone));

    public static string Log_CalibratingStickCenter => Get(nameof(Log_CalibratingStickCenter));

    public static string Log_KeepSticksCenter => Get(nameof(Log_KeepSticksCenter));

    public static string Log_StickCenterDone => Get(nameof(Log_StickCenterDone));

    public static string Log_CalibratingStickRange => Get(nameof(Log_CalibratingStickRange));

    public static string Log_MoveSticksCircle => Get(nameof(Log_MoveSticksCircle));

    public static string Log_StickRangeDone => Get(nameof(Log_StickRangeDone));

    public static string Log_ResettingConnection => Get(nameof(Log_ResettingConnection));

    public static string Log_UsingUsb => Get(nameof(Log_UsingUsb));

    public static string Log_UsingBluetooth => Get(nameof(Log_UsingBluetooth));

    public static string Log_UnknownDeviceType => Get(nameof(Log_UnknownDeviceType));

    public static string Log_PoweringOff => Get(nameof(Log_PoweringOff));

    public static string Log_LowBattery => Get(nameof(Log_LowBattery));

    public static string Log_Dropped => Get(nameof(Log_Dropped));

    public static string Log_SoftReconnect => Get(nameof(Log_SoftReconnect));

    public static string Log_DroppedInvalidHandle => Get(nameof(Log_DroppedInvalidHandle));

    public static string Log_Disconnected => Get(nameof(Log_Disconnected));

    public static string Log_PollCannotStart => Get(nameof(Log_PollCannotStart));

    public static string Log_ReceiveThreadError => Get(nameof(Log_ReceiveThreadError));

    public static string Log_SendThreadError => Get(nameof(Log_SendThreadError));

    public static string Log_Ready => Get(nameof(Log_Ready));

    public static string Log_SensorCalibrationMissing => Get(nameof(Log_SensorCalibrationMissing));

    public static string Log_CalibrationReadError => Get(nameof(Log_CalibrationReadError));

    public static string Log_UsingUserStickCalibration => Get(nameof(Log_UsingUserStickCalibration));

    public static string Log_UsingControllerStickCalibration => Get(nameof(Log_UsingControllerStickCalibration));

    public static string Log_UsingDefaultStickCalibration => Get(nameof(Log_UsingDefaultStickCalibration));

    public static string Log_UsingUserSensorCalibration => Get(nameof(Log_UsingUserSensorCalibration));

    public static string Log_UsingControllerSensorCalibration => Get(nameof(Log_UsingControllerSensorCalibration));

    public static string Log_UsingDefaultSensorCalibration => Get(nameof(Log_UsingDefaultSensorCalibration));

    public static string Log_ReadSpiError => Get(nameof(Log_ReadSpiError));

    public static string Log_InvalidSetting => Get(nameof(Log_InvalidSetting));

    public static string Log_InvalidHidapiDll => Get(nameof(Log_InvalidHidapiDll));

    public static string Log_HidapiInitFailed => Get(nameof(Log_HidapiInitFailed));

    public static string Log_HidapiCallbackFailed => Get(nameof(Log_HidapiCallbackFailed));

    public static string Log_DeviceNotificationError => Get(nameof(Log_DeviceNotificationError));

    public static string Log_InvalidProductId => Get(nameof(Log_InvalidProductId));

    public static string Log_InvalidThirdPartyType => Get(nameof(Log_InvalidThirdPartyType));

    public static string Log_UnableToOpenDevice => Get(nameof(Log_UnableToOpenDevice));

    public static string Log_ControllerConnected => Get(nameof(Log_ControllerConnected));

    public static string Log_CouldNotConnect => Get(nameof(Log_CouldNotConnect));

    public static string Log_VirtualConnectRetry => Get(nameof(Log_VirtualConnectRetry));

    public static string Log_VirtualUnjoinedRetry => Get(nameof(Log_VirtualUnjoinedRetry));

    public static string Log_ControllerDisconnected => Get(nameof(Log_ControllerDisconnected));

    public static string Log_VirtualReconnected => Get(nameof(Log_VirtualReconnected));

    public static string Log_VirtualReconnectRetry => Get(nameof(Log_VirtualReconnectRetry));

    public static string Log_HidapiDeregisterFailed => Get(nameof(Log_HidapiDeregisterFailed));

    public static string Log_VirtualSplitRetry => Get(nameof(Log_VirtualSplitRetry));

    public static string Log_UdpSocketClosed => Get(nameof(Log_UdpSocketClosed));

    public static string Log_MotionServerPortBusy => Get(nameof(Log_MotionServerPortBusy));

    public static string Log_UdpReceiveError => Get(nameof(Log_UdpReceiveError));

    public static string Log_UdpSendError => Get(nameof(Log_UdpSendError));

    public static string Log_MotionServerStarted => Get(nameof(Log_MotionServerStarted));

    public static string Log_MotionServerStopped => Get(nameof(Log_MotionServerStopped));

    public static string Log_VigemNotFound => Get(nameof(Log_VigemNotFound));

    public static string Log_VigemBusy => Get(nameof(Log_VigemBusy));

    public static string Log_VigemVersion => Get(nameof(Log_VigemVersion));

    public static string Log_VigemAlloc => Get(nameof(Log_VigemAlloc));

    public static string Log_VigemAlreadyConnected => Get(nameof(Log_VigemAlreadyConnected));

    public static string Log_MotionServerOff => Get(nameof(Log_MotionServerOff));

    public static string Log_AllSystemsGo => Get(nameof(Log_AllSystemsGo));

    public static string Log_HidHideNotInstalled => Get(nameof(Log_HidHideNotInstalled));

    public static string Log_HidHideStartFailed => Get(nameof(Log_HidHideStartFailed));

    public static string Log_HidHideEnabled => Get(nameof(Log_HidHideEnabled));

    public static string Log_NoDeviceInstance => Get(nameof(Log_NoDeviceInstance));

    public static string Log_NoParentInstance => Get(nameof(Log_NoParentInstance));

    public static string Log_BlockListFailed => Get(nameof(Log_BlockListFailed));

    public static string Log_HidHideDisableFailed => Get(nameof(Log_HidHideDisableFailed));

    public static string Log_HidHideDisabled => Get(nameof(Log_HidHideDisabled));

    public static string Log_InstanceAlreadyRunning => Get(nameof(Log_InstanceAlreadyRunning));

}
