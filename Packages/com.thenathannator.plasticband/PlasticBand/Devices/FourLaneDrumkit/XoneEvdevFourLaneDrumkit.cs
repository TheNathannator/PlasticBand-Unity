#if HIDROGEN_0_6_0_OR_LATER
using HIDrogen.Devices.LowLevel;
using HIDrogen.Imports.Linux;
using UnityEngine.InputSystem.Layouts;
using UnityEngine.InputSystem.LowLevel;

namespace PlasticBand.Devices
{
    [InputControlLayout(stateType = typeof(TranslatedFourLaneState), displayName = "Rock Band Drumkit for Xbox One", hideInUI = true)]
    internal class XoneEvdevFourLaneDrumkit : EvdevFourLaneDrumkit<XoneEvdevFourLaneDrumkit>
    {
        static XoneEvdevFourLaneDrumkit()
        {
            s_South = input_key_code_alt.BTN_A;
            s_East = input_key_code_alt.BTN_B;
            // the drumkit driver swaps X and Y for no reason...
            // this is just outright wrong but we gotta put up with it
            // https://github.com/dlundqvist/xone/blob/62b42ed95944578c5c52912436259eec57b490e7/driver/madcatz_glam.c#L18
            s_West = input_key_code_alt.BTN_Y;
            s_North = input_key_code_alt.BTN_X;

            s_Red = input_key_code.BTN_TRIGGER_HAPPY_3;
            s_Yellow = input_key_code.BTN_TRIGGER_HAPPY_4;
            s_Blue = input_key_code.BTN_TRIGGER_HAPPY_5;
            s_Green = input_key_code.BTN_TRIGGER_HAPPY_6;
            s_YellowCymbal = input_key_code.BTN_TRIGGER_HAPPY_7;
            s_BlueCymbal = input_key_code.BTN_TRIGGER_HAPPY_8;
            s_GreenCymbal = input_key_code.BTN_TRIGGER_HAPPY_9;

            s_Kick1 = input_key_code.BTN_TRIGGER_HAPPY_1;
            s_Kick2 = input_key_code.BTN_TRIGGER_HAPPY_2;
        }

        internal new static void Initialize()
        {
            var mappings = new EvdevDeviceMapping()
                .WithKey(input_key_code.BTN_START, "start")
                .WithKey(input_key_code.BTN_SELECT, "select")
                .WithHat(0, "dpad")
                .WithKey(s_South, "buttonSouth")
                .WithKey(s_East, "buttonEast")
                .WithKey(s_West, "buttonWest")
                .WithKey(s_North, "buttonNorth")
                .WithKey(s_Red, "redPad")
                .WithKey(s_Yellow, "yellowPad")
                .WithKey(s_Blue, "bluePad")
                .WithKey(s_Green, "greenPad")
                .WithKey(s_YellowCymbal, "yellowCymbal")
                .WithKey(s_BlueCymbal, "blueCymbal")
                .WithKey(s_GreenCymbal, "greenCymbal")
                .WithKey(s_Kick1, "kick1")
                .WithKey(s_Kick2, "kick2");

            // MadCatz Rock Band 4 drumkit for Xbox One
            EvdevLayoutFinder.RegisterStaticLayout<XoneEvdevFourLaneDrumkit>(
                mappings,
                new EvdevDeviceMatcher().WithDriver(EvdevDefinitions.DriverXoneMadCatzDrumkit)
            );
        }

        // Pads and cymbals are reported individually, but xone only reports whether each was hit
        protected override unsafe FourLanePad ReadPads(StateEvent* stateEvent)
            => ReadPads_Individual(stateEvent);
    }
}
#endif
