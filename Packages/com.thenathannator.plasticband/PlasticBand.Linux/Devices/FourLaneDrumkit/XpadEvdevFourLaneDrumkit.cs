using HIDrogen.Devices.LowLevel;
using HIDrogen.Imports.Linux;
using PlasticBand.Devices;
using PlasticBand.Linux.LowLevel;
using PlasticBand.LowLevel;
using UnityEngine.InputSystem.Layouts;
using UnityEngine.InputSystem.LowLevel;

namespace PlasticBand.Linux.Devices
{
    [InputControlLayout(stateType = typeof(XInputFourLaneDrumkitLayout), displayName = "Rock Band Drumkit for Xbox 360", hideInUI = true)]
    internal class XpadEvdevFourLaneDrumkit : EvdevFourLaneDrumkit<XpadEvdevFourLaneDrumkit>
    {
        static XpadEvdevFourLaneDrumkit()
        {
            s_South = input_key_code_alt.BTN_A;
            s_East = input_key_code_alt.BTN_B;
            s_West = input_key_code_alt.BTN_X;
            s_North = input_key_code_alt.BTN_Y;

            s_Red = input_key_code_alt.BTN_B;
            s_Yellow = input_key_code_alt.BTN_Y;
            s_Blue = input_key_code_alt.BTN_X;
            s_Green = input_key_code_alt.BTN_A;

            s_PadFlag = input_key_code.BTN_THUMB_R;
            s_CymbalFlag = input_key_code.BTN_TR;

            s_Kick1 = input_key_code.BTN_TL;
            s_Kick2 = input_key_code.BTN_THUMB_L;

            s_RedVelocity = input_abs_code.ABS_X;
            s_YellowVelocity = input_abs_code.ABS_Y;
            s_BlueVelocity = input_abs_code.ABS_RX;
            s_GreenVelocity = input_abs_code.ABS_RY;

            // xone inverts the Y axes
            s_YellowVelocityOptions = EvdevAxisOption.Inverted;
            s_GreenVelocityOptions = EvdevAxisOption.Inverted;
        }

        internal new static void Initialize()
        {
            var mappings = new EvdevDeviceMapping()
                .WithKey(s_Start, "start")
                .WithKey(s_Select, "select")
                .WithHat(0, "dpad")
                .WithKey(s_South, "buttonSouth")
                .WithKey(s_East, "buttonEast")
                .WithKey(s_West, "buttonWest")
                .WithKey(s_North, "buttonNorth")
                .WithKey(s_PadFlag, "padFlag")
                .WithKey(s_CymbalFlag, "cymbalFlag")
                .WithKey(s_Kick1, "kick1")
                .WithKey(s_Kick2, "kick2")
                .WithAbs(s_RedVelocity, "redVelocity")
                .WithAbs(s_YellowVelocity, "yellowVelocity")
                .WithAbs(s_BlueVelocity, "blueVelocity")
                .WithAbs(s_GreenVelocity, "greenVelocity");

            // MadCatz Rock Band Drumkit for Xbox 360 (all models)
            // MadCatz Rock Band 3 MIDI Pro Adapter for Xbox 360 (Drums mode)
            EvdevLayoutFinder.RegisterStaticLayout<XpadEvdevFourLaneDrumkit>(
                mappings,
                new EvdevDeviceMatcher()
                    .WithDriver(EvdevDefinitions.DriverXpad)
                    .WithXusbSubtype(XInputDeviceSubType.DrumKit)
            );

            // Santroller devices in XInput mode
            EvdevLayoutFinder.RegisterStaticLayout<XpadEvdevFourLaneDrumkit>(
                mappings,
                SantrollerEvdevLayoutFinder.GetEvdevV1XpadMatcher(XInputDeviceSubType.DrumKit, SantrollerDeviceType.RockBandDrums)
            );
        }

        protected override unsafe FourLanePad ReadPads(StateEvent* stateEvent)
            => ReadPads_Flags(stateEvent);

        protected override unsafe void ReadVelocities(StateEvent* stateEvent, FourLanePad pads, ref TranslatedFourLaneState translated)
            => ReadVelocity_Shared(stateEvent, pads, ref translated);
    }
}
