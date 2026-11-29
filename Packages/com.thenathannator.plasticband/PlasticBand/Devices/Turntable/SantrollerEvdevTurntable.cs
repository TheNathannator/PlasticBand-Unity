#if HIDROGEN_0_6_0_OR_LATER
using HIDrogen.Devices.LowLevel;
using HIDrogen.Imports.Linux;
using PlasticBand.LowLevel;
using UnityEngine.InputSystem.Layouts;
using UnityEngine.InputSystem.LowLevel;

namespace PlasticBand.Devices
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
                .WithKey(input_key_code.BTN_START, "start")
                .WithKey(input_key_code.BTN_SELECT, "select")
                .WithKey(input_key_code_alt.BTN_A, "buttonSouth")
                .WithKey(input_key_code_alt.BTN_B, "buttonEast")
                .WithKey(input_key_code_alt.BTN_X, "buttonWest")
                .WithKey(input_key_code_alt.BTN_Y, "buttonNorth")
                .WithHat(0, "dpad")
                .WithKey(input_key_code.BTN_TR, "leftTableGreen")
                .WithKey(input_key_code.BTN_TL_2, "leftTableRed")
                .WithKey(input_key_code.BTN_TR_2, "leftTableBlue")
                .WithKey(input_key_code.BTN_C, "rightTableGreen")
                .WithKey(input_key_code.BTN_Z, "rightTableRed")
                .WithKey(input_key_code.BTN_TL, "rightTableBlue")
                .WithAbs(input_abs_code.ABS_X, "leftTableVelocity")
                .WithAbs(input_abs_code.ABS_Y, "rightTableVelocity")
                .WithAbs(input_abs_code.ABS_RX, "effectsDial")
                .WithAbs(input_abs_code.ABS_RY, "crossfader");

            EvdevLayoutFinder.RegisterStaticLayout<SantrollerEvdevTurntable>(
                mappings,
                SantrollerLayoutFinder.GetEvdevV1HidMatcher(SantrollerDeviceType.DjHeroTurntable)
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
#endif
