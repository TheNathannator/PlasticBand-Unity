using HIDrogen.Devices.LowLevel;
using HIDrogen.Imports.Linux;
using PlasticBand.Devices;
using PlasticBand.Linux.LowLevel;
using PlasticBand.LowLevel;
using UnityEngine.InputSystem.Layouts;
using UnityEngine.InputSystem.LowLevel;

namespace PlasticBand.Linux.Devices
{
    [InputControlLayout(stateType = typeof(TranslatedFiveLaneState), displayName = "Santroller Guitar Hero Drumkit", hideInUI = true)]
    internal class SantrollerEvdevFiveLaneDrumkit : EvdevFiveLaneDrumkit<SantrollerEvdevFiveLaneDrumkit>
    {
        static SantrollerEvdevFiveLaneDrumkit()
        {
            s_RedPad = input_key_code_alt.BTN_B;
            s_YellowCymbal = input_key_code_alt.BTN_Y;
            s_BluePad = input_key_code_alt.BTN_X;
            s_OrangeCymbal = input_key_code.BTN_TL;
            s_GreenPad = input_key_code_alt.BTN_A;
            s_Kick = input_key_code.BTN_TR;

            s_RedPadVelocity = input_abs_code.ABS_Y;
            s_YellowCymbalVelocity = input_abs_code.ABS_RX;
            s_BluePadVelocity = input_abs_code.ABS_RY;
            s_OrangeCymbalVelocity = input_abs_code.ABS_Z;
            s_GreenPadVelocity = input_abs_code.ABS_X;
            s_KickVelocity = input_abs_code.ABS_RZ;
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
                .WithAbs(s_RedPadVelocity, "redPadVelocity")
                .WithAbs(s_YellowCymbalVelocity, "yellowCymbalVelocity")
                .WithAbs(s_BluePadVelocity, "bluePadVelocity")
                .WithAbs(s_OrangeCymbalVelocity, "orangeCymbalVelocity")
                .WithAbs(s_GreenPadVelocity, "greenPadVelocity")
                .WithAbs(s_KickVelocity, "kickVelocity");

            EvdevLayoutFinder.RegisterStaticLayout<SantrollerEvdevFiveLaneDrumkit>(
                mappings,
                SantrollerEvdevLayoutFinder.GetEvdevV1HidMatcher(SantrollerDeviceType.GuitarHeroDrums)
            );
        }

        protected override unsafe void ReadVelocities(
            StateEvent* stateEvent,
            out UInt7 red, out UInt7 yellow, out UInt7 blue,
            out UInt7 orange, out UInt7 green, out UInt7 kick
        )
        {
            // Santroller 1 had full 8-bit velocity axes, so scale them down
            red = UInt7.Clamped(m_StateHandler.ReadAbs(stateEvent, s_RedPadVelocity) >> 1);
            yellow = UInt7.Clamped(m_StateHandler.ReadAbs(stateEvent, s_YellowCymbalVelocity) >> 1);
            blue = UInt7.Clamped(m_StateHandler.ReadAbs(stateEvent, s_BluePadVelocity) >> 1);
            orange = UInt7.Clamped(m_StateHandler.ReadAbs(stateEvent, s_OrangeCymbalVelocity) >> 1);
            green = UInt7.Clamped(m_StateHandler.ReadAbs(stateEvent, s_GreenPadVelocity) >> 1);
            kick = UInt7.Clamped(m_StateHandler.ReadAbs(stateEvent, s_KickVelocity) >> 1);
        }
    }
}
