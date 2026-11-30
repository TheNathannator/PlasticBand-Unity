using System.Runtime.InteropServices;
using PlasticBand.Controls;
using PlasticBand.LowLevel;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Layouts;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.InputSystem.Utilities;

// PlasticBand reference doc:
// https://github.com/TheNathannator/PlasticBand/blob/main/Docs/Instruments/4-Lane%20Drums/Xbox%20360.md

namespace PlasticBand.Devices
{
    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    internal struct XInputFourLaneDrumkitState : IFourLaneDrumkitState_FlagButtons,
        IFourLaneDrumkitState_SharedVelocities
    {
        public FourCC format => XInputGamepad.Format;

        public XInputButton buttons;

        private unsafe fixed byte unused[2];

        public short redVelocity;
        public short yellowVelocity;
        public short blueVelocity;
        public short greenVelocity;

        public bool green_south
        {
            get => (buttons & XInputButton.A) != 0;
            set => buttons.SetBit(XInputButton.A, value);
        }

        public bool red_east
        {
            get => (buttons & XInputButton.B) != 0;
            set => buttons.SetBit(XInputButton.B, value);
        }

        public bool blue_west
        {
            get => (buttons & XInputButton.X) != 0;
            set => buttons.SetBit(XInputButton.X, value);
        }

        public bool yellow_north
        {
            get => (buttons & XInputButton.Y) != 0;
            set => buttons.SetBit(XInputButton.Y, value);
        }

        public bool kick1
        {
            get => (buttons & XInputButton.LeftShoulder) != 0;
            set => buttons.SetBit(XInputButton.LeftShoulder, value);
        }

        public bool kick2
        {
            get => (buttons & XInputButton.LeftThumb) != 0;
            set => buttons.SetBit(XInputButton.LeftThumb, value);
        }

        public bool start
        {
            get => (buttons & XInputButton.Start) != 0;
            set => buttons.SetBit(XInputButton.Start, value);
        }

        public bool select
        {
            get => (buttons & XInputButton.Back) != 0;
            set => buttons.SetBit(XInputButton.Back, value);
        }

        public bool pad
        {
            get => (buttons & XInputButton.RightThumb) != 0;
            set => buttons.SetBit(XInputButton.RightThumb, value);
        }

        public bool cymbal
        {
            get => (buttons & XInputButton.RightShoulder) != 0;
            set => buttons.SetBit(XInputButton.RightShoulder, value);
        }


        public bool dpadUp
        {
            get => (buttons & XInputButton.DpadUp) != 0;
            set => buttons.SetBit(XInputButton.DpadUp, value);
        }

        public bool dpadDown
        {
            get => (buttons & XInputButton.DpadDown) != 0;
            set => buttons.SetBit(XInputButton.DpadDown, value);
        }

        public bool dpadLeft
        {
            get => (buttons & XInputButton.DpadLeft) != 0;
            set => buttons.SetBit(XInputButton.DpadLeft, value);
        }

        public bool dpadRight
        {
            get => (buttons & XInputButton.DpadRight) != 0;
            set => buttons.SetBit(XInputButton.DpadRight, value);
        }

        byte IFourLaneDrumkitState_SharedVelocities.redVelocity
        {
            get => GetVelocity_Positive(redVelocity);
            set => redVelocity = SetVelocity_Positive(value);
        }

        byte IFourLaneDrumkitState_SharedVelocities.yellowVelocity
        {
            get => GetVelocity_Negative(yellowVelocity);
            set => yellowVelocity = SetVelocity_Negative(value);
        }

        byte IFourLaneDrumkitState_SharedVelocities.blueVelocity
        {
            get => GetVelocity_Positive(blueVelocity);
            set => blueVelocity = SetVelocity_Positive(value);
        }

        byte IFourLaneDrumkitState_SharedVelocities.greenVelocity
        {
            get => GetVelocity_Negative(greenVelocity);
            set => greenVelocity = SetVelocity_Negative(value);
        }

        internal static byte GetVelocity_Positive(short velocity)
        {
            // Positive uses 0 for hardest hit, and 32767 for softest
            return (byte)IntegerAxisControl.Convert(
                velocity,
                short.MaxValue, 0, short.MaxValue,
                byte.MinValue, byte.MaxValue, 0
            );
        }

        internal static byte GetVelocity_Negative(short velocity)
        {
            // Negative uses -1 for hardest hit, and -32768 for softest
            return (byte)IntegerAxisControl.Convert(
                velocity,
                short.MinValue, -1, short.MinValue,
                byte.MinValue, byte.MaxValue, 0
            );
        }

        internal static short SetVelocity_Positive(byte value)
        {
            // For unit tests: pass through 0 so that a neutral state
            // can be achieved by setting velocity to 0
            if (value == 0)
            {
                return 0;
            }

            return (short)IntegerAxisControl.Convert(
                value,
                byte.MinValue, byte.MaxValue, 0,
                short.MaxValue, 0, short.MaxValue
            );
        }

        internal static short SetVelocity_Negative(byte value)
        {
            // For unit tests: pass through 0 so that a neutral state
            // can be achieved by setting velocity to 0
            if (value == 0)
            {
                return 0;
            }

            return (short)IntegerAxisControl.Convert(
                value,
                byte.MinValue, byte.MaxValue, 0,
                short.MinValue, -1, short.MinValue
            );
        }
    }

    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    internal struct XInputFourLaneDrumkitLayout : IInputStateTypeInfo
    {
        public FourCC format => TranslatedFourLaneState.Format;

        [InputControl(name = "buttonSouth", layout = "Button", bit = (int)TranslatedFourLaneButton.South, displayName = "A")]
        [InputControl(name = "buttonEast", layout = "Button", bit = (int)TranslatedFourLaneButton.East, displayName = "B")]
        [InputControl(name = "buttonWest", layout = "Button", bit = (int)TranslatedFourLaneButton.West, displayName = "X")]
        [InputControl(name = "buttonNorth", layout = "Button", bit = (int)TranslatedFourLaneButton.North, displayName = "Y")]

        [InputControl(name = "select", layout = "Button", bit = (int)TranslatedFourLaneButton.Select, displayName = "Back")]
        public TranslatedFourLaneState state;
    }

    [InputControlLayout(stateType = typeof(XInputFourLaneDrumkitLayout), displayName = "XInput Rock Band Drumkit")]
    internal class XInputFourLaneDrumkit : TranslatingFourLaneDrumkit_Flags<XInputFourLaneDrumkitState>
    {
        internal new static void Initialize()
        {
            // XInput RB drumkits share a subtype with XInput GH drumkits, so additional differentiation is needed.
            // RB drumkits have the Force Feedback flag set in their capabilities, while GH drumkits do not.
            // Additionally, GH drumkits constantly hold the right stick press input; however, differentiating
            // based on this is cumbersome in the Unity input system, and using capabilities is more reliable anyways.

            // MadCatz Rock Band Drumkit for Xbox 360 (all models)
            // MadCatz Rock Band 3 MIDI Pro Adapter for Xbox 360 (Drums mode)
            XInputLayoutFinder.RegisterLayout<XInputFourLaneDrumkit>(
                XInputDeviceSubType.DrumKit
            );

            // Additional known hardware IDs:

            // MadCatz Rock Band Drumkit 1 for Xbox 360
            // Needed since these drumkits do *not* set the Force Feedback flag.
            // Uses all 0s for its axis capabilities.
            XInputLayoutFinder.RegisterLayout<XInputFourLaneDrumkit>(
                XInputDeviceSubType.DrumKit, 0, 0, 0
            );

            // ION Drum Rocker for Xbox 360
            // No longer needed, but kept for posterity and reliability.
            // Previously, GH and RB kits were differentiated by right stick press; however,
            // the Drum Rocker will constantly hold right stick press when a kick pedal is plugged in.
            XInputLayoutFinder.RegisterLayout<XInputFourLaneDrumkit>(
                XInputDeviceSubType.DrumKit, 0x15E4, 0x0130
            );
        }
    }
}
