#if HIDROGEN_0_6_0_OR_LATER
using HIDrogen.Devices.LowLevel;
using HIDrogen.Imports.Linux;
using PlasticBand.LowLevel;
using UnityEngine.InputSystem.Layouts;
using UnityEngine.InputSystem.LowLevel;

namespace PlasticBand.Devices
{
    [InputControlLayout(stateType = typeof(TranslatedTurntableState), displayName = "DJ Hero Turntable for Xbox 360", hideInUI = true)]
    internal class XpadEvdevTurntable : EvdevTurntable<XpadEvdevTurntable>
    {
        static XpadEvdevTurntable()
        {
            s_SouthButton = input_key_code_alt.BTN_A;
            s_EastButton = input_key_code_alt.BTN_B;
            s_WestButton = input_key_code_alt.BTN_X;
            s_NorthButton = input_key_code_alt.BTN_Y;

            s_LeftButtons = input_abs_code.ABS_Z;
            s_RightButtons = input_abs_code.ABS_RZ;

            s_LeftVelocity = input_abs_code.ABS_X;
            s_RightVelocity = input_abs_code.ABS_Y;
            s_Crossfader = input_abs_code.ABS_RY;
            s_EffectsDial = input_abs_code.ABS_RX;
        }

        internal new static void Initialize()
        {
            var xpadMappings = new EvdevDeviceMapping()
                .WithKey(input_key_code.BTN_START, "start")
                .WithKey(input_key_code.BTN_SELECT, "select")
                .WithKey(s_SouthButton, "buttonSouth")
                .WithKey(s_EastButton, "buttonEast")
                .WithKey(s_WestButton, "buttonWest")
                .WithKey(s_NorthButton, "buttonNorth")
                .WithHat(0, "dpad")
                .WithAbs(s_LeftButtons, "leftTableButtons")
                .WithAbs(s_RightButtons, "rightTableButtons")
                .WithAbs(s_LeftVelocity, "leftTableVelocity")
                .WithAbs(s_RightVelocity, "rightTableVelocity")
                .WithAbs(s_Crossfader, "crossfader")
                .WithAbs(s_EffectsDial, "effectsDial");

            // Activision DJ Hero turntable for Xbox 360
            EvdevLayoutFinder.RegisterStaticLayout<XpadEvdevTurntable>(
                xpadMappings,
                new EvdevDeviceMatcher()
                    .WithDriver(EvdevDefinitions.DriverXpad)
                    .WithXusbSubtype(XInputDeviceSubType.Turntable)
            );

            // Santroller V1 devices in XInput mode
            EvdevLayoutFinder.RegisterStaticLayout<XpadEvdevTurntable>(
                xpadMappings,
                SantrollerLayoutFinder.GetEvdevXpadMatcher(XInputDeviceSubType.Turntable, SantrollerDeviceType.DjHeroTurntable)
            );
        }

        protected override unsafe void ReadTableButtons(
            StateEvent* stateEvent,
            out TurntableButton leftButtons,
            out TurntableButton rightButtons
        )
        {
            leftButtons = ReadPlatterBitmask(stateEvent, s_LeftButtons);
            if (m_StateHandler.ReadKey(stateEvent, s_LeftGreen)) leftButtons |= TurntableButton.Green;
            if (m_StateHandler.ReadKey(stateEvent, s_LeftRed)) leftButtons |= TurntableButton.Red;
            if (m_StateHandler.ReadKey(stateEvent, s_LeftBlue)) leftButtons |= TurntableButton.Blue;

            rightButtons = ReadPlatterBitmask(stateEvent, s_RightButtons);
            if (m_StateHandler.ReadKey(stateEvent, s_RightGreen)) rightButtons |= TurntableButton.Green;
            if (m_StateHandler.ReadKey(stateEvent, s_RightRed)) rightButtons |= TurntableButton.Red;
            if (m_StateHandler.ReadKey(stateEvent, s_RightBlue)) rightButtons |= TurntableButton.Blue;
        }

        protected override unsafe void ReadTableVelocity(
            StateEvent* stateEvent,
            out sbyte leftVelocity,
            out sbyte rightVelocity
        )
        {
            leftVelocity = (sbyte)(m_StateHandler.ReadAbs(stateEvent, s_LeftVelocity) >> 8);
            rightVelocity = (sbyte)~(m_StateHandler.ReadAbs(stateEvent, s_RightVelocity) >> 8);
        }

        protected override unsafe sbyte ReadCrossfader(StateEvent* stateEvent)
        {
            return (sbyte)((short)~m_StateHandler.ReadAbs(stateEvent, s_Crossfader) >> 8);
        }

        // 16-bit; the dial wraps around, so it's reinterpreted as unsigned
        protected override unsafe ushort ReadEffectsDial(StateEvent* stateEvent)
        {
            return (ushort)m_StateHandler.ReadAbs(stateEvent, s_EffectsDial);
        }
    }
}
#endif
