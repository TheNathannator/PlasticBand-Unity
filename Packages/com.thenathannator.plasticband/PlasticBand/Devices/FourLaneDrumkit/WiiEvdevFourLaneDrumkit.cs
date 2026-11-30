#if HIDROGEN_0_6_0_OR_LATER
using HIDrogen.Devices.LowLevel;
using HIDrogen.Imports.Linux;
using UnityEngine.InputSystem.Layouts;
using UnityEngine.InputSystem.LowLevel;

namespace PlasticBand.Devices
{
    [InputControlLayout(stateType = typeof(TranslatedFourLaneState), displayName = "Rock Band Drumkit for Wii", hideInUI = true)]
    internal class WiiEvdevFourLaneDrumkit : PS3EvdevFourLaneDrumkit
    {
        static WiiEvdevFourLaneDrumkit()
        {
            s_South = input_key_code.BTN_SOUTH;
            s_East = input_key_code.BTN_EAST;
            s_West = input_key_code.BTN_WEST;
            s_North = input_key_code.BTN_NORTH;

            s_Red = input_key_code.BTN_EAST;
            s_Yellow = input_key_code.BTN_NORTH;
            s_Blue = input_key_code.BTN_WEST;
            s_Green = input_key_code.BTN_SOUTH;

            s_PadFlag = input_key_code.BTN_THUMB_L;
            s_CymbalFlag = input_key_code.BTN_THUMB_R;

            s_Kick1 = input_key_code.BTN_TL;
            s_Kick2 = input_key_code.BTN_TR;
        }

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
            EvdevLayoutFinder.RegisterStaticLayout<WiiEvdevFourLaneDrumkit>(
                mappings,
                new EvdevDeviceMatcher()
                    .WithDriver(EvdevDefinitions.DriverSony)
                    .WithHardwareIds(0x1BAD, 0x0005)
            );
            EvdevLayoutFinder.RegisterStaticLayout<WiiEvdevFourLaneDrumkit>(
                mappings,
                new EvdevDeviceMatcher()
                    .WithDriver(EvdevDefinitions.DriverSony)
                    .WithHardwareIds(0x1BAD, 0x3110)
            );

            // MadCatz Rock Band 3 MIDI Pro Adapter for Wii (drums mode)
            EvdevLayoutFinder.RegisterStaticLayout<WiiEvdevFourLaneDrumkit>(
                mappings,
                new EvdevDeviceMatcher()
                    .WithDriver(EvdevDefinitions.DriverSony)
                    .WithHardwareIds(0x1BAD, 0x3138)
            );
        }

        protected override unsafe FourLanePad ReadPads(StateEvent* stateEvent)
            => ReadPads_Flags(stateEvent);
    }
}
#endif
