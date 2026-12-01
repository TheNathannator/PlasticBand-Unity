#if HIDROGEN_0_6_0_OR_LATER
using HIDrogen.Devices.LowLevel;
using HIDrogen.Imports.Linux;
using UnityEngine.InputSystem.Layouts;
using UnityEngine.InputSystem.LowLevel;

namespace PlasticBand.Devices
{
    [InputControlLayout(stateType = typeof(TranslatedRockBandGuitarState), displayName = "Rock Band Guitar for PS3", hideInUI = true)]
    internal class PS3EvdevRockBandGuitar_Sony : EvdevRockBandGuitar<PS3EvdevRockBandGuitar_Sony>
    {
        private byte m_LastWhammy;
        private int m_LastPickupSwitch;

        static PS3EvdevRockBandGuitar_Sony()
        {
            s_GreenFret = input_key_code.BTN_SOUTH;
            s_RedFret = input_key_code.BTN_EAST;
            s_YellowFret = input_key_code.BTN_NORTH;
            s_BlueFret = input_key_code.BTN_WEST;
            s_OrangeFret = input_key_code.BTN_TL;
            s_SoloFlag = input_key_code.BTN_TL_2;

            s_TiltKey = input_key_code.BTN_TR;

            s_Whammy = input_abs_code.ABS_Z;
            s_PickupSwitch = input_abs_code.ABS_RZ;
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
                .WithKey(s_SoloFlag, "solo")
                .WithHat(0, "dpad")
                .WithKey(s_TiltKey, "tilt")
                .WithAbs(s_Whammy, "whammy")
                .WithAbs(s_PickupSwitch, "pickupSwitch");

            // Harmonix Rock Band guitar for PS3
            EvdevLayoutFinder.RegisterStaticLayout<PS3EvdevRockBandGuitar_Sony>(
                mappings,
                new EvdevDeviceMatcher()
                    .WithDriver(EvdevDefinitions.DriverSony)
                    .WithHardwareIds(0x12BA, 0x0200)
            );
        }

        // Whammy and pickup switch have a null value (0x80), which reads as the last non-null value
        protected override unsafe byte ReadWhammy(StateEvent* stateEvent)
        {
            byte whammy = (byte)m_StateHandler.ReadAbs(stateEvent, s_Whammy);
            if (whammy != RockBandGuitarState.kNullValue)
                m_LastWhammy = whammy;
            return m_LastWhammy;
        }

        protected override unsafe sbyte ReadTilt(StateEvent* stateEvent)
            => ReadTiltKey(stateEvent);

        protected override unsafe int ReadPickupSwitch(StateEvent* stateEvent)
        {
            byte rawValue = (byte)m_StateHandler.ReadAbs(stateEvent, s_PickupSwitch);
            int pickupSwitch = RockBandGuitarState.GetPickupSwitchNotch_NullState(rawValue);
            if (pickupSwitch >= 0)
                m_LastPickupSwitch = pickupSwitch;
            return m_LastPickupSwitch;
        }
    }

    [InputControlLayout(stateType = typeof(TranslatedRockBandGuitarState), displayName = "Rock Band Guitar for PS3", hideInUI = true)]
    internal class PS3EvdevRockBandGuitar_Generic : EvdevRockBandGuitar<PS3EvdevRockBandGuitar_Generic>
    {
        private byte m_LastWhammy;
        private int m_LastPickupSwitch;

        static PS3EvdevRockBandGuitar_Generic()
        {
            s_Start = input_key_code.BTN_TR_2;
            s_Select = input_key_code.BTN_TL_2;

            s_GreenFret = input_key_code.BTN_EAST;
            s_RedFret = input_key_code.BTN_C;
            s_YellowFret = input_key_code.BTN_NORTH;
            s_BlueFret = input_key_code.BTN_SOUTH;
            s_OrangeFret = input_key_code.BTN_WEST;
            s_SoloFlag = input_key_code.BTN_TL;

            s_TiltKey = input_key_code.BTN_Z;

            s_Whammy = input_abs_code.ABS_Z;
            s_PickupSwitch = input_abs_code.ABS_RZ;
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
                .WithKey(s_SoloFlag, "solo")
                .WithHat(0, "dpad")
                .WithKey(s_TiltKey, "tilt")
                .WithAbs(s_Whammy, "whammy")
                .WithAbs(s_PickupSwitch, "pickupSwitch");

            // Harmonix Rock Band guitar for PS3
            EvdevLayoutFinder.RegisterStaticLayout<PS3EvdevRockBandGuitar_Generic>(
                mappings,
                new EvdevDeviceMatcher()
                    .WithDriver(EvdevDefinitions.DriverHidGeneric)
                    .WithHardwareIds(0x12BA, 0x0200)
            );
        }

        // Whammy and pickup switch have a null value (0x80), which reads as the last non-null value
        protected override unsafe byte ReadWhammy(StateEvent* stateEvent)
        {
            byte whammy = (byte)m_StateHandler.ReadAbs(stateEvent, s_Whammy);
            if (whammy != RockBandGuitarState.kNullValue)
                m_LastWhammy = whammy;
            return m_LastWhammy;
        }

        protected override unsafe sbyte ReadTilt(StateEvent* stateEvent)
            => ReadTiltKey(stateEvent);

        protected override unsafe int ReadPickupSwitch(StateEvent* stateEvent)
        {
            byte rawValue = (byte)m_StateHandler.ReadAbs(stateEvent, s_PickupSwitch);
            int pickupSwitch = RockBandGuitarState.GetPickupSwitchNotch_NullState(rawValue);
            if (pickupSwitch >= 0)
                m_LastPickupSwitch = pickupSwitch;
            return m_LastPickupSwitch;
        }
    }
}
#endif
