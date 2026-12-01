#if HIDROGEN_0_6_0_OR_LATER
using HIDrogen.Devices.LowLevel;
using UnityEngine.InputSystem.Layouts;

namespace PlasticBand.Devices
{
    [InputControlLayout(stateType = typeof(TranslatedFourLaneState), displayName = "Rock Band Drumkit for Wii", hideInUI = true)]
    internal class WiiEvdevFourLaneDrumkit_Sony : PS3EvdevFourLaneDrumkit_Sony
    {
        internal new static void Initialize()
        {
            var mappings = new EvdevDeviceMapping()
                .WithKey(s_Start, "start")
                .WithKey(s_Select, "select")
                .WithHat(0, "dpad")
                .WithKey(s_South, "buttonSouth")
                .WithKey(s_East, "buttonEast")
                .WithKey(s_West, "buttonWest")
                .WithKey(s_North, "buttonNorth")
                .WithKey(s_PadFlag, "padFlag")
                .WithKey(s_CymbalFlag, "cymbalFlag")
                .WithKey(s_Kick1, "kick1")
                .WithKey(s_Kick2, "kick2");

            // Harmonix Rock Band 1/2 drumkits for Wii
            EvdevLayoutFinder.RegisterStaticLayout<WiiEvdevFourLaneDrumkit_Sony>(
                mappings,
                new EvdevDeviceMatcher()
                    .WithDriver(EvdevDefinitions.DriverSony)
                    .WithHardwareIds(0x1BAD, 0x0005)
            );
            EvdevLayoutFinder.RegisterStaticLayout<WiiEvdevFourLaneDrumkit_Sony>(
                mappings,
                new EvdevDeviceMatcher()
                    .WithDriver(EvdevDefinitions.DriverSony)
                    .WithHardwareIds(0x1BAD, 0x3110)
            );

            // MadCatz Rock Band 3 MIDI Pro Adapter for Wii (drums mode)
            EvdevLayoutFinder.RegisterStaticLayout<WiiEvdevFourLaneDrumkit_Sony>(
                mappings,
                new EvdevDeviceMatcher()
                    .WithDriver(EvdevDefinitions.DriverSony)
                    .WithHardwareIds(0x1BAD, 0x3138)
            );
        }
    }

    [InputControlLayout(stateType = typeof(TranslatedFourLaneState), displayName = "Rock Band Drumkit for Wii", hideInUI = true)]
    internal class WiiEvdevFourLaneDrumkit_Generic : PS3EvdevFourLaneDrumkit_Generic
    {
        internal new static void Initialize()
        {
            var mappings = new EvdevDeviceMapping()
                .WithKey(s_Start, "start")
                .WithKey(s_Select, "select")
                .WithHat(0, "dpad")
                .WithKey(s_South, "buttonSouth")
                .WithKey(s_East, "buttonEast")
                .WithKey(s_West, "buttonWest")
                .WithKey(s_North, "buttonNorth")
                .WithKey(s_PadFlag, "padFlag")
                .WithKey(s_CymbalFlag, "cymbalFlag")
                .WithKey(s_Kick1, "kick1")
                .WithKey(s_Kick2, "kick2");

            // Harmonix Rock Band 1/2 drumkits for Wii
            EvdevLayoutFinder.RegisterStaticLayout<WiiEvdevFourLaneDrumkit_Generic>(
                mappings,
                new EvdevDeviceMatcher()
                    .WithDriver(EvdevDefinitions.DriverHidGeneric)
                    .WithHardwareIds(0x1BAD, 0x0005)
            );
            EvdevLayoutFinder.RegisterStaticLayout<WiiEvdevFourLaneDrumkit_Generic>(
                mappings,
                new EvdevDeviceMatcher()
                    .WithDriver(EvdevDefinitions.DriverHidGeneric)
                    .WithHardwareIds(0x1BAD, 0x3110)
            );

            // MadCatz Rock Band 3 MIDI Pro Adapter for Wii (drums mode)
            EvdevLayoutFinder.RegisterStaticLayout<WiiEvdevFourLaneDrumkit_Generic>(
                mappings,
                new EvdevDeviceMatcher()
                    .WithDriver(EvdevDefinitions.DriverHidGeneric)
                    .WithHardwareIds(0x1BAD, 0x3138)
            );
        }
    }
}
#endif
