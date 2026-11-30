#if HIDROGEN_0_6_0_OR_LATER
using HIDrogen.Devices.LowLevel;
using HIDrogen.Imports.Linux;
using UnityEngine.InputSystem.Layouts;
using UnityEngine.InputSystem.LowLevel;

namespace PlasticBand.Devices
{
    // This requires a fixed hid-sony release that hasn't been mainlined yet, just putting it here for reference
    [InputControlLayout(stateType = typeof(TranslatedTurntableState), displayName = "DJ Hero Turntable for PS3", hideInUI = true)]
    internal class PS3EvdevTurntable : EvdevTurntable<PS3EvdevTurntable>
    {
        static PS3EvdevTurntable()
        {
            s_SouthButton = input_key_code_alt.BTN_A;
            s_EastButton = input_key_code_alt.BTN_B;
            s_WestButton = input_key_code_alt.BTN_Y;
            s_NorthButton = input_key_code_alt.BTN_X;

            s_LeftGreen = input_key_code.BTN_TRIGGER_HAPPY_1;
            s_LeftRed = input_key_code.BTN_TRIGGER_HAPPY_2;
            s_LeftBlue = input_key_code.BTN_TRIGGER_HAPPY_3;
            s_RightGreen = input_key_code.BTN_TRIGGER_HAPPY_4;
            s_RightRed = input_key_code.BTN_TRIGGER_HAPPY_5;
            s_RightBlue = input_key_code.BTN_TRIGGER_HAPPY_6;

            s_LeftVelocity = input_abs_code.ABS_X;
            s_RightVelocity = input_abs_code.ABS_Y;
            s_Crossfader = input_abs_code.ABS_RX;
            s_EffectsDial = input_abs_code.ABS_RY;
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

            // Activision DJ Hero turntable for PS3
            EvdevLayoutFinder.RegisterStaticLayout<PS3EvdevTurntable>(
                mappings,
                new EvdevDeviceMatcher()
                    .WithDriver(EvdevDefinitions.DriverSony)
                    .WithHardwareIds(0x12BA, 0x0140)
            );
        }

        // 8-bit, centered on 0x80
        protected override unsafe void ReadTableVelocity(
            StateEvent* stateEvent,
            out sbyte leftVelocity,
            out sbyte rightVelocity
        )
        {
            leftVelocity = (sbyte)(m_StateHandler.ReadAbs(stateEvent, s_LeftVelocity) - 0x80);
            rightVelocity = (sbyte)(m_StateHandler.ReadAbs(stateEvent, s_RightVelocity) - 0x80);
        }

        // 10-bit
        protected override unsafe sbyte ReadCrossfader(StateEvent* stateEvent)
        {
            return (sbyte)((m_StateHandler.ReadAbs(stateEvent, s_Crossfader) >> 2) - 0x80);
        }

        protected override unsafe ushort ReadEffectsDial(StateEvent* stateEvent)
        {
            return (ushort)(m_StateHandler.ReadAbs(stateEvent, s_EffectsDial) << 6);
        }
    }
}
#endif
