using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using NUnit.Framework.Constraints;
using NUnit.Framework.Internal;
using PlasticBand.LowLevel;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using UnityEngine.InputSystem.HID;
using UnityEngine.InputSystem.Layouts;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.InputSystem.Utilities;

namespace PlasticBand.Tests
{
    public enum AxisMode
    {
        Signed,
        Unsigned,
        Button
    }

    public abstract class PlasticBandTestFixture<TDevice> : InputTestFixture
        where TDevice : InputDevice
    {
        public delegate void SetButtonAction<TState>(ref TState state, bool pressed)
            where TState : unmanaged, IInputStateTypeInfo;

        public delegate void SetAxisAction<TState>(ref TState state, float value)
            where TState : unmanaged, IInputStateTypeInfo;

        public delegate void SetStickAction<TState>(ref TState state, float x, float y)
            where TState : unmanaged, IInputStateTypeInfo;

        public delegate void AssertAxisValueAction(AxisControl axis, Func<AxisControl, float> getValue,
            float value, float epsilon);

        public override void Setup()
        {
            base.Setup();

            // The input test fixture resets the input system, so we must re-initialize everything here
            Initialization.Initialize();
        }

        [Test]
        public void CanCreate() => Assert.DoesNotThrow(() => CreateAndRun((device) => {}));

        [Test]
        public void MatchesExpectedDescriptions() => CheckExpectedDescriptions();

        protected abstract void CheckExpectedDescriptions();

        [Test]
        public void AllControlPropertiesSet() => CreateAndRun((device) =>
        {
            foreach (var property in device.GetType().GetProperties(BindingFlags.Instance | BindingFlags.Public))
            {
                // Search for InputControl-returning properties
                if (!property.PropertyType.IsSubclassOf(typeof(InputControl)))
                    continue;

                // Ignore the `parent` property and any indexers
                string name = property.Name;
                if (name == nameof(InputDevice.parent) || name == "Item")
                    continue;

                // Ensure the returned control is not null
                var control = property.GetMethod.Invoke(device, null);
                Assert.That(control, Is.Not.Null, $"Control {name} on device {device} is not set!");
            }
        });

        public void CreateAndRun(Action<TDevice> action)
        {
            var device = InputSystem.AddDevice(typeof(TDevice).Name);
            try
            {
                if (!(device is TDevice tDevice))
                {
                    Assert.Fail($"Expected device of type {typeof(TDevice)}, but got {device.GetType()} instead!");
                    return;
                }

                InitializeDevice(tDevice);
                action(tDevice);
            }
            finally
            {
                InputSystem.RemoveDevice(device);
            }
        }

        protected virtual void InitializeDevice(TDevice device) { }

        public void AssertDescriptionMatches(InputDeviceDescription description)
        {
            var device = InputSystem.AddDevice(description);
            try
            {
                Assert.That(device, Is.TypeOf<TDevice>(), $"'{description}' did not match the correct kind of device!");
            }
            finally
            {
                InputSystem.RemoveDevice(device);
            }
        }

        public void AssertHidMatch(
            ushort vendorId,
            ushort productId,
            bool reportId,
            string manufacturer = null,
            string productName = null,
            ushort? revision = null,
            HID.UsagePage usagePage = HID.UsagePage.GenericDesktop,
            ushort usage = (int)HID.GenericDesktop.Gamepad
        )
        {
            AssertDescriptionMatches(new InputDeviceDescription()
            {
                interfaceName = "HID",
                manufacturer = manufacturer,
                product = productName,
                version = revision?.ToString(),
                capabilities = JsonUtility.ToJson(new HID.HIDDeviceDescriptor()
                {
                    vendorId = vendorId,
                    productId = productId,
                    usage = usage,
                    usagePage = usagePage,

                    // for report ID testing
                    elements = new HID.HIDElementDescriptor[]
                    {
                        new HID.HIDElementDescriptor()
                        {
                            reportType = HID.HIDReportType.Input,
                            reportOffsetInBits = reportId ? 8 : 0,
                        }
                    },
                }),
            });
        }

        internal void AssertXInputMatch(
            XInputDeviceSubType subType,
            XInputDeviceFlags flags = XInputDeviceFlags.None,
            ushort vendorId = 0xFFC0,
            ushort productId = 0xFFC0,
            ushort revision = 0xFFC0
        )
        {
            AssertDescriptionMatches(new InputDeviceDescription()
            {
                interfaceName = "XInput",
                capabilities = JsonUtility.ToJson(new XInputCapabilities()
                {
                    type = XInputDeviceType.Gamepad,
                    subType = subType,
                    flags = flags,
                    gamepad = new XInputGamepad()
                    {
                        buttons = // 0xF7FF
                            XInputButton.DpadUp |
                            XInputButton.DpadDown |
                            XInputButton.DpadLeft |
                            XInputButton.DpadRight |
                            XInputButton.Start |
                            XInputButton.Back |
                            XInputButton.LeftThumb |
                            XInputButton.RightThumb |
                            XInputButton.LeftShoulder |
                            XInputButton.RightShoulder |
                            XInputButton.A |
                            XInputButton.B |
                            XInputButton.X |
                            XInputButton.Y,
                        leftTrigger = 0xFF,
                        rightTrigger = 0xFF,
                        leftStickX = (short)vendorId,
                        leftStickY = (short)productId,
                        rightStickX = (short)revision,
                        rightStickY = unchecked((short)0xFFC0),
                    },
                    vibration = new XInputVibration()
                    {
                        leftMotor = 0,
                        rightMotor = 0,
                    },
                }),
            });
        }

        internal void AssertSantrollerHidMatch(SantrollerHIDProtocol protocol, SantrollerDeviceType deviceType,
            SantrollerCapabilities capabilities = SantrollerCapabilities.None)
        {
            // V1 devices match their layouts directly, V2 devices are created through the adapter
            if (protocol == SantrollerHIDProtocol.V1)
            {
                AssertHidMatch(SantrollerLayoutFinder.VendorID, SantrollerLayoutFinder.ProductID, false,
                    revision: (ushort)SantrollerLayoutFinder.GetRevisionValue(deviceType));
                return;
            }

            AssertDescriptionMatches(SantrollerLayoutFinder.GetHIDDescription(new InputDeviceDescription(),
                protocol, deviceType, capabilities));
        }

        public void AssertGameInputMatch(ushort vendorId, ushort productId)
        {
            AssertDescriptionMatches(new InputDeviceDescription()
            {
                interfaceName = "GameInput",
                capabilities = $"{{\"vendorId\":{vendorId},\"productId\":{productId}}}",
            });
        }

        public static void AssertEventUpdate<TState>(InputDevice device, TState state,
            Action<InputEventPtr> onInputEvent, Action onAfterUpdate = null)
            where TState : unmanaged, IInputStateTypeInfo
        {
            // Input event assert
            using (InputSystem.onEvent
                .ForDevice(device)
                .Where((eventPtr) => eventPtr.IsA<StateEvent>() || eventPtr.IsA<DeltaStateEvent>())
                .Assert(onInputEvent))
            {
                InputSystem.QueueStateEvent(device, state);
                InputSystem.Update();
            }

            // Post-update assert
            onAfterUpdate?.Invoke();
        }

        public static void AssertDefaultState(InputDevice device)
        {
            foreach (var control in device.allControls)
            {
                AssertDefaultState(control);
            }
        }

        public static void AssertDefaultState<TState>(InputDevice device, TState state)
            where TState : unmanaged, IInputStateTypeInfo
        {
            void UpdateAssert() => AssertDefaultState(device);

            void EventAssert(InputEventPtr eventPtr)
            {
                foreach (var control in device.allControls)
                {
                    AssertDefaultState(control, eventPtr);
                }
            }

            AssertEventUpdate(device, state, EventAssert, UpdateAssert);
        }

        private static void AssertDefaultState(InputControl control)
        {
            // TODO: Ideally this would be reading the unprocessed value for a more informative assert message,
            // but the non-generic InputControl does not have `ReadUnprocessedValueAsObject`
            AssertDefaultState(
                control,
                control.CheckStateIsAtDefault(),
                control.ReadValueAsObject()
            );
        }

        private static unsafe void AssertDefaultState(InputControl control, InputEventPtr eventPtr)
        {
            // TODO: same note as above
            AssertDefaultState(
                control,
                control.CheckStateIsAtDefault(control.GetStatePtrFromStateEvent(eventPtr)),
                control.ReadValueFromEventAsObject(eventPtr)
            );
        }

        private static void AssertDefaultState(InputControl control, bool success, object actualValue)
        {
            if (!success)
            {
                var defaultValue = control.ReadDefaultValueAsObject();

                var messageWriter = new TextMessageWriter($"Expected control {control} to be in its default state");
                new ConstraintResult(Is.EqualTo(defaultValue), actualValue, false).WriteMessageTo(messageWriter);
                throw new AssertionException(messageWriter.ToString());
            }
        }

        private static bool ControlSharesState(InputControl control, InputControl relative)
        {
            uint controlStart = (control.stateBlock.byteOffset * 8) + control.stateBlock.bitOffset;
            uint controlEnd = controlStart + control.stateBlock.sizeInBits;
            uint relativeOffset = (relative.stateBlock.byteOffset * 8) + relative.stateBlock.bitOffset;
            return relativeOffset >= controlStart && relativeOffset < controlEnd;
        }

        public static new void AssertButtonPress<TState>(InputDevice device, TState state, params ButtonControl[] buttons)
            where TState : unmanaged, IInputStateTypeInfo
        {
            AssertButtonPress(device, state, null, buttons);
        }

        public static void AssertButtonPress<TState>(InputDevice device, TState state, string context, params ButtonControl[] buttons)
            where TState : unmanaged, IInputStateTypeInfo
        {
            void UpdateAssert() => AssertButton(
                (button) => button.isPressed,
                (control) => AssertDefaultState(control)
            );
            void EventAssert(InputEventPtr eventPtr) => AssertButton(
                (button) => button.IsPressedInEvent(eventPtr),
                (control) => AssertDefaultState(control, eventPtr)
            );

            AssertEventUpdate(device, state, EventAssert, UpdateAssert);

            void AssertButton(Func<ButtonControl, bool> getPressed, Action<InputControl> assertDefault)
            {
                foreach (var control in device.allControls)
                {
                    if (!(control is ButtonControl button))
                    {
                        if (!Array.Exists(buttons, (c) => ControlSharesState(control, c)))
                        {
                            assertDefault(control);
                        }
                        continue;
                    }

                    string message;
                    IResolveConstraint constraint;
                    if (buttons.Contains(button))
                    {
                        message = $"Expected button {button} to be pressed";
                        constraint = Is.True;
                    }
                    else
                    {
                        message = $"Expected button {button} to NOT be pressed";
                        constraint = Is.False;
                    }

                    if (context != null)
                    {
                        message += $" {context}";
                    }

                    Assert.That(getPressed(button), constraint, message);
                }
            }
        }

        public static void AssertButtonValue<TState>(InputDevice device, TState state,
            float value, float epsilon, params ButtonControl[] buttons)
            where TState : unmanaged, IInputStateTypeInfo
        {
            void UpdateAssert() => AssertButton(
                (button) => button.isPressed,
                (button) => button.ReadUnprocessedValue(),
                (control) => AssertDefaultState(control)
            );
            void EventAssert(InputEventPtr eventPtr) => AssertButton(
                (button) => button.IsPressedInEvent(eventPtr),
                (button) => button.ReadUnprocessedValueFromEvent(eventPtr),
                (control) => AssertDefaultState(control, eventPtr)
            );

            AssertEventUpdate(device, state, EventAssert, UpdateAssert);

            void AssertButton(
                Func<ButtonControl, bool> getPressed,
                Func<ButtonControl, float> getValue,
                Action<InputControl> assertDefault
            )
            {
                foreach (var control in device.allControls)
                {
                    if (!(control is ButtonControl button))
                    {
                        if (!Array.Exists(buttons, (c) => ControlSharesState(control, c)))
                        {
                            assertDefault(control);
                        }
                        continue;
                    }

                    if (buttons.Contains(button))
                    {
                        Assert.That(getValue(button), Is.InRange(value - epsilon, value + epsilon), $"Value for button '{button}' is not in range!");
                        if (value >= button.pressPointOrDefault)
                            Assert.That(getPressed(button), Is.True, $"Expected button {button} to be pressed");
                        else
                            Assert.That(getPressed(button), Is.False, $"Expected button {button} to NOT be pressed");
                    }
                    else
                    {
                        Assert.That(getPressed(button), Is.False, $"Expected button {button} to NOT be pressed");
                        float defaultValue = button.ReadDefaultValue();
                        Assert.That(getValue(button), Is.InRange(defaultValue - epsilon, defaultValue + epsilon), $"Expected default value for button '{button}'!");
                    }
                }
            }
        }

        public delegate void AssertMaskAction<TMask>(TMask result, TMask expected, Func<ButtonControl, bool> getPressed);

        /// <summary>
        /// Asserts the state of buttons across both input events and post-update properties.
        /// </summary>
        public static void AssertButtonMask<TState, TMask>(InputDevice device, TState state,
            TMask targetMask, Func<TMask> getMask, Func<InputEventPtr, TMask> getMaskFromEvent,
            AssertMaskAction<TMask> assertMask)
            where TState : unmanaged, IInputStateTypeInfo
        {
            void UpdateAssert() => assertMask(getMask(), targetMask, (button) => button.isPressed);
            void EventAssert(InputEventPtr eventPtr)
                => assertMask(getMaskFromEvent(eventPtr), targetMask, (button) => button.IsPressedInEvent(eventPtr));

            AssertEventUpdate(device, state, EventAssert, UpdateAssert);
        }

        public static void AssertAxisValue<TState>(InputDevice device, TState state,
            float value, float epsilon, params AxisControl[] axes)
            where TState : unmanaged, IInputStateTypeInfo
        {
            void UpdateAssert() => AssertAxis(
                (axis) => axis.ReadUnprocessedValue(),
                (control) => AssertDefaultState(control)
            );
            void EventAssert(InputEventPtr eventPtr) => AssertAxis(
                (axis) => axis.ReadUnprocessedValueFromEvent(eventPtr),
                (control) => AssertDefaultState(control, eventPtr)
            );

            AssertEventUpdate(device, state, EventAssert, UpdateAssert);

            void AssertAxis(Func<AxisControl, float> getValue, Action<InputControl> assertDefault)
            {
                foreach (var control in device.allControls)
                {
                    if (!(control is AxisControl axis))
                    {
                        if (!Array.Exists(axes, (c) => ControlSharesState(control, c)))
                        {
                            assertDefault(control);
                        }
                        continue;
                    }

                    if (axes.Contains(axis))
                    {
                        AssertAxisValue(axis, getValue, value, epsilon);
                    }
                    else
                    {
                        AssertAxisIsDefault(axis, getValue);
                    }
                }
            }
        }

        public static void AssertAxisValues<TState>(InputDevice device, TState state,
            float epsilon, (AxisControl axis, float value)[] axes)
            where TState : unmanaged, IInputStateTypeInfo
        {
            void UpdateAssert() => AssertAxis(
                (axis) => axis.ReadUnprocessedValue(),
                (control) => AssertDefaultState(control)
            );
            void EventAssert(InputEventPtr eventPtr)=> AssertAxis(
                (axis) => axis.ReadUnprocessedValueFromEvent(eventPtr),
                (control) => AssertDefaultState(control, eventPtr)
            );

            AssertEventUpdate(device, state, EventAssert, UpdateAssert);

            void AssertAxis(Func<AxisControl, float> getValue, Action<InputControl> assertDefault)
            {
                foreach (var control in device.allControls)
                {
                    if (!(control is AxisControl axis))
                    {
                        if (!Array.Exists(axes, (c) => ControlSharesState(control, c.axis)))
                        {
                            assertDefault(control);
                        }
                        continue;
                    }

                    var (found, value) = axes.FirstOrDefault((v) => v.axis == axis);
                    if (found != null)
                    {
                        AssertAxisValue(axis, getValue, value, epsilon);
                    }
                    else
                    {
                        AssertAxisIsDefault(axis, getValue);
                    }
                }
            }
        }

        public static void AssertAxisValue(AxisControl axis, Func<AxisControl, float> getValue,
            float value, float epsilon)
        {
            Assert.That(getValue(axis), Is.InRange(value - epsilon, value + epsilon), $"Value for axis '{axis}' is not in range!");
        }

        public static void AssertAxisIsDefault(AxisControl axis, Func<AxisControl, float> getValue)
        {
            Assert.That(getValue(axis), Is.EqualTo(axis.ReadDefaultValue()), $"Expected default value for axis '{axis}'!");
        }

        public static void AssertIntegerValue<TState>(InputDevice device, TState state,
            int value, params IntegerControl[] integers)
            where TState : unmanaged, IInputStateTypeInfo
        {
            void UpdateAssert() => AssertInteger(
                (axis) => axis.ReadUnprocessedValue(),
                (control) => AssertDefaultState(control)
            );
            void EventAssert(InputEventPtr eventPtr) => AssertInteger(
                (axis) => axis.ReadUnprocessedValueFromEvent(eventPtr),
                (control) => AssertDefaultState(control, eventPtr)
            );

            AssertEventUpdate(device, state, EventAssert, UpdateAssert);

            void AssertInteger(Func<IntegerControl, int> getValue, Action<InputControl> assertDefault)
            {
                foreach (var control in device.allControls)
                {
                    if (!(control is IntegerControl integer))
                    {
                        if (!Array.Exists(integers, (c) => ControlSharesState(control, c)))
                        {
                            assertDefault(control);
                        }
                        continue;
                    }

                    if (integers.Contains(integer))
                    {
                        Assert.That(getValue(integer), Is.EqualTo(value), $"Value for integer '{integer}' is not correct!");
                    }
                    else
                    {
                        float defaultValue = integer.ReadDefaultValue();
                        Assert.That(getValue(integer), Is.EqualTo(defaultValue), $"Expected default value for integer '{integer}'!");
                    }
                }
            }
        }

        public static void RecognizesButton<TState>(InputDevice device, TState state, ButtonControl button,
            SetButtonAction<TState> setButton)
            where TState : unmanaged, IInputStateTypeInfo
        {
            setButton(ref state, true);
            AssertButtonPress(device, state, button);

            setButton(ref state, false);
            AssertButtonPress(device, state);
        }

        public static void RecognizesAxis<TState>(InputDevice device, TState state, AxisControl axis, AxisMode mode,
            SetAxisAction<TState> setAxis)
            where TState : unmanaged, IInputStateTypeInfo
        {
            switch (mode)
            {
                case AxisMode.Signed: RecognizesSignedAxis(device, state, axis, setAxis); break;
                case AxisMode.Unsigned: RecognizesUnsignedAxis(device, state, axis, setAxis); break;
                case AxisMode.Button: RecognizesButtonAxis(device, state, axis, setAxis); break;
                default: throw new NotImplementedException($"Unhandled axis mode {mode}!");
            }
        }

        public static void RecognizesUnsignedAxis<TState>(InputDevice device, TState state, AxisControl axis,
            SetAxisAction<TState> setAxis)
            where TState : unmanaged, IInputStateTypeInfo
        {
            for (int i = 0; i <= 100; i++)
            {
                float value = i / 100f;
                setAxis(ref state, value);
                AssertAxisValue(device, state, value, 1 / 100f, axis);
            }
        }

        public static void RecognizesSignedAxis<TState>(InputDevice device, TState state, AxisControl axis,
            SetAxisAction<TState> setAxis)
            where TState : unmanaged, IInputStateTypeInfo
        {
            for (int i = -50; i <= 50; i++)
            {
                float value = i / 50f;
                setAxis(ref state, value);
                AssertAxisValue(device, state, value, 1 / 50f, axis);
            }
        }

        public static void RecognizesButtonAxis<TState>(InputDevice device, TState state, AxisControl button,
            SetAxisAction<TState> setButton)
            where TState : unmanaged, IInputStateTypeInfo
        {
            setButton(ref state, 1f);
            AssertAxisValue(device, state, 1f, 0.001f, button);

            setButton(ref state, 0f);
            AssertAxisValue(device, state, 0f, 0.001f, button);
        }

        public static void RecognizesStick<TState>(InputDevice device, TState state, StickControl stick,
            SetStickAction<TState> setStick)
            where TState : unmanaged, IInputStateTypeInfo
        {
            void AddAxes(List<(AxisControl, float)> axisList, float value,
                AxisControl axis, AxisControl pos, AxisControl neg)
            {
                axisList.Add((axis, value));

                if (value > 0f) axisList.Add((pos, value));
                else if (value < 0f) axisList.Add((neg, -value));
            }

            void AddX(List<(AxisControl, float)> axisList, float value)
                => AddAxes(axisList, value, stick.x, stick.right, stick.left);

            void AddY(List<(AxisControl, float)> axisList, float value)
                => AddAxes(axisList, value, stick.y, stick.up, stick.down);

            const int range = 100;
            const float division = range;
            const float epsilon = 1 / division;

            var axes = new List<(AxisControl axis, float value)>();
            for (int i = -range; i <= range; i++)
            {
                float value = i / division;

                // X axis
                setStick(ref state, value, 0f);
                AddX(axes, value);
                AssertAxisValues(device, state, epsilon, axes.ToArray());
                axes.Clear();

                // Y axis
                setStick(ref state, 0f, value);
                AddY(axes, value);
                AssertAxisValues(device, state, epsilon, axes.ToArray());
                axes.Clear();

                // Both axes
                setStick(ref state, value, value);
                AddX(axes, value);
                AddY(axes, value);
                AssertAxisValues(device, state, epsilon, axes.ToArray());
                axes.Clear();
            }
        }
    }
}
