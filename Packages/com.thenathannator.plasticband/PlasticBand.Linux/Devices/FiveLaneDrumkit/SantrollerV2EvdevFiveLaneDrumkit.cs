using HIDrogen.Devices.LowLevel;
using HIDrogen.Imports.Linux;
using PlasticBand.Devices;
using PlasticBand.Linux.LowLevel;
using PlasticBand.LowLevel;
using UnityEngine.InputSystem.Layouts;
using UnityEngine.InputSystem.LowLevel;

namespace PlasticBand.Linux.Devices
{
    [InputControlLayout(stateType = typeof(TranslatedFiveLaneState), displayName = "Santroller V2 Guitar Hero Drumkit", hideInUI = true)]
    internal class SantrollerV2EvdevFiveLaneDrumkit : EvdevFiveLaneDrumkit<SantrollerV2EvdevFiveLaneDrumkit>
    {
        static SantrollerV2EvdevFiveLaneDrumkit()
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
        }

        internal new static void Initialize()
        {
            var mappings = new EvdevDeviceMapping()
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

            EvdevLayoutFinder.RegisterStaticLayout<SantrollerV2EvdevFiveLaneDrumkit>(
                mappings,
                SantrollerEvdevLayoutFinder.GetEvdevV2HidMatcher(SantrollerDeviceType.GuitarHeroDrums)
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
