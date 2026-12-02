using HIDrogen.Devices.LowLevel;
using HIDrogen.Imports.Linux;
using PlasticBand.Devices;
using PlasticBand.Linux.LowLevel;
using PlasticBand.LowLevel;
using UnityEngine.InputSystem.Layouts;
using UnityEngine.InputSystem.LowLevel;

namespace PlasticBand.Linux.Devices
{
    [InputControlLayout(stateType = typeof(TranslatedFiveLaneState), displayName = "Guitar Hero Drumkit for Xbox 360", hideInUI = true)]
    internal class XpadEvdevFiveLaneDrumkit : EvdevFiveLaneDrumkit<XpadEvdevFiveLaneDrumkit>
    {
        static XpadEvdevFiveLaneDrumkit()
        {
            s_RedPad = input_key_code_alt.BTN_B;
            s_YellowCymbal = input_key_code_alt.BTN_Y;
            s_BluePad = input_key_code_alt.BTN_X;
            s_OrangeCymbal = input_key_code.BTN_TR;
            s_GreenPad = input_key_code_alt.BTN_A;
            s_Kick = input_key_code.BTN_TL;

            s_PackedVelocity_GreenRed = input_abs_code.ABS_Y;
            s_Packed_YellowBlue = input_abs_code.ABS_RX;
            s_Packed_OrangeKick = input_abs_code.ABS_RY;

            s_PackedVelocity_GreenRed_Options = EvdevAxisOption.Inverted;
            s_Packed_OrangeKick_Options = EvdevAxisOption.Inverted;
        }

        internal new static void Initialize()
        {
            var xpadMappings = new EvdevDeviceMapping()
                .WithKey(s_Start, "start")
                .WithKey(s_Select, "select")
                .WithKey(s_RedPad, "redPad")
                .WithKey(s_YellowCymbal, "yellowCymbal")
                .WithKey(s_BluePad, "bluePad")
                .WithKey(s_OrangeCymbal, "orangeCymbal")
                .WithKey(s_GreenPad, "greenPad")
                .WithKey(s_Kick, "kick")
                .WithHat(0, "dpad")
                .WithAbs(s_PackedVelocity_GreenRed, "velocityGR")
                .WithAbs(s_Packed_YellowBlue, "velocityYB")
                .WithAbs(s_Packed_OrangeKick, "velocityOK");

            // RedOctane Guitar Hero 5, Band Hero, and Warriors of Rock Drumkit for Xbox 360
            EvdevLayoutFinder.RegisterStaticLayout<XpadEvdevFiveLaneDrumkit>(
                xpadMappings,
                new EvdevDeviceMatcher()
                    .WithDriver(EvdevDefinitions.DriverXpad)
                    .WithXusbSubtype(XInputDeviceSubType.DrumKit)
                    .WithHardwareIds(0x1430, 0x0805)
            );

            // Santroller V1 devices in XInput mode
            EvdevLayoutFinder.RegisterStaticLayout<XpadEvdevFiveLaneDrumkit>(
                xpadMappings,
                SantrollerEvdevLayoutFinder.GetEvdevV1XpadMatcher(XInputDeviceSubType.DrumKit, SantrollerDeviceType.GuitarHeroDrums)
            );
        }

        protected override unsafe void ReadVelocities(
            StateEvent* stateEvent,
            out UInt7 red, out UInt7 yellow, out UInt7 blue,
            out UInt7 orange, out UInt7 green, out UInt7 kick
        )
        {
            ReadPackedVelocities(
                stateEvent,
                out red, out yellow, out blue,
                out orange, out green, out kick
            );
        }
    }
}
