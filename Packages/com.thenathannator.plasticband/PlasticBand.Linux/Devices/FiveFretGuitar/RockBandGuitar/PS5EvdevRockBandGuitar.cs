using HIDrogen.Devices.LowLevel;
using PlasticBand.Devices;
using UnityEngine.InputSystem.Layouts;

namespace PlasticBand.Linux.Devices
{
    [InputControlLayout(stateType = typeof(TranslatedRockBandGuitarState), displayName = "Rock Band Guitar for PS5", hideInUI = true)]
    internal class PS5EvdevRockBandGuitar_Sony : PS4EvdevRockBandGuitar_Sony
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
            EvdevLayoutFinder.RegisterStaticLayout<PS5EvdevRockBandGuitar_Sony>(
                mappings,
                new EvdevDeviceMatcher()
                    .WithDriver(EvdevDefinitions.DriverSony)
                    .WithHardwareIds(0x0E6F, 0x0249)
            );

            // CRKD Gibson SG Guitar for PlayStation (PS5 mode)
            // - Cherry model
            // - Black model
            EvdevLayoutFinder.RegisterStaticLayout<PS5EvdevRockBandGuitar_Sony>(
                mappings,
                new EvdevDeviceMatcher()
                    .WithDriver(EvdevDefinitions.DriverSony)
                    .WithHardwareIds(0x3651, 0x1600) // Wired
            );
            EvdevLayoutFinder.RegisterStaticLayout<PS5EvdevRockBandGuitar_Sony>(
                mappings,
                new EvdevDeviceMatcher()
                    .WithDriver(EvdevDefinitions.DriverSony)
                    .WithHardwareIds(0x3651, 0x5600) // Wireless
            );

            // CRKD Gibson SG Guitar for PlayStation (PS5 mode)
            // - Midnight Blue model
            EvdevLayoutFinder.RegisterStaticLayout<PS5EvdevRockBandGuitar_Sony>(
                mappings,
                new EvdevDeviceMatcher()
                    .WithDriver(EvdevDefinitions.DriverSony)
                    .WithHardwareIds(0x3651, 0x8600) // Wired
            );
            EvdevLayoutFinder.RegisterStaticLayout<PS5EvdevRockBandGuitar_Sony>(
                mappings,
                new EvdevDeviceMatcher()
                    .WithDriver(EvdevDefinitions.DriverSony)
                    .WithHardwareIds(0x3651, 0x8610) // Wireless
            );

            // Stage Tour Gibson Kramer Guitar for PlayStation (PS5 mode)
            EvdevLayoutFinder.RegisterStaticLayout<PS5EvdevRockBandGuitar_Sony>(
                mappings,
                new EvdevDeviceMatcher()
                    .WithDriver(EvdevDefinitions.DriverSony)
                    .WithHardwareIds(0x3958, 0x5600) // Wireless only
            );
        }
    }

    [InputControlLayout(stateType = typeof(TranslatedRockBandGuitarState), displayName = "Rock Band Guitar for PS5", hideInUI = true)]
    internal class PS5EvdevRockBandGuitar_Generic : PS4EvdevRockBandGuitar_Generic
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
                .WithHat(0, "dpad");

            // PDP Riffmaster for PS5
            EvdevLayoutFinder.RegisterStaticLayout<PS5EvdevRockBandGuitar_Generic>(
                mappings,
                new EvdevDeviceMatcher()
                    .WithDriver(EvdevDefinitions.DriverHidGeneric)
                    .WithHardwareIds(0x0E6F, 0x0249)
            );

            // CRKD Gibson SG Guitar for PlayStation (PS5 mode)
            // - Cherry model
            // - Black model
            EvdevLayoutFinder.RegisterStaticLayout<PS5EvdevRockBandGuitar_Generic>(
                mappings,
                new EvdevDeviceMatcher()
                    .WithDriver(EvdevDefinitions.DriverHidGeneric)
                    .WithHardwareIds(0x3651, 0x1600) // Wired
            );
            EvdevLayoutFinder.RegisterStaticLayout<PS5EvdevRockBandGuitar_Generic>(
                mappings,
                new EvdevDeviceMatcher()
                    .WithDriver(EvdevDefinitions.DriverHidGeneric)
                    .WithHardwareIds(0x3651, 0x5600) // Wireless
            );

            // CRKD Gibson SG Guitar for PlayStation (PS5 mode)
            // - Midnight Blue model
            EvdevLayoutFinder.RegisterStaticLayout<PS5EvdevRockBandGuitar_Generic>(
                mappings,
                new EvdevDeviceMatcher()
                    .WithDriver(EvdevDefinitions.DriverHidGeneric)
                    .WithHardwareIds(0x3651, 0x8600) // Wired
            );
            EvdevLayoutFinder.RegisterStaticLayout<PS5EvdevRockBandGuitar_Generic>(
                mappings,
                new EvdevDeviceMatcher()
                    .WithDriver(EvdevDefinitions.DriverHidGeneric)
                    .WithHardwareIds(0x3651, 0x8610) // Wireless
            );

            // Stage Tour Gibson Kramer Guitar for PlayStation (PS5 mode)
            EvdevLayoutFinder.RegisterStaticLayout<PS5EvdevRockBandGuitar_Generic>(
                mappings,
                new EvdevDeviceMatcher()
                    .WithDriver(EvdevDefinitions.DriverHidGeneric)
                    .WithHardwareIds(0x3958, 0x5600) // Wireless only
            );
        }
    }
}
