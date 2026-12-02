using HIDrogen.Devices.LowLevel;
using UnityEngine.InputSystem;

namespace PlasticBand.Linux.LowLevel
{
    internal static class WiiEvdevLayoutFinder
    {
        public const ushort VendorId = 0x057E;
        public const ushort ProductId = 0x0306;
        public const ushort ProductId2 = 0x0330;

        public static void RegisterEvdevExtension<TDevice>(
            EvdevDeviceMapping mappings,
            // All Wii Remote extensions share the Wii Remote's IDs,
            // so they're told apart by the device name that hid-wiimote reports
            string product
        )
            where TDevice : InputDevice
        {

            // Nintendo Wii Remote
            EvdevLayoutFinder.RegisterStaticLayout<TDevice>(
                mappings,
                new EvdevDeviceMatcher()
                    .WithDriver(EvdevDefinitions.DriverWiimote)
                    .WithHardwareIds(VendorId, ProductId)
                    .WithProduct(product)
            );

            // Nintendo Wii Remote (Wii MotionPlus Inside)
            EvdevLayoutFinder.RegisterStaticLayout<TDevice>(
                mappings,
                new EvdevDeviceMatcher()
                    .WithDriver(EvdevDefinitions.DriverWiimote)
                    .WithHardwareIds(VendorId, ProductId2)
                    .WithProduct(product)
            );
        }
    }
}
