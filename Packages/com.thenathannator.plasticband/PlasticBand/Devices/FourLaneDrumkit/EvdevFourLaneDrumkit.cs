#if HIDROGEN_0_6_0_OR_LATER
using System;
using HIDrogen.Devices.LowLevel;
using HIDrogen.Imports.Linux;
using PlasticBand.LowLevel;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

namespace PlasticBand.Devices
{
    internal abstract class EvdevFourLaneDrumkit<TSelf> : FourLaneDrumkit,
        IStateTranslator<TranslatedFourLaneState>
        where TSelf : EvdevFourLaneDrumkit<TSelf>
    {
        protected static input_key_code s_South;
        protected static input_key_code s_East;
        protected static input_key_code s_West;
        protected static input_key_code s_North;

        protected static input_key_code s_Red;
        protected static input_key_code s_Yellow;
        protected static input_key_code s_Blue;
        protected static input_key_code s_Green;
        protected static input_key_code s_YellowCymbal;
        protected static input_key_code s_BlueCymbal;
        protected static input_key_code s_GreenCymbal;

        protected static input_key_code s_PadFlag;
        protected static input_key_code s_CymbalFlag;

        protected static input_key_code s_Kick1;
        protected static input_key_code s_Kick2;

        protected static input_abs_code s_RedVelocity;
        protected static input_abs_code s_YellowVelocity;
        protected static input_abs_code s_BlueVelocity;
        protected static input_abs_code s_GreenVelocity;
        protected static input_abs_code s_YellowCymbalVelocity;
        protected static input_abs_code s_BlueCymbalVelocity;
        protected static input_abs_code s_GreenCymbalVelocity;
        protected static EvdevAxisOption s_YellowVelocityOptions;
        protected static EvdevAxisOption s_GreenVelocityOptions;

        protected EvdevStateHandler m_StateHandler;

        private bool m_HasFlags;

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

        public unsafe TranslatedFourLaneState TranslateStateEvent(StateEvent* stateEvent)
        {
            bool south = m_StateHandler.ReadKey(stateEvent, s_South);
            bool east = m_StateHandler.ReadKey(stateEvent, s_East);
            bool west = m_StateHandler.ReadKey(stateEvent, s_West);
            bool north = m_StateHandler.ReadKey(stateEvent, s_North);

            var hat = m_StateHandler.ReadHat(stateEvent, 0);
            bool dpadUp = (hat & EvdevHatValue.Up) != 0;
            bool dpadDown = (hat & EvdevHatValue.Down) != 0;

            var pads = ReadPads(stateEvent);

            var buttons = TranslatedFourLaneButtonMask.None;

            // Face buttons; these are ignored if the corresponding pad/cymbal is also active
            if ((pads & (FourLanePad.GreenPad | FourLanePad.GreenCymbal)) == 0 && south)
                buttons |= TranslatedFourLaneButtonMask.South;
            if ((pads & FourLanePad.RedPad) == 0 && east)
                buttons |= TranslatedFourLaneButtonMask.East;
            if ((pads & (FourLanePad.BluePad | FourLanePad.BlueCymbal)) == 0 && west)
                buttons |= TranslatedFourLaneButtonMask.West;
            if ((pads & (FourLanePad.YellowPad | FourLanePad.YellowCymbal)) == 0 && north)
                buttons |= TranslatedFourLaneButtonMask.North;

            // D-pad
            // Up/down are ignored if cymbals are active, as they're used to distinguish cymbal hits
            if ((pads & (FourLanePad.YellowCymbal | FourLanePad.BlueCymbal | FourLanePad.GreenCymbal)) == 0)
            {
                if (dpadUp) buttons |= TranslatedFourLaneButtonMask.DpadUp;
                if (dpadDown) buttons |= TranslatedFourLaneButtonMask.DpadDown;
            }
            if ((hat & EvdevHatValue.Left) != 0) buttons |= TranslatedFourLaneButtonMask.DpadLeft;
            if ((hat & EvdevHatValue.Right) != 0) buttons |= TranslatedFourLaneButtonMask.DpadRight;

            // Menu
            if (m_StateHandler.ReadKey(stateEvent, input_key_code.BTN_START)) buttons |= TranslatedFourLaneButtonMask.Start;
            if (m_StateHandler.ReadKey(stateEvent, input_key_code.BTN_SELECT)) buttons |= TranslatedFourLaneButtonMask.Select;

            // Kicks
            if (m_StateHandler.ReadKey(stateEvent, s_Kick1)) buttons |= TranslatedFourLaneButtonMask.Kick1;
            if (m_StateHandler.ReadKey(stateEvent, s_Kick2)) buttons |= TranslatedFourLaneButtonMask.Kick2;

            var translated = new TranslatedFourLaneState()
            {
                buttons = (ushort)buttons,
            };
            ReadVelocities(stateEvent, pads, ref translated);
            return translated;
        }

        protected abstract unsafe FourLanePad ReadPads(StateEvent* stateEvent);

        protected virtual unsafe void ReadVelocities(
            StateEvent* stateEvent,
            FourLanePad pads,
            ref TranslatedFourLaneState translated
        )
        {
            // No velocities available; every hit is at full strength
            translated.redPad = (pads & FourLanePad.RedPad) != 0 ? byte.MaxValue : (byte)0;
            translated.yellowPad = (pads & FourLanePad.YellowPad) != 0 ? byte.MaxValue : (byte)0;
            translated.bluePad = (pads & FourLanePad.BluePad) != 0 ? byte.MaxValue : (byte)0;
            translated.greenPad = (pads & FourLanePad.GreenPad) != 0 ? byte.MaxValue : (byte)0;
            translated.yellowCymbal = (pads & FourLanePad.YellowCymbal) != 0 ? byte.MaxValue : (byte)0;
            translated.blueCymbal = (pads & FourLanePad.BlueCymbal) != 0 ? byte.MaxValue : (byte)0;
            translated.greenCymbal = (pads & FourLanePad.GreenCymbal) != 0 ? byte.MaxValue : (byte)0;
        }

        protected unsafe FourLanePad ReadPads_Flags(StateEvent* stateEvent)
        {
            bool redFlag = m_StateHandler.ReadKey(stateEvent, s_Red);
            bool yellowFlag = m_StateHandler.ReadKey(stateEvent, s_Yellow);
            bool blueFlag = m_StateHandler.ReadKey(stateEvent, s_Blue);
            bool greenFlag = m_StateHandler.ReadKey(stateEvent, s_Green);

            var hat = m_StateHandler.ReadHat(stateEvent, 0);
            bool dpadUp = (hat & EvdevHatValue.Up) != 0;
            bool dpadDown = (hat & EvdevHatValue.Down) != 0;

            bool padFlag = m_StateHandler.ReadKey(stateEvent, s_PadFlag);
            bool cymbalFlag = m_StateHandler.ReadKey(stateEvent, s_CymbalFlag);

            return TranslatingFourLaneDrumkit.TranslatePadFlags(
                redFlag, yellowFlag, blueFlag, greenFlag,
                padFlag, cymbalFlag, dpadUp, dpadDown,
                ref m_HasFlags
            );
        }

        protected unsafe FourLanePad ReadPads_Individual(StateEvent* stateEvent)
        {
            var pads = FourLanePad.None;
            if (m_StateHandler.ReadKey(stateEvent, s_Red)) pads |= FourLanePad.RedPad;
            if (m_StateHandler.ReadKey(stateEvent, s_Yellow)) pads |= FourLanePad.YellowPad;
            if (m_StateHandler.ReadKey(stateEvent, s_Blue)) pads |= FourLanePad.BluePad;
            if (m_StateHandler.ReadKey(stateEvent, s_Green)) pads |= FourLanePad.GreenPad;
            if (m_StateHandler.ReadKey(stateEvent, s_YellowCymbal)) pads |= FourLanePad.YellowCymbal;
            if (m_StateHandler.ReadKey(stateEvent, s_BlueCymbal)) pads |= FourLanePad.BlueCymbal;
            if (m_StateHandler.ReadKey(stateEvent, s_GreenCymbal)) pads |= FourLanePad.GreenCymbal;
            return pads;
        }

        protected unsafe void ReadVelocity_Shared(
            StateEvent* stateEvent,
            FourLanePad pads,
            ref TranslatedFourLaneState translated
        )
        {
            byte GetVelocity_Positive(short velocity)
            {
                return (byte)(255 - (byte)(velocity >> 7));
            }

            byte GetVelocity_Negative(short velocity)
            {
                if (velocity == 0)
                    return 255;

                return (byte)(255 - (byte)((~velocity) >> 7));
            }

            // Reads the raw velocity axis value, applying inversion if necessary. Needed since xpad inverts the Y axis.
            int ReadVelocityAxis(input_abs_code abs, EvdevAxisOption options)
            {
                int value = m_StateHandler.ReadAbs(stateEvent, abs);
                return (options & EvdevAxisOption.Inverted) != 0 ? ~value : value;
            }

            // Pad+cymbal hits of the same color will put the cymbal hit's velocity onto the red velocity axis
            void FixCymbalVelocity(FourLanePad readPads, FourLanePad colorPads, ref byte redVelocity, ref byte cymbalVelocity)
            {
                if ((readPads & colorPads) == colorPads)
                {
                    cymbalVelocity = redVelocity;
                    redVelocity = 0;
                }
            }

            byte redVel = GetVelocity_Positive((short)m_StateHandler.ReadAbs(stateEvent, s_RedVelocity));
            byte yellowVel = GetVelocity_Negative((short)ReadVelocityAxis(s_YellowVelocity, s_YellowVelocityOptions));
            byte blueVel = GetVelocity_Positive((short)m_StateHandler.ReadAbs(stateEvent, s_BlueVelocity));
            byte greenVel = GetVelocity_Negative((short)ReadVelocityAxis(s_GreenVelocity, s_GreenVelocityOptions));

            FixCymbalVelocity(pads, FourLanePad.YellowPad | FourLanePad.YellowCymbal, ref redVel, ref yellowVel);
            FixCymbalVelocity(pads, FourLanePad.BluePad | FourLanePad.BlueCymbal, ref redVel, ref blueVel);
            FixCymbalVelocity(pads, FourLanePad.GreenPad | FourLanePad.GreenCymbal, ref redVel, ref greenVel);

            translated.redPad = (pads & FourLanePad.RedPad) != 0 ? Math.Max(redVel, (byte)1) : (byte)0;
            translated.yellowPad = (pads & FourLanePad.YellowPad) != 0 ? Math.Max(yellowVel, (byte)1) : (byte)0;
            translated.bluePad = (pads & FourLanePad.BluePad) != 0 ? Math.Max(blueVel, (byte)1) : (byte)0;
            translated.greenPad = (pads & FourLanePad.GreenPad) != 0 ? Math.Max(greenVel, (byte)1) : (byte)0;

            translated.yellowCymbal = (pads & FourLanePad.YellowCymbal) != 0 ? Math.Max(yellowVel, (byte)1) : (byte)0;
            translated.blueCymbal = (pads & FourLanePad.BlueCymbal) != 0 ? Math.Max(blueVel, (byte)1) : (byte)0;
            translated.greenCymbal = (pads & FourLanePad.GreenCymbal) != 0 ? Math.Max(greenVel, (byte)1) : (byte)0;
        }

        protected unsafe void ReadVelocity_Individual(
            StateEvent* stateEvent,
            FourLanePad _pads,
            ref TranslatedFourLaneState translated
        )
        {
            translated.redPad = (byte)m_StateHandler.ReadAbs(stateEvent, input_abs_code.ABS_Y);
            translated.yellowPad = (byte)m_StateHandler.ReadAbs(stateEvent, input_abs_code.ABS_RX);
            translated.bluePad = (byte)m_StateHandler.ReadAbs(stateEvent, input_abs_code.ABS_RY);
            translated.greenPad = (byte)m_StateHandler.ReadAbs(stateEvent, input_abs_code.ABS_X);
            translated.yellowCymbal = (byte)m_StateHandler.ReadAbs(stateEvent, input_abs_code.ABS_RZ);
            translated.blueCymbal = (byte)m_StateHandler.ReadAbs(stateEvent, input_abs_code.ABS_THROTTLE);
            translated.greenCymbal = (byte)m_StateHandler.ReadAbs(stateEvent, input_abs_code.ABS_Z);
        }
    }
}
#endif
