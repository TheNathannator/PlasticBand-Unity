using HIDrogen.Devices.LowLevel;
using HIDrogen.Imports.Linux;
using PlasticBand.Devices;
using PlasticBand.Linux.LowLevel;
using PlasticBand.LowLevel;
using UnityEngine.InputSystem.Layouts;
using UnityEngine.InputSystem.LowLevel;

namespace PlasticBand.Linux.Devices
{
    [InputControlLayout(stateType = typeof(TranslatedTurntableState), displayName = "Santroller DJ Hero Turntable", hideInUI = true)]
    internal class SantrollerEvdevTurntable : EvdevTurntable<SantrollerEvdevTurntable>
    {
        static SantrollerEvdevTurntable()
        {
            s_SouthButton = input_key_code_alt.BTN_A;
            s_EastButton = input_key_code_alt.BTN_B;
            s_WestButton = input_key_code_alt.BTN_X;
            s_NorthButton = input_key_code_alt.BTN_Y;

            s_LeftGreen = input_key_code.BTN_TR;
            s_LeftRed = input_key_code.BTN_TL_2;
            s_LeftBlue = input_key_code.BTN_TR_2;
            s_RightGreen = input_key_code.BTN_C;
            s_RightRed = input_key_code.BTN_Z;
            s_RightBlue = input_key_code.BTN_TL;

            s_LeftVelocity = input_abs_code.ABS_X;
            s_RightVelocity = input_abs_code.ABS_Y;
            s_Crossfader = input_abs_code.ABS_RY;
            s_EffectsDial = input_abs_code.ABS_RX;
        }

        internal new static void Initialize()
        {
            var mappings = new EvdevDeviceMapping()
                .WithKey(s_Start, "start")
                .WithKey(s_Select, "select")
                .WithKey(s_SouthButton, "buttonSouth")
                .WithKey(s_EastButton, "buttonEast")
                .WithKey(s_WestButton, "buttonWest")
                .WithKey(s_NorthButton, "buttonNorth")
                .WithHat(0, "dpad")
                .WithKey(s_LeftGreen, "leftTableGreen")
                .WithKey(s_LeftRed, "leftTableRed")
                .WithKey(s_LeftBlue, "leftTableBlue")
                .WithKey(s_RightGreen, "rightTableGreen")
                .WithKey(s_RightRed, "rightTableRed")
                .WithKey(s_RightBlue, "rightTableBlue")
                .WithAbs(s_LeftVelocity, "leftTableVelocity")
                .WithAbs(s_RightVelocity, "rightTableVelocity")
                .WithAbs(s_Crossfader, "crossfader")
                .WithAbs(s_EffectsDial, "effectsDial");

            EvdevLayoutFinder.RegisterStaticLayout<SantrollerEvdevTurntable>(
                mappings,
                SantrollerEvdevLayoutFinder.GetEvdevV1HidMatcher(SantrollerDeviceType.DjHeroTurntable)
            );
        }

        protected override unsafe void ReadTableVelocity(
            StateEvent* stateEvent,
            out sbyte leftVelocity,
            out sbyte rightVelocity
        )
        {
            leftVelocity = (sbyte)(m_StateHandler.ReadAbs(stateEvent, s_LeftVelocity) - 0x80);
            rightVelocity = (sbyte)(m_StateHandler.ReadAbs(stateEvent, s_RightVelocity) - 0x80);
        }

        protected override unsafe sbyte ReadCrossfader(StateEvent* stateEvent)
        {
            return (sbyte)(m_StateHandler.ReadAbs(stateEvent, s_Crossfader) - 0x80);
        }

        protected override unsafe ushort ReadEffectsDial(StateEvent* stateEvent)
        {
            return (ushort)((m_StateHandler.ReadAbs(stateEvent, s_EffectsDial) & 0xFF) << 8);
        }
    }
}
