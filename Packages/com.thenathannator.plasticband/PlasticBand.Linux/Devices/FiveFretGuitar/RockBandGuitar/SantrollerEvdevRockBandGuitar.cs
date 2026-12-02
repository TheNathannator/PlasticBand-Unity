using HIDrogen.Devices.LowLevel;
using HIDrogen.Imports.Linux;
using PlasticBand.Devices;
using PlasticBand.Linux.LowLevel;
using PlasticBand.LowLevel;
using UnityEngine.InputSystem.Layouts;
using UnityEngine.InputSystem.LowLevel;

namespace PlasticBand.Linux.Devices
{
    [InputControlLayout(stateType = typeof(TranslatedRockBandGuitarState), displayName = "Santroller Rock Band Guitar", hideInUI = true)]
    internal class SantrollerEvdevRockBandGuitar : EvdevRockBandGuitar<SantrollerEvdevRockBandGuitar>
    {
        static SantrollerEvdevRockBandGuitar()
        {
            s_GreenFret = input_key_code_alt.BTN_A;
            s_RedFret = input_key_code_alt.BTN_B;
            s_YellowFret = input_key_code_alt.BTN_Y;
            s_BlueFret = input_key_code_alt.BTN_X;
            s_OrangeFret = input_key_code.BTN_TL;

            s_SoloGreen = input_key_code.BTN_TR;
            s_SoloRed = input_key_code.BTN_TL_2;
            s_SoloYellow = input_key_code.BTN_TR_2;
            s_SoloBlue = input_key_code.BTN_C;
            s_SoloOrange = input_key_code.BTN_Z;

            s_TiltAbs = input_abs_code.ABS_RX;

            s_Whammy = input_abs_code.ABS_X;
            s_PickupSwitch = input_abs_code.ABS_Y;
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
                .WithKey(s_SoloGreen, "soloGreen")
                .WithKey(s_SoloRed, "soloRed")
                .WithKey(s_SoloYellow, "soloYellow")
                .WithKey(s_SoloBlue, "soloBlue")
                .WithKey(s_SoloOrange, "soloOrange")
                .WithHat(0, "dpad")
                .WithAbs(s_TiltAbs, "tilt")
                .WithAbs(s_Whammy, "whammy")
                .WithAbs(s_PickupSwitch, "pickupSwitch");

            EvdevLayoutFinder.RegisterStaticLayout<SantrollerEvdevRockBandGuitar>(
                mappings,
                SantrollerEvdevLayoutFinder.GetEvdevV1HidMatcher(SantrollerDeviceType.RockBandGuitar)
            );
        }

        // The solo frets are their own buttons rather than a solo flag
        protected override unsafe FiveFret ReadSoloFrets(StateEvent* stateEvent)
            => ReadIndividualSoloFrets(stateEvent);

        protected override unsafe byte ReadWhammy(StateEvent* stateEvent)
            => (byte)m_StateHandler.ReadAbs(stateEvent, s_Whammy);

        protected override unsafe sbyte ReadTilt(StateEvent* stateEvent)
            => (sbyte)(m_StateHandler.ReadAbs(stateEvent, s_TiltAbs) ^ 0x80);
    }
}
