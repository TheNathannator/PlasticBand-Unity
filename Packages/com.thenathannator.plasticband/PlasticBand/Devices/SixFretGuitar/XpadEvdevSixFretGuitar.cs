#if HIDROGEN_0_6_0_OR_LATER
using HIDrogen.Devices.LowLevel;
using HIDrogen.Imports.Linux;
using PlasticBand.LowLevel;
using UnityEngine.InputSystem.Layouts;
using UnityEngine.InputSystem.LowLevel;

namespace PlasticBand.Devices
{
    [InputControlLayout(stateType = typeof(TranslatedSixFretState), displayName = "Guitar Hero Live Guitar for Xbox 360", hideInUI = true)]
    internal class XpadEvdevSixFretGuitar : EvdevSixFretGuitar<XpadEvdevSixFretGuitar>
    {
        static XpadEvdevSixFretGuitar()
        {
            s_Select = input_key_code.BTN_SELECT;

            s_Black1 = input_key_code_alt.BTN_A;
            s_Black2 = input_key_code_alt.BTN_B;
            s_Black3 = input_key_code_alt.BTN_Y;
            s_White1 = input_key_code_alt.BTN_X;
            s_White2 = input_key_code.BTN_TL;
            s_White3 = input_key_code.BTN_TR;

            s_Ghtv = input_key_code.BTN_THUMB_L;

            s_StrumBar = input_abs_code.ABS_Y;
            s_Whammy = input_abs_code.ABS_RY;
            s_Tilt = input_abs_code.ABS_RX;
        }

        internal new static void Initialize()
        {
            var xpadMappings = new EvdevDeviceMapping()
                .WithKey(input_key_code.BTN_START, "start")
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

            // Activision Guitar Hero Live dongle for Xbox 360
            EvdevLayoutFinder.RegisterStaticLayout<XpadEvdevSixFretGuitar>(
                xpadMappings,
                new EvdevDeviceMatcher()
                    .WithDriver(EvdevDefinitions.DriverXpad)
                    .WithXusbSubtype(XInputDeviceSubType.GuitarAlternate)
                    .WithHardwareIds(0x1430, 0x070B)
            );

            // Santroller V1 devices in XInput mode
            EvdevLayoutFinder.RegisterStaticLayout<XpadEvdevSixFretGuitar>(
                xpadMappings,
                SantrollerLayoutFinder.GetEvdevXpadMatcher(XInputDeviceSubType.GuitarAlternate, SantrollerDeviceType.LiveGuitar)
            );
        }

        protected override unsafe void ReadStrum(StateEvent* stateEvent, out bool strumUp, out bool strumDown)
        {
            short strumBar = (short)~m_StateHandler.ReadAbs(stateEvent, s_StrumBar);
            strumUp = strumBar > 0;
            strumDown = strumBar < 0;
        }

        protected override unsafe byte ReadWhammy(StateEvent* stateEvent)
        {
            int rawValue = (short)~m_StateHandler.ReadAbs(stateEvent, s_Whammy);
            return (byte)((short)~rawValue >> 7);
        }

        protected override unsafe sbyte ReadTilt(StateEvent* stateEvent)
        {
            short rawValue = (short)m_StateHandler.ReadAbs(stateEvent, s_Tilt);
            return XInputDefinitions.GetAxisX(rawValue);
        }
    }
}
#endif
