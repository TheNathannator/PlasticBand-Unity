#if HIDROGEN_0_6_0_OR_LATER
using System;
using HIDrogen.Devices.LowLevel;
using HIDrogen.Imports.Linux;
using UnityEngine.InputSystem.Layouts;
using UnityEngine.InputSystem.LowLevel;

namespace PlasticBand.Devices
{
    [InputControlLayout(stateType = typeof(TranslatedSixFretState), displayName = "Guitar Hero Live Guitar for PS3/Wii U", hideInUI = true)]
    internal class PS3EvdevSixFretGuitar_Sony : EvdevSixFretGuitar<PS3EvdevSixFretGuitar_Sony>
    {
        static PS3EvdevSixFretGuitar_Sony()
        {
            s_Select = input_key_code.BTN_SELECT;

            s_Black1 = input_key_code.BTN_SOUTH;
            s_Black2 = input_key_code.BTN_EAST;
            s_Black3 = input_key_code.BTN_NORTH;
            s_White1 = input_key_code.BTN_WEST;
            s_White2 = input_key_code.BTN_TL;
            s_White3 = input_key_code.BTN_TR;

            s_Ghtv = input_key_code.BTN_THUMB_L;

            s_StrumBar = input_abs_code.ABS_Y;
            s_Whammy = input_abs_code.ABS_RZ;
            s_Tilt = input_abs_code.ABS_RY;
        }

        internal new static void Initialize()
        {
            var mappings = new EvdevDeviceMapping()
                .WithKey(s_Start, "start")
                .WithKey(s_Select, "select")
                .WithKey(s_Black1, "black1")
                .WithKey(s_Black2, "black2")
                .WithKey(s_Black3, "black3")
                .WithKey(s_White1, "white1")
                .WithKey(s_White2, "white2")
                .WithKey(s_White3, "white3")
                .WithKey(s_Ghtv, "ghtvButton")
                .WithHat(0, "dpad")
                .WithAbs(s_StrumBar, "strumBar")
                .WithAbs(s_Whammy, "whammy")
                .WithAbs(s_Tilt, "tilt");

            // Activision Guitar Hero Live dongle for PS3/Wii U
            EvdevLayoutFinder.RegisterStaticLayout<PS3EvdevSixFretGuitar_Sony>(
                mappings,
                new EvdevDeviceMatcher()
                    .WithDriver(EvdevDefinitions.DriverSony)
                    .WithHardwareIds(0x12BA, 0x074B)
            );
        }

        protected override unsafe void ReadStrum(StateEvent* stateEvent, out bool strumUp, out bool strumDown)
        {
            int strumBar = m_StateHandler.ReadAbs(stateEvent, s_StrumBar);
            strumUp = strumBar < 0x80;
            strumDown = strumBar > 0x80;
        }

        // Rests at the center of its axis, with only the upper half being used
        protected override unsafe byte ReadWhammy(StateEvent* stateEvent)
        {
            int rawValue = m_StateHandler.ReadAbs(stateEvent, s_Whammy);
            return (byte)((rawValue - 0x80) * 2);
        }

        // In the 10-bit accelerometer field, but an 8-bit value centered at 0x80
        protected override unsafe sbyte ReadTilt(StateEvent* stateEvent)
        {
            int rawValue = m_StateHandler.ReadAbs(stateEvent, s_Tilt);
            return (sbyte)(Math.Min(rawValue & 0x3FF, 0xFF) - 0x80);
        }
    }

    [InputControlLayout(stateType = typeof(TranslatedSixFretState), displayName = "Guitar Hero Live Guitar for PS3/Wii U", hideInUI = true)]
    internal class PS3EvdevSixFretGuitar_Generic : EvdevSixFretGuitar<PS3EvdevSixFretGuitar_Generic>
    {
        static PS3EvdevSixFretGuitar_Generic()
        {
            s_Start = input_key_code.BTN_TR_2;
            s_Select = input_key_code.BTN_TL_2;

            s_Black1 = input_key_code.BTN_EAST;
            s_Black2 = input_key_code.BTN_C;
            s_Black3 = input_key_code.BTN_NORTH;
            s_White1 = input_key_code.BTN_SOUTH;
            s_White2 = input_key_code.BTN_WEST;
            s_White3 = input_key_code.BTN_Z;

            s_Ghtv = input_key_code.BTN_SELECT;

            s_StrumBar = input_abs_code.ABS_Y;
            s_Whammy = input_abs_code.ABS_RZ;
            s_Tilt = default;
        }

        internal new static void Initialize()
        {
            var mappings = new EvdevDeviceMapping()
                .WithKey(s_Start, "start")
                .WithKey(s_Select, "select")
                .WithKey(s_Black1, "black1")
                .WithKey(s_Black2, "black2")
                .WithKey(s_Black3, "black3")
                .WithKey(s_White1, "white1")
                .WithKey(s_White2, "white2")
                .WithKey(s_White3, "white3")
                .WithKey(s_Ghtv, "ghtvButton")
                .WithHat(0, "dpad")
                .WithAbs(s_StrumBar, "strumBar")
                .WithAbs(s_Whammy, "whammy");

            // Activision Guitar Hero Live dongle for PS3/Wii U
            EvdevLayoutFinder.RegisterStaticLayout<PS3EvdevSixFretGuitar_Generic>(
                mappings,
                new EvdevDeviceMatcher()
                    .WithDriver(EvdevDefinitions.DriverHidGeneric)
                    .WithHardwareIds(0x12BA, 0x074B)
            );
        }

        protected override unsafe void ReadStrum(StateEvent* stateEvent, out bool strumUp, out bool strumDown)
        {
            int strumBar = m_StateHandler.ReadAbs(stateEvent, s_StrumBar);
            strumUp = strumBar < 0x80;
            strumDown = strumBar > 0x80;
        }

        // Rests at the center of its axis, with only the upper half being used
        protected override unsafe byte ReadWhammy(StateEvent* stateEvent)
        {
            int rawValue = m_StateHandler.ReadAbs(stateEvent, s_Whammy);
            return (byte)((rawValue - 0x80) * 2);
        }

        // Tilt is in a vendor-defined value
        protected override unsafe sbyte ReadTilt(StateEvent* stateEvent) => 0;
    }
}
#endif
