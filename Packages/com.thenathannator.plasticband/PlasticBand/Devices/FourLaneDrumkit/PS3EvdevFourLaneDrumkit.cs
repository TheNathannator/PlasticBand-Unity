#if HIDROGEN_0_6_0_OR_LATER
using HIDrogen.Devices.LowLevel;
using HIDrogen.Imports.Linux;
using UnityEngine.InputSystem.Layouts;
using UnityEngine.InputSystem.LowLevel;

namespace PlasticBand.Devices
{
    [InputControlLayout(stateType = typeof(TranslatedFourLaneState), displayName = "Rock Band Drumkit for PS3", hideInUI = true)]
    internal class PS3EvdevFourLaneDrumkit_Sony : EvdevFourLaneDrumkit<PS3EvdevFourLaneDrumkit_Sony>
    {
        static PS3EvdevFourLaneDrumkit_Sony()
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

            s_RedVelocity = default;
            s_YellowVelocity = default;
            s_BlueVelocity = default;
            s_GreenVelocity = default;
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

            // Harmonix Rock Band drumkit for PS3
            EvdevLayoutFinder.RegisterStaticLayout<PS3EvdevFourLaneDrumkit_Sony>(
                mappings,
                new EvdevDeviceMatcher()
                    .WithDriver(EvdevDefinitions.DriverSony)
                    .WithHardwareIds(0x12BA, 0x0210)
            );

            // MadCatz Rock Band 3 MIDI Pro Adapter for PS3 (drums mode)
            EvdevLayoutFinder.RegisterStaticLayout<PS3EvdevFourLaneDrumkit_Sony>(
                mappings,
                new EvdevDeviceMatcher()
                    .WithDriver(EvdevDefinitions.DriverSony)
                    .WithHardwareIds(0x12BA, 0x0218)
            );
        }

        protected override unsafe FourLanePad ReadPads(StateEvent* stateEvent)
            => ReadPads_Flags(stateEvent);
    }

    [InputControlLayout(stateType = typeof(TranslatedFourLaneState), displayName = "Rock Band Drumkit for PS3", hideInUI = true)]
    internal class PS3EvdevFourLaneDrumkit_Generic : EvdevFourLaneDrumkit<PS3EvdevFourLaneDrumkit_Generic>
    {
        static PS3EvdevFourLaneDrumkit_Generic()
        {
            s_Start = input_key_code.BTN_TR_2;
            s_Select = input_key_code.BTN_TL_2;

            s_South = input_key_code.BTN_EAST;
            s_East = input_key_code.BTN_C;
            s_West = input_key_code.BTN_SOUTH;
            s_North = input_key_code.BTN_NORTH;

            s_Red = input_key_code.BTN_SOUTH;
            s_Yellow = input_key_code.BTN_NORTH;
            s_Blue = input_key_code.BTN_EAST;
            s_Green = input_key_code.BTN_C;

            s_PadFlag = input_key_code.BTN_START;
            s_CymbalFlag = input_key_code.BTN_MODE;

            s_Kick1 = input_key_code.BTN_WEST;
            s_Kick2 = input_key_code.BTN_Z;

            s_RedVelocity = default;
            s_YellowVelocity = default;
            s_BlueVelocity = default;
            s_GreenVelocity = default;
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

            // Harmonix Rock Band drumkit for PS3
            EvdevLayoutFinder.RegisterStaticLayout<PS3EvdevFourLaneDrumkit_Generic>(
                mappings,
                new EvdevDeviceMatcher()
                    .WithDriver(EvdevDefinitions.DriverHidGeneric)
                    .WithHardwareIds(0x12BA, 0x0210)
            );

            // MadCatz Rock Band 3 MIDI Pro Adapter for PS3 (drums mode)
            EvdevLayoutFinder.RegisterStaticLayout<PS3EvdevFourLaneDrumkit_Generic>(
                mappings,
                new EvdevDeviceMatcher()
                    .WithDriver(EvdevDefinitions.DriverHidGeneric)
                    .WithHardwareIds(0x12BA, 0x0218)
            );
        }

        protected override unsafe FourLanePad ReadPads(StateEvent* stateEvent)
            => ReadPads_Flags(stateEvent);
    }
}
#endif
