#if HIDROGEN_0_6_0_OR_LATER
using HIDrogen.Devices.LowLevel;
using UnityEngine.InputSystem.Layouts;

namespace PlasticBand.Devices
{
    [InputControlLayout(stateType = typeof(TranslatedRockBandGuitarState), displayName = "Rock Band Guitar for PS5", hideInUI = true)]
    internal class PS5EvdevRockBandGuitar : PS4EvdevRockBandGuitar
    {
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

            // PDP Riffmaster for PS5
            EvdevLayoutFinder.RegisterStaticLayout<PS5EvdevRockBandGuitar>(
                mappings,
                new EvdevDeviceMatcher()
                    .WithDriver(EvdevDefinitions.DriverSony)
                    .WithHardwareIds(0x0E6F, 0x0249)
            );

            // CRKD Gibson SG for PS5 (wired and dongle)
            EvdevLayoutFinder.RegisterStaticLayout<PS5EvdevRockBandGuitar>(
                mappings,
                new EvdevDeviceMatcher()
                    .WithDriver(EvdevDefinitions.DriverSony)
                    .WithHardwareIds(0x3651, 0x1600)
            );
            EvdevLayoutFinder.RegisterStaticLayout<PS5EvdevRockBandGuitar>(
                mappings,
                new EvdevDeviceMatcher()
                    .WithDriver(EvdevDefinitions.DriverSony)
                    .WithHardwareIds(0x3651, 0x5600)
            );
        }
    }
}
#endif
