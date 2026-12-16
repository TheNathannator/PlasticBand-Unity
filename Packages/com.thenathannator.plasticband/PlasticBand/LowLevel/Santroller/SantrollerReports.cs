using System;
using System.Runtime.InteropServices;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.InputSystem.Utilities;

namespace PlasticBand.LowLevel
{
    /// <summary>
    /// Output report for V2 Santroller devices (rumble, LEDs and Santroller commands).
    /// </summary>
    [StructLayout(LayoutKind.Sequential, Pack = 1, Size = kSize)]
    internal unsafe struct SantrollerV2OutputCommand : IInputDeviceCommandInfo
    {
        // Pad the report to the max output report size for V2 Santroller devices
        internal const int kReportSize = 11;
        internal const int kSize = InputDeviceCommand.BaseCommandSize + kReportSize;
        internal const int kDataSize = kReportSize - sizeof(byte) * 2;
        internal const byte kReportId = 0x01;

        public FourCC typeStatic => HidDefinitions.OutputFormat;

        public InputDeviceCommand baseCommand;
        public byte reportId;
        public byte commandId;
        public fixed byte data[kDataSize];

        public SantrollerV2OutputCommand(byte commandId)
        {
            baseCommand = new InputDeviceCommand(HidDefinitions.OutputFormat, kSize);

            reportId = kReportId;
            this.commandId = commandId;
        }
    }

    /// <summary>
    /// Output report to request features/capabilities from a V2 Santroller device (Report ID 0x10).
    /// </summary>
    [StructLayout(LayoutKind.Sequential, Pack = 1, Size = kSize)]
    internal struct SantrollerRequestFeaturesCommand : IInputDeviceCommandInfo
    {
        // Pad the report to the max output report size for V2 Santroller devices
        internal const int kSize = InputDeviceCommand.BaseCommandSize + SantrollerV2OutputCommand.kReportSize;
        internal const byte kReportId = 0x10;

        public FourCC typeStatic => HidDefinitions.OutputFormat;

        public InputDeviceCommand baseCommand;
        public byte reportId;
        public byte dummy;

        public static SantrollerRequestFeaturesCommand Create() => new SantrollerRequestFeaturesCommand()
        {
            baseCommand = new InputDeviceCommand(HidDefinitions.OutputFormat, kSize),
            reportId = kReportId,
            dummy = 0x00,
        };
    }

    /// <summary>
    /// Input report response containing device subtype and capabilities (Report ID 0x10, 3 bytes).
    /// </summary>
    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    internal struct SantrollerFeaturesResponse : IReportIdStateTypeInfo
    {
        public FourCC format => HidDefinitions.InputFormat;
        byte IReportIdStateTypeInfo.reportId => 0x10;

        public byte reportId;
        public SantrollerDeviceType subType;
        public SantrollerCapabilities capabilities;
    }

    /// <summary>
    /// Button flags for Santroller V2 devices.
    /// Bits 0-3 contain the 4-bit HidDpad hat switch.
    /// Bits 4-15 contain standard button flags matching XInput/Santroller V2 button layout.
    /// </summary>
    [Flags]
    internal enum SantrollerV2Button : ushort
    {
        None = 0,
        Neutral = 8, // HidDpad.Neutral

        DpadMask = 0x000F,

        Start = 0x0010,
        Select = 0x0020,
        LeftStickPress = 0x0040,
        RightStickPress = 0x0080,

        LeftShoulder = 0x0100,
        RightShoulder = 0x0200,
        System = 0x0400,
        Share = 0x0800,

        South = 0x1000,
        East = 0x2000,
        West = 0x4000,
        North = 0x8000,
    }
}
