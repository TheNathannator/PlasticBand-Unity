using HIDrogen.Devices.LowLevel;
using HIDrogen.Imports.Linux;
using PlasticBand.Devices;
using PlasticBand.Linux.LowLevel;
using PlasticBand.LowLevel;
using UnityEngine.InputSystem.Layouts;
using UnityEngine.InputSystem.LowLevel;

namespace PlasticBand.Linux.Devices
{
    [InputControlLayout(stateType = typeof(TranslatedRockBandGuitarState), displayName = "Santroller V2 Rock Band Guitar", hideInUI = true)]
    internal class SantrollerV2EvdevRockBandGuitar : EvdevRockBandGuitar<SantrollerV2EvdevRockBandGuitar>
    {
        static SantrollerV2EvdevRockBandGuitar()
        {
            s_GreenFret = input_key_code_alt.BTN_A;
            s_RedFret = input_key_code_alt.BTN_B;
            s_YellowFret = input_key_code_alt.BTN_Y;
            s_BlueFret = input_key_code_alt.BTN_X;
            s_OrangeFret = input_key_code.BTN_TL;
            s_SoloFlag = input_key_code.BTN_THUMB_L;

            s_TiltAbs = input_abs_code.ABS_RY;

            s_Whammy = input_abs_code.ABS_RX;
            s_PickupSwitch = input_abs_code.ABS_Z;

            s_WhammyOptions = EvdevAxisOption.Unsigned;
            s_TiltOptions = EvdevAxisOption.Inverted;
        }

        internal new static void Initialize()
        {
            var mappings = new EvdevDeviceMapping()
                .WithKey(s_Start, "start")
                .WithKey(s_Select, "select")
                .WithKey(s_GreenFret, "greenFret")
                .WithKey(s_RedFret, "redFret")
                .WithKey(s_YellowFret, "yellowFret")
                .WithKey(s_BlueFret, "blueFret")
                .WithKey(s_OrangeFret, "orangeFret")
                .WithKey(s_SoloFlag, "solo")
                .WithHat(0, "dpad")
                .WithAbs(s_TiltAbs, "tilt")
                .WithAbs(s_Whammy, "whammy")
                .WithAbs(s_PickupSwitch, "pickupSwitch");

            EvdevLayoutFinder.RegisterStaticLayout<SantrollerV2EvdevRockBandGuitar>(
                mappings,
                SantrollerEvdevLayoutFinder.GetEvdevV2HidMatcher(SantrollerDeviceType.RockBandGuitar)
            );
        }

        protected override unsafe sbyte ReadTilt(StateEvent* stateEvent)
            => ReadTiltAbs(stateEvent);
    }
}
