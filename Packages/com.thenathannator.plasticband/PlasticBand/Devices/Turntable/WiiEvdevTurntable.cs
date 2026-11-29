#if HIDROGEN_0_6_0_OR_LATER
using HIDrogen.Devices.LowLevel;
using HIDrogen.Imports.Linux;
using UnityEngine.InputSystem.Layouts;
using UnityEngine.InputSystem.LowLevel;

namespace PlasticBand.Devices
{
    [InputControlLayout(stateType = typeof(TranslatedTurntableState), displayName = "DJ Hero Turntable for Wii", hideInUI = true)]
    internal class WiiEvdevTurntable : EvdevTurntable<WiiEvdevTurntable>
    {
        static WiiEvdevTurntable()
        {
            s_SouthButton = default; // No face buttons
            s_EastButton = default;
            s_WestButton = default;
            s_NorthButton = input_key_code.BTN_7; // Euphoria

            s_LeftGreen = input_key_code.BTN_4;
            s_LeftRed = input_key_code.BTN_5;
            s_LeftBlue = input_key_code.BTN_6;
            s_RightGreen = input_key_code.BTN_1;
            s_RightRed = input_key_code.BTN_2;
            s_RightBlue = input_key_code.BTN_3;

            s_LeftVelocity = input_abs_code.ABS_HAT1X;
            s_RightVelocity = input_abs_code.ABS_HAT0X;
            s_Crossfader = input_abs_code.ABS_HAT2X;
            s_EffectsDial = input_abs_code.ABS_HAT3X;
        }

        internal new static void Initialize()
        {
            var mappings = new EvdevDeviceMapping()
                .WithKey(input_key_code.BTN_START, "start")
                .WithKey(input_key_code.BTN_SELECT, "select")
                .WithKey(s_NorthButton, "buttonNorth")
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

            // All Wii Remote extensions share the Wii Remote's IDs, so they're told apart by hid-wiimote's device name

            // Nintendo Wii Remote
            EvdevLayoutFinder.RegisterStaticLayout<WiiEvdevTurntable>(
                mappings,
                new EvdevDeviceMatcher()
                    .WithHardwareIds(0x057E, 0x0306)
                    .WithProduct("Nintendo Wii Remote Turntable")
            );

            // Nintendo Wii Remote (Wii MotionPlus Inside)
            EvdevLayoutFinder.RegisterStaticLayout<WiiEvdevTurntable>(
                mappings,
                new EvdevDeviceMatcher()
                    .WithHardwareIds(0x057E, 0x0330)
                    .WithProduct("Nintendo Wii Remote Turntable")
            );
        }

        // The ABS_HAT axes are the turntable's own fields, not a d-pad
        protected override unsafe EvdevHatValue ReadDpad(StateEvent* stateEvent) => EvdevHatValue.None;

        // 6-bit two's complement, scaled up to 8 bits
        protected override unsafe void ReadTableVelocity(
            StateEvent* stateEvent,
            out sbyte leftVelocity,
            out sbyte rightVelocity
        )
        {
            leftVelocity = (sbyte)(m_StateHandler.ReadAbs(stateEvent, s_LeftVelocity) * 4);
            rightVelocity = (sbyte)(m_StateHandler.ReadAbs(stateEvent, s_RightVelocity) * 4);
        }

        // 4-bit (reported shifted up one bit), scaled up to 8 bits and centred on 0
        protected override unsafe sbyte ReadCrossfader(StateEvent* stateEvent)
        {
            int rawValue = m_StateHandler.ReadAbs(stateEvent, s_Crossfader);
            return (sbyte)((rawValue << 3) - 0x80);
        }

        // 3-bit, scaled up to 16 bits; wraps like the full dial does
        protected override unsafe ushort ReadEffectsDial(StateEvent* stateEvent)
        {
            int rawValue = m_StateHandler.ReadAbs(stateEvent, s_EffectsDial);
            return (ushort)((rawValue & 0x07) << 13);
        }
    }
}
#endif
