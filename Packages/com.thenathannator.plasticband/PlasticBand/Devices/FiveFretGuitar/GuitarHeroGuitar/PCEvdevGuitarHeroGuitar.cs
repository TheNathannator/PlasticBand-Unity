#if HIDROGEN_0_6_0_OR_LATER
using HIDrogen.Devices.LowLevel;
using HIDrogen.Imports.Linux;
using UnityEngine.InputSystem.Layouts;

namespace PlasticBand.Devices
{
    [InputControlLayout(stateType = typeof(TranslatedGuitarHeroGuitarState), displayName = "Guitar Hero Guitar for PC", hideInUI = true)]
    internal class PCEvdevGuitarHeroGuitar : PS3EvdevGuitarHeroGuitar
    {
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
                .WithKey(s_SpPedal, "spPedal")
                .WithHat(0, "dpad")
                .WithAbs(s_Whammy, "whammy")
                .WithAbs(s_Tilt, "tilt")
                .WithAbs(s_TouchFrets, "touchFrets");

            // RedOctane Guitar Hero World Tour Guitar for PC
            EvdevLayoutFinder.RegisterStaticLayout<PCEvdevGuitarHeroGuitar>(
                mappings,
                new EvdevDeviceMatcher().WithHardwareIds(0x1430, 0x474C)
            );
        }
    }
}
#endif
