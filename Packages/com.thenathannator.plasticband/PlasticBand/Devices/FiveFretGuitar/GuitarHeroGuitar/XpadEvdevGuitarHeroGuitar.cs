#if HIDROGEN_0_6_0_OR_LATER
using HIDrogen.Devices.LowLevel;
using HIDrogen.Imports.Linux;
using PlasticBand.LowLevel;
using UnityEngine.InputSystem.Layouts;
using UnityEngine.InputSystem.LowLevel;

namespace PlasticBand.Devices
{
    [InputControlLayout(stateType = typeof(TranslatedGuitarHeroGuitarState), displayName = "Guitar Hero Guitar for Xbox 360", hideInUI = true)]
    internal class XpadEvdevGuitarHeroGuitar : EvdevGuitarHeroGuitar<XpadEvdevGuitarHeroGuitar>
    {
        static XpadEvdevGuitarHeroGuitar()
        {
            s_GreenFret = input_key_code_alt.BTN_A;
            s_RedFret = input_key_code_alt.BTN_B;
            s_YellowFret = input_key_code_alt.BTN_Y;
            s_BlueFret = input_key_code_alt.BTN_X;
            s_OrangeFret = input_key_code.BTN_TL;
            s_SpPedal = input_key_code.BTN_TR;

            s_Whammy = input_abs_code.ABS_RX;
            s_Tilt = input_abs_code.ABS_RY;
            s_TouchFrets = input_abs_code.ABS_X;

            s_WhammyOptions = EvdevAxisOption.Unsigned;
            s_TiltOptions = EvdevAxisOption.None;
        }

        internal new static void Initialize()
        {
            var mappings = new EvdevDeviceMapping()
                .WithKey(input_key_code.BTN_START, "start")
                .WithKey(input_key_code.BTN_SELECT, "select")
                .WithKey(s_GreenFret, "greenFret")
                .WithKey(s_RedFret, "redFret")
                .WithKey(s_YellowFret, "yellowFret")
                .WithKey(s_BlueFret, "blueFret")
                .WithKey(s_OrangeFret, "orangeFret")
                .WithKey(s_SpPedal, "spPedal")
                .WithHat(0, "dpad")
                .WithAbs(s_Whammy, "whammy")
                .WithAbs(s_Tilt, "tilt")
                .WithAbs(s_TouchFrets, "touchFrets");

            // RedOctane Guitar Hero Guitar for Xbox 360 (all models)
            EvdevLayoutFinder.RegisterStaticLayout<XpadEvdevGuitarHeroGuitar>(
                mappings,
                new EvdevDeviceMatcher()
                    .WithDriver(EvdevDefinitions.DriverXpad)
                    .WithXusbSubtype(XInputDeviceSubType.GuitarAlternate)
            );

            // RedOctane Guitar Hero 5 and Band Hero Guitar for Xbox 360
            // Needs special handling for its slider bar
            EvdevLayoutFinder.RegisterStaticLayout<XpadEvdevGuitarHeroGuitar_GH5>(
                mappings,
                new EvdevDeviceMatcher()
                    .WithDriver(EvdevDefinitions.DriverXpad)
                    .WithXusbSubtype(XInputDeviceSubType.GuitarAlternate)
                    .WithHardwareIds(0x1430, 0x0705)
            );

            // Santroller devices in XInput mode
            EvdevLayoutFinder.RegisterStaticLayout<XpadEvdevGuitarHeroGuitar_GH5>(
                mappings,
                SantrollerLayoutFinder.GetEvdevXpadMatcher(XInputDeviceSubType.GuitarAlternate, SantrollerDeviceType.GuitarHeroGuitar)
            );
            EvdevLayoutFinder.RegisterStaticLayout<XpadEvdevGuitarHeroGuitar_GH5>(
                mappings,
                SantrollerLayoutFinder.GetEvdevV2XpadMatcher(XInputDeviceSubType.GuitarAlternate)
            );
        }

        protected override unsafe FiveFret ReadTouchFrets(StateEvent* stateEvent)
        {
            byte rawTouchBar = (byte)((m_StateHandler.ReadAbs(stateEvent, s_TouchFrets) >> 8) ^ 0x80);
            return TranslatingGuitarHeroGuitar.s_WtTouchFrets[(rawTouchBar & 0xF0) >> 4];
        }
    }

    [InputControlLayout(stateType = typeof(TranslatedGuitarHeroGuitarState), hideInUI = true)]
    internal class XpadEvdevGuitarHeroGuitar_GH5 : XpadEvdevGuitarHeroGuitar
    {
        protected override unsafe FiveFret ReadTouchFrets(StateEvent* stateEvent)
        {
            int touchBar = m_StateHandler.ReadAbs(stateEvent, s_TouchFrets);
            return TranslatingGuitarHeroGuitar.s_Gh5TouchFrets[(byte)(touchBar ^ 0x80)];
        }
    }
}
#endif
