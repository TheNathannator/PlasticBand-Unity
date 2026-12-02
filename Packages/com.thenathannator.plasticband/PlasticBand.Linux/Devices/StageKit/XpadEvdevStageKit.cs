using HIDrogen.Devices.LowLevel;
using HIDrogen.Imports.Linux;
using PlasticBand.Devices;
using PlasticBand.Linux.LowLevel;
using PlasticBand.LowLevel;
using UnityEngine.InputSystem.Layouts;

namespace PlasticBand.Linux.Devices
{
    [InputControlLayout(displayName = "Rock Band Stage Kit for Xbox 360", hideInUI = true)]
    internal class XpadEvdevStageKit : StageKit
    {
        internal new static void Initialize()
        {
            var mapping = new EvdevDeviceMapping()
                .WithKey(input_key_code.BTN_START, "start")
                .WithKey(input_key_code.BTN_SELECT, "select")
                .WithHat(0, "dpad")
                .WithKey(input_key_code_alt.BTN_A, "buttonSouth")
                .WithKey(input_key_code_alt.BTN_B, "buttonEast")
                .WithKey(input_key_code_alt.BTN_X, "buttonWest")
                .WithKey(input_key_code_alt.BTN_Y, "buttonNorth")
                .WithKey(input_key_code.BTN_TL, "leftShoulder")
                .WithKey(input_key_code.BTN_TR, "rightShoulder")
                .WithKey(input_key_code.BTN_THUMB_L, "leftStickPress")
                .WithKey(input_key_code.BTN_THUMB_R, "rightStickPress")
                .WithAbsButton(input_abs_code.ABS_Z, "leftTrigger")
                .WithAbsButton(input_abs_code.ABS_RZ, "rightTrigger")
                .WithStick(input_abs_code.ABS_X, "leftStick")
                .WithStick(input_abs_code.ABS_RX, "rightStick");

            // PDP Rock Band Stage Kit for Xbox 360
            EvdevLayoutFinder.RegisterLayout<XpadEvdevStageKit>(
                mapping,
                new EvdevDeviceMatcher()
                    .WithDriver(EvdevDefinitions.DriverXpad)
                    .WithXusbSubtype(XInputDeviceSubType.StageKit)
            );

            // Santroller V1 devices in XInput mode
            EvdevLayoutFinder.RegisterLayout<XpadEvdevStageKit>(
                mapping,
                SantrollerEvdevLayoutFinder.GetEvdevV1XpadMatcher(XInputDeviceSubType.StageKit, SantrollerDeviceType.StageKit)
            );
        }
    }
}
