using HIDrogen.Devices.LowLevel;
using HIDrogen.Imports.Linux;
using PlasticBand.Devices;
using PlasticBand.Linux.LowLevel;
using PlasticBand.LowLevel;
using UnityEngine.InputSystem.Layouts;
using UnityEngine.InputSystem.LowLevel;

namespace PlasticBand.Linux.Devices
{
    [InputControlLayout(stateType = typeof(TranslatedFourLaneState), displayName = "Santroller Rock Band Drumkit", hideInUI = true)]
    internal class SantrollerEvdevFourLaneDrumkit : EvdevFourLaneDrumkit<SantrollerEvdevFourLaneDrumkit>
    {
        static SantrollerEvdevFourLaneDrumkit()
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

            s_RedVelocity = input_abs_code.ABS_Y;
            s_YellowVelocity = input_abs_code.ABS_RX;
            s_BlueVelocity = input_abs_code.ABS_RY;
            s_GreenVelocity = input_abs_code.ABS_X;
            s_YellowCymbalVelocity = input_abs_code.ABS_RZ;
            s_BlueCymbalVelocity = input_abs_code.ABS_THROTTLE;
            s_GreenCymbalVelocity = input_abs_code.ABS_Z;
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
                .WithAbs(s_RedVelocity, "redPadVelocity")
                .WithAbs(s_YellowVelocity, "yellowPadVelocity")
                .WithAbs(s_BlueVelocity, "bluePadVelocity")
                .WithAbs(s_GreenVelocity, "greenPadVelocity")
                .WithAbs(s_YellowCymbalVelocity, "yellowCymbalVelocity")
                .WithAbs(s_BlueCymbalVelocity, "blueCymbalVelocity")
                .WithAbs(s_GreenCymbalVelocity, "greenCymbalVelocity");

            EvdevLayoutFinder.RegisterStaticLayout<SantrollerEvdevFourLaneDrumkit>(
                mappings,
                SantrollerEvdevLayoutFinder.GetEvdevV1HidMatcher(SantrollerDeviceType.RockBandDrums)
            );
        }

        protected override unsafe FourLanePad ReadPads(StateEvent* stateEvent)
            => ReadPads_Flags(stateEvent);

        // Santroller V1 kits report each pad and cymbal's velocity separately
        protected override unsafe void ReadVelocities(StateEvent* stateEvent, FourLanePad pads, ref TranslatedFourLaneState translated)
            => ReadVelocity_Individual(stateEvent, pads, ref translated);
    }
}
