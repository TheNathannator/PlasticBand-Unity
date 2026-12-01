#if HIDROGEN_0_6_0_OR_LATER
using System;
using HIDrogen.Devices.LowLevel;
using HIDrogen.Imports.Linux;
using PlasticBand.Controls;
using UnityEngine.InputSystem.Layouts;
using UnityEngine.InputSystem.LowLevel;

namespace PlasticBand.Devices
{
    [InputControlLayout(stateType = typeof(TranslatedGuitarHeroGuitarState), displayName = "Guitar Hero Guitar for PS3", hideInUI = true)]
    internal class PS3EvdevGuitarHeroGuitar_Sony : EvdevGuitarHeroGuitar<PS3EvdevGuitarHeroGuitar_Sony>
    {
        static PS3EvdevGuitarHeroGuitar_Sony()
        {
            s_GreenFret = input_key_code.BTN_SOUTH;
            s_RedFret = input_key_code.BTN_EAST;
            s_YellowFret = input_key_code.BTN_WEST;
            s_BlueFret = input_key_code.BTN_NORTH;
            s_OrangeFret = input_key_code.BTN_TL;
            s_SpPedal = input_key_code.BTN_TR;

            s_Whammy = input_abs_code.ABS_Z;
            s_Tilt = input_abs_code.ABS_RY;
            s_TouchFrets = input_abs_code.ABS_RZ;
        }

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
                .WithKey(s_SpPedal, "spPedal")
                .WithHat(0, "dpad")
                .WithAbs(s_Whammy, "whammy")
                .WithAbs(s_Tilt, "tilt")
                .WithAbs(s_TouchFrets, "touchFrets");

            // RedOctane Guitar Hero Guitar for PS3 (all models)
            EvdevLayoutFinder.RegisterStaticLayout<PS3EvdevGuitarHeroGuitar_Sony>(
                mappings,
                new EvdevDeviceMatcher()
                    .WithDriver(EvdevDefinitions.DriverSony)
                    .WithHardwareIds(0x12BA, 0x0100)
            );

            // RedOctane Guitar Hero 5 Guitar for PS3
            // Needs special handling for its slider bar
            EvdevLayoutFinder.RegisterStaticLayout<PS3EvdevGuitarHeroGuitar_GH5_Sony>(
                mappings,
                new EvdevDeviceMatcher()
                    .WithDriver(EvdevDefinitions.DriverSony)
                    .WithHardwareIds(0x12BA, 0x0100)
                    .WithProduct("Guitar Hero5 for PlayStation (R) 3", supportRegex: false)
            );
        }

        protected override unsafe byte ReadWhammy(StateEvent* stateEvent)
        {
            int whammy = m_StateHandler.ReadAbs(stateEvent, s_Whammy);
            return (byte)Math.Min(Math.Max((whammy - 0x80) * 2, 0), byte.MaxValue);
        }

        protected override unsafe sbyte ReadTilt(StateEvent* stateEvent)
        {
            // The accelerometer reads below 0x200 when the guitar is pointed up, so the range is reversed
            int tilt = m_StateHandler.ReadAbs(stateEvent, s_Tilt);
            return (sbyte)IntegerAxisControl.Convert(tilt, 0x280, 0x180, 0x200, sbyte.MinValue, sbyte.MaxValue, 0);
        }

        protected override unsafe FiveFret ReadTouchFrets(StateEvent* stateEvent)
        {
            byte touchBar = (byte)m_StateHandler.ReadAbs(stateEvent, s_TouchFrets);
            return TranslatingGuitarHeroGuitar.s_WtTouchFrets[touchBar];
        }
    }

    [InputControlLayout(stateType = typeof(TranslatedGuitarHeroGuitarState), displayName = "Guitar Hero Guitar for PS3", hideInUI = true)]
    internal class PS3EvdevGuitarHeroGuitar_GH5_Sony : PS3EvdevGuitarHeroGuitar_Sony
    {
        protected override unsafe FiveFret ReadTouchFrets(StateEvent* stateEvent)
        {
            byte touchBar = (byte)m_StateHandler.ReadAbs(stateEvent, s_TouchFrets);
            return TranslatingGuitarHeroGuitar.s_Gh5TouchFrets[touchBar];
        }
    }

    [InputControlLayout(stateType = typeof(TranslatedGuitarHeroGuitarState), displayName = "Guitar Hero Guitar for PS3", hideInUI = true)]
    internal class PS3EvdevGuitarHeroGuitar_Generic : EvdevGuitarHeroGuitar<PS3EvdevGuitarHeroGuitar_Generic>
    {
        static PS3EvdevGuitarHeroGuitar_Generic()
        {
            s_Start = input_key_code.BTN_TR_2;
            s_Select = input_key_code.BTN_TL_2;

            s_GreenFret = input_key_code.BTN_EAST;
            s_RedFret = input_key_code.BTN_C;
            s_YellowFret = input_key_code.BTN_SOUTH;
            s_BlueFret = input_key_code.BTN_NORTH;
            s_OrangeFret = input_key_code.BTN_WEST;
            s_SpPedal = input_key_code.BTN_Z;

            s_Whammy = input_abs_code.ABS_Z;
            s_Tilt = input_abs_code.ABS_RY;
            s_TouchFrets = input_abs_code.ABS_RZ;
        }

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
                .WithKey(s_SpPedal, "spPedal")
                .WithHat(0, "dpad")
                .WithAbs(s_Whammy, "whammy")
                .WithAbs(s_Tilt, "tilt")
                .WithAbs(s_TouchFrets, "touchFrets");

            // RedOctane Guitar Hero Guitar for PS3 (all models)
            EvdevLayoutFinder.RegisterStaticLayout<PS3EvdevGuitarHeroGuitar_Generic>(
                mappings,
                new EvdevDeviceMatcher()
                    .WithDriver(EvdevDefinitions.DriverHidGeneric)
                    .WithHardwareIds(0x12BA, 0x0100)
            );

            // RedOctane Guitar Hero 5 Guitar for PS3
            // Needs special handling for its slider bar
            EvdevLayoutFinder.RegisterStaticLayout<PS3EvdevGuitarHeroGuitar_GH5_Generic>(
                mappings,
                new EvdevDeviceMatcher()
                    .WithDriver(EvdevDefinitions.DriverHidGeneric)
                    .WithHardwareIds(0x12BA, 0x0100)
                    .WithProduct("Guitar Hero5 for PlayStation (R) 3", supportRegex: false)
            );
        }

        protected override unsafe byte ReadWhammy(StateEvent* stateEvent)
        {
            int whammy = m_StateHandler.ReadAbs(stateEvent, s_Whammy);
            return (byte)Math.Min(Math.Max((whammy - 0x80) * 2, 0), byte.MaxValue);
        }

        protected override unsafe sbyte ReadTilt(StateEvent* stateEvent)
        {
            // The accelerometer reads below 0x200 when the guitar is pointed up, so the range is reversed
            int tilt = m_StateHandler.ReadAbs(stateEvent, s_Tilt);
            return (sbyte)IntegerAxisControl.Convert(tilt, 0x280, 0x180, 0x200, sbyte.MinValue, sbyte.MaxValue, 0);
        }

        protected override unsafe FiveFret ReadTouchFrets(StateEvent* stateEvent)
        {
            byte touchBar = (byte)m_StateHandler.ReadAbs(stateEvent, s_TouchFrets);
            return TranslatingGuitarHeroGuitar.s_WtTouchFrets[touchBar];
        }
    }

    [InputControlLayout(stateType = typeof(TranslatedGuitarHeroGuitarState), displayName = "Guitar Hero Guitar for PS3", hideInUI = true)]
    internal class PS3EvdevGuitarHeroGuitar_GH5_Generic : PS3EvdevGuitarHeroGuitar_Generic
    {
        protected override unsafe FiveFret ReadTouchFrets(StateEvent* stateEvent)
        {
            byte touchBar = (byte)m_StateHandler.ReadAbs(stateEvent, s_TouchFrets);
            return TranslatingGuitarHeroGuitar.s_Gh5TouchFrets[touchBar];
        }
    }
}
#endif
