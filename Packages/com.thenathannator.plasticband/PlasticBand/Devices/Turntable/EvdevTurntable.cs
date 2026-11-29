#if HIDROGEN_0_6_0_OR_LATER
using HIDrogen.Devices.LowLevel;
using HIDrogen.Imports.Linux;
using PlasticBand.Controls;
using PlasticBand.LowLevel;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

namespace PlasticBand.Devices
{
    internal abstract class EvdevTurntable<TSelf> : Turntable,
        IStateTranslator<TranslatedTurntableState>
        where TSelf : EvdevTurntable<TSelf>
    {
        protected static input_key_code s_SouthButton;
        protected static input_key_code s_EastButton;
        protected static input_key_code s_WestButton;
        protected static input_key_code s_NorthButton;

        protected static input_key_code s_LeftGreen;
        protected static input_key_code s_LeftRed;
        protected static input_key_code s_LeftBlue;
        protected static input_key_code s_RightGreen;
        protected static input_key_code s_RightRed;
        protected static input_key_code s_RightBlue;

        protected static input_abs_code s_LeftButtons;
        protected static input_abs_code s_RightButtons;

        protected static input_abs_code s_LeftVelocity;
        protected static input_abs_code s_RightVelocity;
        protected static input_abs_code s_Crossfader;
        protected static input_abs_code s_EffectsDial;

        protected static EvdevAxisOption s_LeftVelocityOptions;
        protected static EvdevAxisOption s_RightVelocityOptions;
        protected static EvdevAxisOption s_CrossfaderOptions;
        protected static EvdevAxisOption s_EffectsDialOptions;

        protected EvdevStateHandler m_StateHandler;

        private input_absinfo m_LeftVelocityAbs;
        private input_absinfo m_RightVelocityAbs;
        private input_absinfo m_CrossfaderAbs;
        private input_absinfo m_EffectsDialAbs;

        protected override void FinishSetup()
        {
            base.FinishSetup();
            StateTranslator.VerifyDevice(this);

            var capabilities = JsonUtility.FromJson<EvdevCapabilities>(device.description.capabilities);
            m_StateHandler = new EvdevStateHandler(capabilities);

            for (int i = 0; i < capabilities.supportedAbs.Length; i++)
            {
                var abs = capabilities.supportedAbs[i];
                if (abs.code == s_LeftVelocity)
                {
                    m_LeftVelocityAbs = abs.info;
                }
                else if (abs.code == s_RightVelocity)
                {
                    m_RightVelocityAbs = abs.info;
                }
                else if (abs.code == s_Crossfader)
                {
                    m_CrossfaderAbs = abs.info;
                }
                else if (abs.code == s_EffectsDial)
                {
                    m_EffectsDialAbs = abs.info;
                }
            }
        }

        void IInputStateCallbackReceiver.OnNextUpdate() {}
        void IInputStateCallbackReceiver.OnStateEvent(InputEventPtr eventPtr)
            => StateTranslator.OnStateEvent(this, eventPtr);
        bool IInputStateCallbackReceiver.GetStateOffsetForEvent(InputControl control, InputEventPtr eventPtr, ref uint offset)
            => StateTranslator.GetStateOffsetForEvent(this, control, eventPtr, ref offset);

        InputDevice IStateTranslator.ToDevice() => this;

        public unsafe TranslatedTurntableState TranslateStateEvent(StateEvent* stateEvent)
        {
            ReadTableButtons(stateEvent, out var leftButtons, out var rightButtons);
            var tableButtons = leftButtons | rightButtons;

            var buttons = TranslatedTurntableButtonMask.None;

            // Face buttons; platter buttons also press the matching face button, as on the real turntable,
            // so those are dropped while the platter button is held
            if ((tableButtons & TurntableButton.Green) == 0 && m_StateHandler.ReadKey(stateEvent, s_SouthButton))
                buttons |= TranslatedTurntableButtonMask.South;
            if ((tableButtons & TurntableButton.Red) == 0 && m_StateHandler.ReadKey(stateEvent, s_EastButton))
                buttons |= TranslatedTurntableButtonMask.East;
            if ((tableButtons & TurntableButton.Blue) == 0 && m_StateHandler.ReadKey(stateEvent, s_WestButton))
                buttons |= TranslatedTurntableButtonMask.West;
            if (m_StateHandler.ReadKey(stateEvent, s_NorthButton)) buttons |= TranslatedTurntableButtonMask.North_Euphoria;

            // D-pad
            var hat = ReadDpad(stateEvent);
            if ((hat & EvdevHatValue.Up) != 0) buttons |= TranslatedTurntableButtonMask.DpadUp;
            if ((hat & EvdevHatValue.Down) != 0) buttons |= TranslatedTurntableButtonMask.DpadDown;
            if ((hat & EvdevHatValue.Left) != 0) buttons |= TranslatedTurntableButtonMask.DpadLeft;
            if ((hat & EvdevHatValue.Right) != 0) buttons |= TranslatedTurntableButtonMask.DpadRight;

            // Menu/system
            if (m_StateHandler.ReadKey(stateEvent, input_key_code.BTN_START)) buttons |= TranslatedTurntableButtonMask.Start;
            if (m_StateHandler.ReadKey(stateEvent, input_key_code.BTN_SELECT)) buttons |= TranslatedTurntableButtonMask.Select;
            if (m_StateHandler.ReadKey(stateEvent, input_key_code.BTN_MODE)) buttons |= TranslatedTurntableButtonMask.System;

            ReadTableVelocity(stateEvent, out sbyte leftVelocity, out sbyte rightVelocity);

            return new TranslatedTurntableState()
            {
                buttons = (ushort)buttons,
                turntableButtons = (byte)((byte)leftButtons | ((byte)rightButtons << 3)),

                leftTableVelocity = leftVelocity,
                rightTableVelocity = rightVelocity,

                crossfader = ReadCrossfader(stateEvent),
                effectsDial = ReadEffectsDial(stateEvent),
            };
        }

        protected virtual unsafe EvdevHatValue ReadDpad(StateEvent* stateEvent)
        {
            return m_StateHandler.ReadHat(stateEvent, 0);
        }

        protected virtual unsafe void ReadTableButtons(
            StateEvent* stateEvent,
            out TurntableButton leftButtons,
            out TurntableButton rightButtons
        )
        {
            leftButtons = TurntableButton.None;
            if (m_StateHandler.ReadKey(stateEvent, s_LeftGreen)) leftButtons |= TurntableButton.Green;
            if (m_StateHandler.ReadKey(stateEvent, s_LeftRed)) leftButtons |= TurntableButton.Red;
            if (m_StateHandler.ReadKey(stateEvent, s_LeftBlue)) leftButtons |= TurntableButton.Blue;

            rightButtons = TurntableButton.None;
            if (m_StateHandler.ReadKey(stateEvent, s_RightGreen)) rightButtons |= TurntableButton.Green;
            if (m_StateHandler.ReadKey(stateEvent, s_RightRed)) rightButtons |= TurntableButton.Red;
            if (m_StateHandler.ReadKey(stateEvent, s_RightBlue)) rightButtons |= TurntableButton.Blue;
        }

        protected virtual unsafe void ReadTableVelocity(
            StateEvent* stateEvent,
            out sbyte leftVelocity,
            out sbyte rightVelocity
        )
        {
            float left = m_StateHandler.ReadAbsNormalized(stateEvent, s_LeftVelocity, m_LeftVelocityAbs, s_LeftVelocityOptions);
            leftVelocity = (sbyte)IntegerAxisControl.Denormalize(left, sbyte.MinValue, sbyte.MaxValue, 0);

            float right = m_StateHandler.ReadAbsNormalized(stateEvent, s_RightVelocity, m_RightVelocityAbs, s_RightVelocityOptions);
            rightVelocity = (sbyte)IntegerAxisControl.Denormalize(right, sbyte.MinValue, sbyte.MaxValue, 0);
        }

        protected virtual unsafe sbyte ReadCrossfader(StateEvent* stateEvent)
        {
            float normCrossfader = m_StateHandler.ReadAbsNormalized(stateEvent, s_Crossfader, m_CrossfaderAbs, s_CrossfaderOptions);
            return (sbyte)IntegerAxisControl.Denormalize(normCrossfader, sbyte.MinValue, sbyte.MaxValue, 0);
        }

        protected virtual unsafe ushort ReadEffectsDial(StateEvent* stateEvent)
        {
            float normEffectsDial = m_StateHandler.ReadAbsNormalized(stateEvent, s_EffectsDial, m_EffectsDialAbs, s_EffectsDialOptions);
            return (ushort)IntegerAxisControl.Denormalize(normEffectsDial, ushort.MinValue, ushort.MaxValue, ushort.MinValue);
        }

        protected unsafe TurntableButton ReadPlatterBitmask(StateEvent* stateEvent, input_abs_code abs)
        {
            int field = m_StateHandler.ReadAbs(stateEvent, abs);
            var buttons = TurntableButton.None;
            if ((field & 0x01) != 0) buttons |= TurntableButton.Green;
            if ((field & 0x02) != 0) buttons |= TurntableButton.Red;
            if ((field & 0x04) != 0) buttons |= TurntableButton.Blue;
            return buttons;
        }
    }
}
#endif
