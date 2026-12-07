using HIDrogen.Devices.LowLevel;
using HIDrogen.Imports.Linux;
using PlasticBand.Devices;

namespace PlasticBand.Linux.Devices
{
    internal class EvdevGuitarPraiseGuitar : FiveFretGuitar
    {
        internal static new void Initialize()
        {
            var mappings = new EvdevDeviceMapping()
                .WithKey(input_key_code.BTN_TL, "start")
                .WithKey(input_key_code.BTN_TR, "select")
                .WithKey(input_key_code.BTN_SOUTH, "greenFret")
                .WithKey(input_key_code.BTN_EAST, "redFret")
                .WithKey(input_key_code.BTN_C, "yellowFret")
                .WithKey(input_key_code.BTN_NORTH, "blueFret")
                .WithKey(input_key_code.BTN_WEST, "orangeFret")
                .WithHat(0, "dpad")
                .WithKey(input_key_code.BTN_Z, "tilt")
                .WithAbs(input_abs_code.ABS_Y, "whammy", EvdevAxisOption.Unsigned | EvdevAxisOption.Inverted)
                
                // Descriptor defines these, but they are never used by the guitar
                .WithIgnoredAbs(input_abs_code.ABS_Z)
                .WithIgnoredAbs(input_abs_code.ABS_RZ)
                .WithIgnoredAbs(input_abs_code.ABS_X)
            ;

            // Guitar Praise Guitar for PC
            EvdevLayoutFinder.RegisterLayout<EvdevGuitarPraiseGuitar>(
                mappings,
                new EvdevDeviceMatcher()
                    .WithDriver(EvdevDefinitions.DriverHidGeneric)
                    .WithHardwareIds(0x0314, 0x0830)
            );
        }
    }
}
