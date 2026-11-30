#if HIDROGEN_0_6_0_OR_LATER
using HIDrogen.Devices.LowLevel;
using HIDrogen.Imports.Linux;
using UnityEngine.InputSystem.Layouts;
using UnityEngine.InputSystem.LowLevel;

namespace PlasticBand.Devices
{
    [InputControlLayout(stateType = typeof(TranslatedRockBandGuitarState), displayName = "Rock Band Guitar for PS4", hideInUI = true)]
    internal class PS4EvdevRockBandGuitar : EvdevRockBandGuitar<PS4EvdevRockBandGuitar>
    {
        static PS4EvdevRockBandGuitar()
        {
            s_GreenFret = input_key_code.BTN_SOUTH;
            s_RedFret = input_key_code.BTN_EAST;
            s_YellowFret = input_key_code.BTN_NORTH;
            s_BlueFret = input_key_code.BTN_WEST;
            s_OrangeFret = input_key_code.BTN_TL;
            s_SoloFlag = input_key_code.BTN_THUMB_L;

            s_TiltAbs = input_abs_code.ABS_RZ;

            s_Whammy = input_abs_code.ABS_Z;
            s_PickupSwitch = default;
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
                .WithKey(s_SoloFlag, "solo")
                .WithHat(0, "dpad")
                .WithAbs(s_TiltAbs, "tilt")
                .WithAbs(s_Whammy, "whammy");

            // PDP Riffmaster for PS4
            EvdevLayoutFinder.RegisterStaticLayout<PS4EvdevRockBandGuitar>(
                mappings,
                new EvdevDeviceMatcher()
                    .WithDriver(EvdevDefinitions.DriverSony)
                    .WithHardwareIds(0x0E6F, 0x024A)
            );

            // PDP Jaguar for PS4 (Bluetooth)
            EvdevLayoutFinder.RegisterStaticLayout<PS4EvdevRockBandGuitar>(
                mappings,
                new EvdevDeviceMatcher()
                    .WithDriver(EvdevDefinitions.DriverSony)
                    .WithHardwareIds(0x0E6F, 0x0173)
            );

            // MadCatz Stratocaster for PS4 (Bluetooth)
            EvdevLayoutFinder.RegisterStaticLayout<PS4EvdevRockBandGuitar>(
                mappings,
                new EvdevDeviceMatcher()
                    .WithDriver(EvdevDefinitions.DriverSony)
                    .WithHardwareIds(0x0738, 0x8261)
            );

            // CRKD Gibson SG for PS4 (wired and dongle)
            EvdevLayoutFinder.RegisterStaticLayout<PS4EvdevRockBandGuitar>(
                mappings,
                new EvdevDeviceMatcher()
                    .WithDriver(EvdevDefinitions.DriverSony)
                    .WithHardwareIds(0x3651, 0x1500)
            );
            EvdevLayoutFinder.RegisterStaticLayout<PS4EvdevRockBandGuitar>(
                mappings,
                new EvdevDeviceMatcher()
                    .WithDriver(EvdevDefinitions.DriverSony)
                    .WithHardwareIds(0x3651, 0x5500)
            );
        }

        // hid-sony doesn't expose most of the vendor bytes, so we don't get seperate regular/solo
        // frets or the pickup. solo is done flag-style for now until the driver exposes those inputs

        protected override unsafe byte ReadWhammy(StateEvent* stateEvent)
            => (byte)m_StateHandler.ReadAbs(stateEvent, s_Whammy);

        protected override unsafe sbyte ReadTilt(StateEvent* stateEvent)
            => (sbyte)((byte)m_StateHandler.ReadAbs(stateEvent, s_TiltAbs) >> 1);

        protected override unsafe int ReadPickupSwitch(StateEvent* stateEvent) => 0;
    }
}
#endif
