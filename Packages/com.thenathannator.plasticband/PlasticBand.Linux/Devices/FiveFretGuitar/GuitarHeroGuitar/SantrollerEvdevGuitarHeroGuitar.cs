using HIDrogen.Devices.LowLevel;
using HIDrogen.Imports.Linux;
using PlasticBand.Devices;
using PlasticBand.Linux.LowLevel;
using PlasticBand.LowLevel;
using UnityEngine.InputSystem.Layouts;
using UnityEngine.InputSystem.LowLevel;

namespace PlasticBand.Linux.Devices
{
    [InputControlLayout(stateType = typeof(TranslatedGuitarHeroGuitarState), displayName = "Santroller Guitar Hero Guitar", hideInUI = true)]
    internal class SantrollerEvdevGuitarHeroGuitar : EvdevGuitarHeroGuitar<SantrollerEvdevGuitarHeroGuitar>
    {
        static SantrollerEvdevGuitarHeroGuitar()
        {
            s_GreenFret = input_key_code_alt.BTN_A;
            s_RedFret = input_key_code_alt.BTN_B;
            s_YellowFret = input_key_code_alt.BTN_Y;
            s_BlueFret = input_key_code_alt.BTN_X;
            s_OrangeFret = input_key_code.BTN_TL;
            s_SpPedal = input_key_code.BTN_TR;

            s_Whammy = input_abs_code.ABS_X;
            s_Tilt = input_abs_code.ABS_RX;
            s_TouchFrets = input_abs_code.ABS_Y;
        }

        internal new static void Initialize()
        {
            var mappings = new EvdevDeviceMapping()
                .WithKey(s_Start, "start")
                .WithKey(s_Select, "select")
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

            EvdevLayoutFinder.RegisterStaticLayout<SantrollerEvdevGuitarHeroGuitar>(
                mappings,
                SantrollerEvdevLayoutFinder.GetEvdevV1HidMatcher(SantrollerDeviceType.GuitarHeroGuitar)
            );
        }

        protected override unsafe byte ReadWhammy(StateEvent* stateEvent)
        {
            return (byte)m_StateHandler.ReadAbs(stateEvent, s_Whammy);
        }

        protected override unsafe sbyte ReadTilt(StateEvent* stateEvent)
        {
            return (sbyte)(m_StateHandler.ReadAbs(stateEvent, s_Tilt) - 0x80);
        }

        protected override unsafe FiveFret ReadTouchFrets(StateEvent* stateEvent)
        {
            byte rawValue = (byte)m_StateHandler.ReadAbs(stateEvent, s_TouchFrets);
            return TranslatingGuitarHeroGuitar.s_Gh5TouchFrets[rawValue];
        }
    }
}
