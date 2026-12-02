using HIDrogen.Devices.LowLevel;
using PlasticBand.LowLevel;

namespace PlasticBand.Linux.LowLevel
{
    /// <summary>
    /// Registers and resolves layouts for Santroller devices.
    /// </summary>
    internal static class SantrollerEvdevLayoutFinder
    {
        public const int VendorID = SantrollerLayoutFinder.VendorID;
        public const int ProductID = SantrollerLayoutFinder.ProductID;
        public const int ProductIDV2 = SantrollerLayoutFinder.ProductIDV2;

        internal static EvdevDeviceMatcher GetEvdevV1HidMatcher(SantrollerDeviceType type)
        {
            return new EvdevDeviceMatcher()
                .WithDriver(EvdevDefinitions.DriverHidGeneric)
                .WithHardwareIds(VendorID, ProductID)
                .WithRevision((ushort)SantrollerLayoutFinder.GetRevisionValue(type))
                .WithXusbSubtype(0);
        }

        internal static EvdevDeviceMatcher GetEvdevV2HidMatcher(SantrollerDeviceType type)
        {
            return new EvdevDeviceMatcher()
                .WithDriver(EvdevDefinitions.DriverHidGeneric)
                .WithHardwareIds(VendorID, ProductIDV2)
                .WithSantrollerSubtype(type);
        }

        internal static EvdevDeviceMatcher GetEvdevV1XpadMatcher(XInputDeviceSubType subType, SantrollerDeviceType type)
        {
            return new EvdevDeviceMatcher()
                .WithDriver(EvdevDefinitions.DriverXpad)
                .WithHardwareIds(VendorID, ProductID)
                .WithRevision((ushort)SantrollerLayoutFinder.GetRevisionValue(type))
                .WithXusbSubtype(subType);
        }

        internal static EvdevDeviceMatcher GetEvdevV2XpadMatcher(XInputDeviceSubType subType)
        {
            return new EvdevDeviceMatcher()
                .WithDriver(EvdevDefinitions.DriverXpad)
                .WithHardwareIds(VendorID, ProductIDV2)
                .WithXusbSubtype(subType);
        }
    }
}
