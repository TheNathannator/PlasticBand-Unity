#if HIDROGEN_0_6_0_OR_LATER
using HIDrogen.Devices.LowLevel;
using HIDrogen.Imports.Linux;
using UnityEngine.InputSystem.Layouts;

namespace PlasticBand.Devices
{
    [InputControlLayout(stateType = typeof(TranslatedFiveLaneState), displayName = "Guitar Hero Drumkit for PS3", hideInUI = true)]
    internal class PS3EvdevFiveLaneDrumkit : EvdevFiveLaneDrumkit<PS3EvdevFiveLaneDrumkit>
    {
        static PS3EvdevFiveLaneDrumkit()
        {
            s_RedPad = input_key_code.BTN_EAST;
            s_YellowCymbal = input_key_code.BTN_NORTH;
            s_BluePad = input_key_code.BTN_WEST;
            s_OrangeCymbal = input_key_code.BTN_TR;
            s_GreenPad = input_key_code.BTN_SOUTH;
            s_Kick = input_key_code.BTN_TL;
        }

        internal new static void Initialize()
        {
            var mappings = new EvdevDeviceMapping()
                .WithKey(s_Start, "start")
                .WithKey(s_Select, "select")
                .WithKey(s_RedPad, "redPad")
                .WithKey(s_YellowCymbal, "yellowCymbal")
                .WithKey(s_BluePad, "bluePad")
                .WithKey(s_OrangeCymbal, "orangeCymbal")
                .WithKey(s_GreenPad, "greenPad")
                .WithKey(s_Kick, "kick")
                .WithHat(0, "dpad");

            // RedOctane Guitar Hero drumkit dongle for PS3
            EvdevLayoutFinder.RegisterStaticLayout<PS3EvdevFiveLaneDrumkit>(
                mappings,
                new EvdevDeviceMatcher()
                    .WithDriver(EvdevDefinitions.DriverSony)
                    .WithHardwareIds(0x12BA, 0x0120)
            );
        }

        // hid-sony doesn't report velocity data, so velocities will always be max
    }
}
#endif
