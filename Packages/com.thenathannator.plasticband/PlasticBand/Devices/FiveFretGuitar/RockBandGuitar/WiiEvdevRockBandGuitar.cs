#if HIDROGEN_0_6_0_OR_LATER
using HIDrogen.Devices.LowLevel;
using UnityEngine.InputSystem.Layouts;

namespace PlasticBand.Devices
{
    [InputControlLayout(stateType = typeof(TranslatedRockBandGuitarState), displayName = "Rock Band Guitar for Wii", hideInUI = true)]
    internal class WiiEvdevRockBandGuitar_Sony : PS3EvdevRockBandGuitar_Sony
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
                .WithKey(s_TiltKey, "tilt")
                .WithAbs(s_Whammy, "whammy")
                .WithAbs(s_PickupSwitch, "pickupSwitch");

            // Harmonix Rock Band 1/2 guitars for Wii
            EvdevLayoutFinder.RegisterStaticLayout<WiiEvdevRockBandGuitar_Sony>(
                mappings,
                new EvdevDeviceMatcher()
                    .WithDriver(EvdevDefinitions.DriverSony)
                    .WithHardwareIds(0x1BAD, 0x0004)
            );
            EvdevLayoutFinder.RegisterStaticLayout<WiiEvdevRockBandGuitar_Sony>(
                mappings,
                new EvdevDeviceMatcher()
                    .WithDriver(EvdevDefinitions.DriverSony)
                    .WithHardwareIds(0x1BAD, 0x3010)
            );
        }
    }

    [InputControlLayout(stateType = typeof(TranslatedRockBandGuitarState), displayName = "Rock Band Guitar for Wii", hideInUI = true)]
    internal class WiiEvdevRockBandGuitar_Generic : PS3EvdevRockBandGuitar_Generic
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
                .WithKey(s_TiltKey, "tilt")
                .WithAbs(s_Whammy, "whammy")
                .WithAbs(s_PickupSwitch, "pickupSwitch");

            // Harmonix Rock Band 1/2 guitars for Wii
            EvdevLayoutFinder.RegisterStaticLayout<WiiEvdevRockBandGuitar_Generic>(
                mappings,
                new EvdevDeviceMatcher()
                    .WithDriver(EvdevDefinitions.DriverHidGeneric)
                    .WithHardwareIds(0x1BAD, 0x0004)
            );
            EvdevLayoutFinder.RegisterStaticLayout<WiiEvdevRockBandGuitar_Generic>(
                mappings,
                new EvdevDeviceMatcher()
                    .WithDriver(EvdevDefinitions.DriverHidGeneric)
                    .WithHardwareIds(0x1BAD, 0x3010)
            );
        }
    }
}
#endif
