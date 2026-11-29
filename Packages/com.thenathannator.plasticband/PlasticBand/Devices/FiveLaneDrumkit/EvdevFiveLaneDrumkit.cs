#if HIDROGEN_0_6_0_OR_LATER
using HIDrogen.Devices.LowLevel;
using HIDrogen.Imports.Linux;
using PlasticBand.LowLevel;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

namespace PlasticBand.Devices
{
    internal abstract class EvdevFiveLaneDrumkit<TSelf> : FiveLaneDrumkit,
        IStateTranslator<TranslatedFiveLaneState>
        where TSelf : EvdevFiveLaneDrumkit<TSelf>
    {
        protected static input_key_code s_RedPad;
        protected static input_key_code s_YellowCymbal;
        protected static input_key_code s_BluePad;
        protected static input_key_code s_OrangeCymbal;
        protected static input_key_code s_GreenPad;
        protected static input_key_code s_Kick;

        protected static input_abs_code s_RedPadVelocity;
        protected static input_abs_code s_YellowCymbalVelocity;
        protected static input_abs_code s_BluePadVelocity;
        protected static input_abs_code s_OrangeCymbalVelocity;
        protected static input_abs_code s_GreenPadVelocity;
        protected static input_abs_code s_KickVelocity;

        protected static input_abs_code s_PackedVelocity_GreenRed;
        protected static input_abs_code s_Packed_YellowBlue;
        protected static input_abs_code s_Packed_OrangeKick;

        protected static EvdevAxisOption s_PackedVelocity_GreenRed_Options;
        protected static EvdevAxisOption s_Packed_YellowBlue_Options;
        protected static EvdevAxisOption s_Packed_OrangeKick_Options;

        protected EvdevStateHandler m_StateHandler;

        protected override void FinishSetup()
        {
            base.FinishSetup();
            StateTranslator.VerifyDevice(this);

            var capabilities = JsonUtility.FromJson<EvdevCapabilities>(device.description.capabilities);
            m_StateHandler = new EvdevStateHandler(capabilities);
        }

        void IInputStateCallbackReceiver.OnNextUpdate() {}
        void IInputStateCallbackReceiver.OnStateEvent(InputEventPtr eventPtr)
            => StateTranslator.OnStateEvent(this, eventPtr);
        bool IInputStateCallbackReceiver.GetStateOffsetForEvent(InputControl control, InputEventPtr eventPtr, ref uint offset)
            => StateTranslator.GetStateOffsetForEvent(this, control, eventPtr, ref offset);

        InputDevice IStateTranslator.ToDevice() => this;

        public unsafe TranslatedFiveLaneState TranslateStateEvent(StateEvent* stateEvent)
        {
            var hits = ReadHits(stateEvent);
            ReadVelocities(
                stateEvent,
                out UInt7 red, out UInt7 yellow, out UInt7 blue,
                out UInt7 orange, out UInt7 green, out UInt7 kick
            );

            var translated = new TranslatedFiveLaneState()
            {
                redPad = (hits & FiveLanePad.Red) != 0 ? red : UInt7.MinValue,
                yellowCymbal = (hits & FiveLanePad.Yellow) != 0 ? yellow : UInt7.MinValue,
                bluePad = (hits & FiveLanePad.Blue) != 0 ? blue : UInt7.MinValue,
                orangeCymbal = (hits & FiveLanePad.Orange) != 0 ? orange : UInt7.MinValue,
                greenPad = (hits & FiveLanePad.Green) != 0 ? green : UInt7.MinValue,
                kick = (hits & FiveLanePad.Kick) != 0 ? kick : UInt7.MinValue,
            };

            var buttons = TranslatedFiveLaneButtonMask.None;

            // Face buttons; a hit without a velocity is a face button press rather than a pad hit
            if ((hits & FiveLanePad.Green) != 0 && translated.greenPad == 0) buttons |= TranslatedFiveLaneButtonMask.South;
            if ((hits & FiveLanePad.Red) != 0 && translated.redPad == 0) buttons |= TranslatedFiveLaneButtonMask.East;
            if ((hits & FiveLanePad.Blue) != 0 && translated.bluePad == 0) buttons |= TranslatedFiveLaneButtonMask.West;
            if ((hits & FiveLanePad.Yellow) != 0 && translated.yellowCymbal == 0) buttons |= TranslatedFiveLaneButtonMask.North;

            // D-pad
            var hat = ReadDpad(stateEvent);
            if ((hat & EvdevHatValue.Up) != 0) buttons |= TranslatedFiveLaneButtonMask.DpadUp;
            if ((hat & EvdevHatValue.Down) != 0) buttons |= TranslatedFiveLaneButtonMask.DpadDown;
            if ((hat & EvdevHatValue.Left) != 0) buttons |= TranslatedFiveLaneButtonMask.DpadLeft;
            if ((hat & EvdevHatValue.Right) != 0) buttons |= TranslatedFiveLaneButtonMask.DpadRight;

            // Menu/system
            if (m_StateHandler.ReadKey(stateEvent, input_key_code.BTN_START)) buttons |= TranslatedFiveLaneButtonMask.Start;
            if (m_StateHandler.ReadKey(stateEvent, input_key_code.BTN_SELECT)) buttons |= TranslatedFiveLaneButtonMask.Select;
            if (m_StateHandler.ReadKey(stateEvent, input_key_code.BTN_MODE)) buttons |= TranslatedFiveLaneButtonMask.System;

            translated.buttons = (ushort)buttons;
            return translated;
        }

        protected virtual unsafe EvdevHatValue ReadDpad(StateEvent* stateEvent)
            => m_StateHandler.ReadHat(stateEvent, 0);

        protected virtual unsafe FiveLanePad ReadHits(StateEvent* stateEvent)
        {
            var hits = FiveLanePad.None;
            if (m_StateHandler.ReadKey(stateEvent, s_RedPad)) hits |= FiveLanePad.Red;
            if (m_StateHandler.ReadKey(stateEvent, s_YellowCymbal)) hits |= FiveLanePad.Yellow;
            if (m_StateHandler.ReadKey(stateEvent, s_BluePad)) hits |= FiveLanePad.Blue;
            if (m_StateHandler.ReadKey(stateEvent, s_OrangeCymbal)) hits |= FiveLanePad.Orange;
            if (m_StateHandler.ReadKey(stateEvent, s_GreenPad)) hits |= FiveLanePad.Green;
            if (m_StateHandler.ReadKey(stateEvent, s_Kick)) hits |= FiveLanePad.Kick;
            return hits;
        }

        // Kits whose velocities can't be read report every hit at full strength
        protected virtual unsafe void ReadVelocities(
            StateEvent* stateEvent,
            out UInt7 red, out UInt7 yellow, out UInt7 blue,
            out UInt7 orange, out UInt7 green, out UInt7 kick
        )
        {
            red = yellow = blue = orange = green = kick = UInt7.MaxValue;
        }

        protected unsafe void ReadIndividualVelocities(
            StateEvent* stateEvent,
            out UInt7 red, out UInt7 yellow, out UInt7 blue,
            out UInt7 orange, out UInt7 green, out UInt7 kick
        )
        {
            red = UInt7.Clamped(m_StateHandler.ReadAbs(stateEvent, s_RedPadVelocity));
            yellow = UInt7.Clamped(m_StateHandler.ReadAbs(stateEvent, s_YellowCymbalVelocity));
            blue = UInt7.Clamped(m_StateHandler.ReadAbs(stateEvent, s_BluePadVelocity));
            orange = UInt7.Clamped(m_StateHandler.ReadAbs(stateEvent, s_OrangeCymbalVelocity));
            green = UInt7.Clamped(m_StateHandler.ReadAbs(stateEvent, s_GreenPadVelocity));
            kick = UInt7.Clamped(m_StateHandler.ReadAbs(stateEvent, s_KickVelocity));
        }

        protected unsafe void ReadPackedVelocities(
            StateEvent* stateEvent,
            out UInt7 red, out UInt7 yellow, out UInt7 blue,
            out UInt7 orange, out UInt7 green, out UInt7 kick
        )
        {
            int greenRed = m_StateHandler.ReadAbs(stateEvent, s_PackedVelocity_GreenRed);
            int yellowBlue = m_StateHandler.ReadAbs(stateEvent, s_Packed_YellowBlue);
            int orangeKick = m_StateHandler.ReadAbs(stateEvent, s_Packed_OrangeKick);

            if ((s_PackedVelocity_GreenRed_Options & EvdevAxisOption.Inverted) != 0) greenRed = ~greenRed;
            if ((s_Packed_YellowBlue_Options & EvdevAxisOption.Inverted) != 0) yellowBlue = ~yellowBlue;
            if ((s_Packed_OrangeKick_Options & EvdevAxisOption.Inverted) != 0) orangeKick = ~orangeKick;

            red = UInt7.Clamped((greenRed >> 8) & 0xFF);
            yellow = UInt7.Clamped(yellowBlue & 0xFF);
            blue = UInt7.Clamped((yellowBlue >> 8) & 0xFF);
            orange = UInt7.Clamped(orangeKick & 0xFF);
            green = UInt7.Clamped(greenRed & 0xFF);
            kick = UInt7.Clamped((orangeKick >> 8) & 0xFF);
        }
    }
}
#endif
