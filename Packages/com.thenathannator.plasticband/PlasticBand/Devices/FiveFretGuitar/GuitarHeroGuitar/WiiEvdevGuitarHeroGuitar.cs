#if HIDROGEN_0_6_0_OR_LATER
using System;
using HIDrogen.Devices.LowLevel;
using HIDrogen.Imports.Linux;
using UnityEngine.InputSystem.Layouts;
using UnityEngine.InputSystem.LowLevel;

namespace PlasticBand.Devices
{
    [InputControlLayout(stateType = typeof(TranslatedGuitarHeroGuitarState), displayName = "Guitar Hero Guitar for Wii", hideInUI = true)]
    internal class WiiEvdevGuitarHeroGuitar : EvdevGuitarHeroGuitar<WiiEvdevGuitarHeroGuitar>
    {
        static WiiEvdevGuitarHeroGuitar()
        {
            s_GreenFret = input_key_code.BTN_1;
            s_RedFret = input_key_code.BTN_2;
            s_YellowFret = input_key_code.BTN_3;
            s_BlueFret = input_key_code.BTN_4;
            s_OrangeFret = input_key_code.BTN_5;
            s_SpPedal = default; // No star power pedal

            s_Whammy = input_abs_code.ABS_HAT1X;
            s_Tilt = default; // No tilt
            s_TouchFrets = input_abs_code.ABS_HAT0X;
        }

        internal new static void Initialize()
        {
            var mappings = new EvdevDeviceMapping()
                .WithKey(input_key_code.BTN_START, "start")
                .WithKey(input_key_code.BTN_SELECT, "select")
                .WithKey(s_GreenFret, "greenFret")
                .WithKey(s_RedFret, "redFret")
                .WithKey(s_YellowFret, "yellowFret")
                .WithKey(s_BlueFret, "blueFret")
                .WithKey(s_OrangeFret, "orangeFret")
                .WithHat(0, "dpad")
                .WithAbs(s_Whammy, "whammy")
                .WithAbs(s_TouchFrets, "touchBar");

            // All Wii Remote extensions share the Wii Remote's IDs, so they're told apart by hid-wiimote's device name

            // Nintendo Wii Remote
            EvdevLayoutFinder.RegisterStaticLayout<WiiEvdevGuitarHeroGuitar>(
                mappings,
                new EvdevDeviceMatcher()
                    .WithHardwareIds(0x057E, 0x0306)
                    .WithProduct("Nintendo Wii Remote Guitar")
            );

            // Nintendo Wii Remote (Wii MotionPlus Inside)
            EvdevLayoutFinder.RegisterStaticLayout<WiiEvdevGuitarHeroGuitar>(
                mappings,
                new EvdevDeviceMatcher()
                    .WithHardwareIds(0x057E, 0x0330)
                    .WithProduct("Nintendo Wii Remote Guitar")
            );
        }

        protected override unsafe byte ReadWhammy(StateEvent* stateEvent)
        {
            int whammy = m_StateHandler.ReadAbs(stateEvent, s_Whammy);
            // wiimote driver sends raw value, so we have to scale it up
            return (byte)(Math.Min(Math.Max(whammy, 0), 0x0F) * byte.MaxValue / 0x0F);
        }

        protected override unsafe sbyte ReadTilt(StateEvent* stateEvent) => 0;

        protected override unsafe FiveFret ReadTouchFrets(StateEvent* stateEvent)
        {
            int touchBar = m_StateHandler.ReadAbs(stateEvent, s_TouchFrets);
            // wiimote driver sends raw value, so we have to map
            byte rawTouchBar = (byte)((touchBar & 0x1F) << 3);
            return TranslatingGuitarHeroGuitar.s_WtTouchFrets[(rawTouchBar & 0xF0) >> 4];
        }
    }
}
#endif
