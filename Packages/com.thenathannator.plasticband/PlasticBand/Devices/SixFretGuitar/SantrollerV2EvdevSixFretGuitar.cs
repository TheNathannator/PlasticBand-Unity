#if HIDROGEN_0_6_0_OR_LATER
using HIDrogen.Devices.LowLevel;
using HIDrogen.Imports.Linux;
using PlasticBand.LowLevel;
using UnityEngine.InputSystem.Layouts;
using UnityEngine.InputSystem.LowLevel;

namespace PlasticBand.Devices
{
    [InputControlLayout(stateType = typeof(TranslatedSixFretState), displayName = "Santroller V2 Guitar Hero Live Guitar", hideInUI = true)]
    internal class SantrollerV2EvdevSixFretGuitar : EvdevSixFretGuitar<SantrollerV2EvdevSixFretGuitar>
    {
        static SantrollerV2EvdevSixFretGuitar()
        {
            s_Select = input_key_code.BTN_SELECT;

            s_Black1 = input_key_code_alt.BTN_A;
            s_Black2 = input_key_code_alt.BTN_B;
            s_Black3 = input_key_code_alt.BTN_Y;
            s_White1 = input_key_code_alt.BTN_X;
            s_White2 = input_key_code.BTN_TL;
            s_White3 = input_key_code.BTN_TR;

            s_Ghtv = input_key_code.BTN_THUMB_L;

            s_Whammy = input_abs_code.ABS_RY;
            s_Tilt = input_abs_code.ABS_RX;
        }

        internal new static void Initialize()
        {
            var mappings = new EvdevDeviceMapping()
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
                .WithAbs(s_Whammy, "whammy")
                .WithAbs(s_Tilt, "tilt");

            EvdevLayoutFinder.RegisterStaticLayout<SantrollerV2EvdevSixFretGuitar>(
                mappings,
                SantrollerLayoutFinder.GetEvdevMatcher(SantrollerDeviceType.LiveGuitar)
            );
        }

        protected override unsafe byte ReadWhammy(StateEvent* stateEvent)
        {
            short rawValue = (short)m_StateHandler.ReadAbs(stateEvent, s_Whammy);
            return XInputDefinitions.GetAxisUnsignedY(rawValue);
        }

        protected override unsafe sbyte ReadTilt(StateEvent* stateEvent)
        {
            short rawValue = (short)m_StateHandler.ReadAbs(stateEvent, s_Tilt);
            return XInputDefinitions.GetAxisX(rawValue);
        }
    }
}
#endif
