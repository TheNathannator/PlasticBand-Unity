using System.Collections.Generic;
using NUnit.Framework;
using PlasticBand.Devices;
using UnityEngine.InputSystem.Controls;

namespace PlasticBand.Tests.Devices
{
    internal sealed class GuitarHeroGuitarTests : PlasticBandTestFixture<GuitarHeroGuitar>
    {
        [Test]
        public void GetTouchFretReturnsCorrectFrets()
            => CreateAndRun(_GetTouchFretReturnsCorrectFrets);

        [Test]
        public void GetTouchFretThrowsCorrectly()
            => CreateAndRun(_GetTouchFretThrowsCorrectly);

        protected override void CheckExpectedDescriptions() { }

        // These must be named differently from the actual test methods, or else the input system test fixture
        // will fail to get the current method due to name ambiguity from reflection
        public static void _GetTouchFretReturnsCorrectFrets(GuitarHeroGuitar guitar)
        {
            FiveFretGuitarTests._GetFretReturnsCorrectFrets(guitar.GetTouchFret, guitar.GetTouchFret,
                guitar.touchGreen, guitar.touchRed, guitar.touchYellow, guitar.touchBlue, guitar.touchOrange);
        }

        public static void _GetTouchFretThrowsCorrectly(GuitarHeroGuitar guitar)
        {
            FiveFretGuitarTests._GetFretThrowsCorrectly(guitar.GetTouchFret, guitar.GetTouchFret);
        }
    }

    internal abstract class GuitarHeroGuitarTests<TGuitar, TState> : FiveFretGuitarTests<TGuitar, TState>
        where TGuitar : GuitarHeroGuitar
        where TState : unmanaged, IGuitarHeroGuitarState
    {
        protected override AxisMode tiltMode => AxisMode.Signed;

        protected virtual FiveFret[] GetTouchValues() => TranslatingGuitarHeroGuitar.s_WtTouchFrets;

        [Test]
        public void GetTouchFretReturnsCorrectFrets()
            => CreateAndRun(GuitarHeroGuitarTests._GetTouchFretReturnsCorrectFrets);

        [Test]
        public void GetTouchFretThrowsCorrectly()
            => CreateAndRun(GuitarHeroGuitarTests._GetTouchFretThrowsCorrectly);

        [Test]
        public void HandlesTouchBar() => CreateAndRun((guitar) =>
        {
            const byte sliderNeutral = 0x80;

            var state = CreateState();

            // Set initial state; no buttons should be pressed at this point
            state.rawTouchBar = sliderNeutral;
            AssertButtonPress(guitar, state);

            // Run through each value in the lookup
            var fretList = new List<ButtonControl>(5);
            var touchValues = GetTouchValues();
            for (int i = 0; i < 256; i++)
            {
                byte value = (byte)i;
                var frets = touchValues[i];

                state.rawTouchBar = value;

                if ((frets & FiveFret.Green) != 0) fretList.Add(guitar.touchGreen);
                if ((frets & FiveFret.Red) != 0) fretList.Add(guitar.touchRed);
                if ((frets & FiveFret.Yellow) != 0) fretList.Add(guitar.touchYellow);
                if ((frets & FiveFret.Blue) != 0) fretList.Add(guitar.touchBlue);
                if ((frets & FiveFret.Orange) != 0) fretList.Add(guitar.touchOrange);

                AssertButtonPress(guitar, state, fretList.ToArray());
                fretList.Clear();
            }

            // Reset to default; no buttons should be pressed at this point
            state.rawTouchBar = sliderNeutral;
            AssertButtonPress(guitar, state);
        });
    }

    internal abstract class GuitarHeroGuitarTests_GH5<TGuitar, TState> : GuitarHeroGuitarTests<TGuitar, TState>
        where TGuitar : GuitarHeroGuitar
        where TState : unmanaged, IGuitarHeroGuitarState
    {
        protected override FiveFret[] GetTouchValues() => TranslatingGuitarHeroGuitar.s_Gh5TouchFrets;
    }
}
