#if HIDROGEN_0_6_0_OR_LATER
using HIDrogen.Devices.LowLevel;
using HIDrogen.Imports.Linux;
using UnityEngine.InputSystem.Layouts;
using UnityEngine.InputSystem.LowLevel;

namespace PlasticBand.Devices
{
    [InputControlLayout(stateType = typeof(TranslatedRockBandGuitarState), displayName = "Rock Band Guitar for Xbox One", hideInUI = true)]
    internal class XoneEvdevRockBandGuitar : EvdevRockBandGuitar<XoneEvdevRockBandGuitar>
    {
        static XoneEvdevRockBandGuitar()
        {
            s_GreenFret = input_key_code.BTN_TRIGGER_HAPPY_1;
            s_RedFret = input_key_code.BTN_TRIGGER_HAPPY_2;
            s_YellowFret = input_key_code.BTN_TRIGGER_HAPPY_3;
            s_BlueFret = input_key_code.BTN_TRIGGER_HAPPY_4;
            s_OrangeFret = input_key_code.BTN_TRIGGER_HAPPY_5;

            s_SoloGreen = input_key_code.BTN_TRIGGER_HAPPY_6;
            s_SoloRed = input_key_code.BTN_TRIGGER_HAPPY_7;
            s_SoloYellow = input_key_code.BTN_TRIGGER_HAPPY_8;
            s_SoloBlue = input_key_code.BTN_TRIGGER_HAPPY_9;
            s_SoloOrange = input_key_code.BTN_TRIGGER_HAPPY_10;

            s_TiltAbs = input_abs_code.ABS_Z;

            s_Whammy = input_abs_code.ABS_Y;
            s_PickupSwitch = input_abs_code.ABS_X;
        }

        internal new static void Initialize()
        {
            var jaguarMappings = new EvdevDeviceMapping()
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
                .WithAbs(s_Whammy, "whammy");

            // The Stratocaster additionally has its pickup switch exposed
            var stratocasterMappings = jaguarMappings.Clone()
                .WithAbs(s_PickupSwitch, "pickupSwitch");

            // MadCatz Stratocaster for Xbox One
            EvdevLayoutFinder.RegisterStaticLayout<XoneEvdevRockBandGuitar>(
                stratocasterMappings,
                new EvdevDeviceMatcher()
                    .WithDriver(EvdevDefinitions.DriverXoneMadCatzStratocaster)
            );

            // PDP Jaguar for Xbox One
            EvdevLayoutFinder.RegisterStaticLayout<XoneEvdevRockBandGuitar>(
                jaguarMappings,
                new EvdevDeviceMatcher()
                    .WithDriver(EvdevDefinitions.DriverXonePdpJaguar)
            );
        }

        // The solo frets are their own buttons rather than a solo flag
        protected override unsafe FiveFret ReadSoloFrets(StateEvent* stateEvent)
            => ReadIndividualSoloFrets(stateEvent);

        protected override unsafe byte ReadWhammy(StateEvent* stateEvent)
            => (byte)m_StateHandler.ReadAbs(stateEvent, s_Whammy);

        protected override unsafe sbyte ReadTilt(StateEvent* stateEvent)
            => (sbyte)((byte)m_StateHandler.ReadAbs(stateEvent, s_TiltAbs) >> 1);

        // The pickup switch notch is in the top nibble (0x00, 0x10, 0x20, 0x30, or 0x40); the Jaguar has none,
        // and reads as 0
        protected override unsafe int ReadPickupSwitch(StateEvent* stateEvent)
            => (byte)m_StateHandler.ReadAbs(stateEvent, s_PickupSwitch) >> 4;
    }
}
#endif
