using System;
using System.Collections.Generic;
using PlasticBand.Controls;
using PlasticBand.Devices;
using PlasticBand.LowLevel;
using UnityEngine.InputSystem;

namespace PlasticBand
{
    /// <summary>
    /// Handles initialization of the package.
    /// </summary>
#if UNITY_EDITOR
    [UnityEditor.InitializeOnLoad]
#endif
    internal static class Initialization
    {
        private static readonly List<Action> s_InitializationActions = new List<Action>();

#if UNITY_EDITOR
        static Initialization()
        {
            UnityEditor.EditorApplication.delayCall += Initialize;
            UnityEditor.AssemblyReloadEvents.beforeAssemblyReload += EditorUninitialize;
        }
#endif

        public static void RegisterAction(Action initialize)
        {
            s_InitializationActions.Add(initialize);
        }

#if !UNITY_EDITOR
        [UnityEngine.RuntimeInitializeOnLoadMethod(UnityEngine.RuntimeInitializeLoadType.BeforeSplashScreen)]
#endif
        public static void Initialize()
        {
            CoreInitialize();

            foreach (var action in s_InitializationActions)
            {
                action?.Invoke();
            }
        }

#if UNITY_EDITOR
        private static void EditorUninitialize()
        {
            UnityEditor.AssemblyReloadEvents.beforeAssemblyReload -= EditorUninitialize;

            // We need to be sure any VariantDevices remove their inner devices from the input system
            // before a domain reload occurs, otherwise they persist beyond when they should
            foreach (var device in InputSystem.devices)
            {
                if (device is IDomainReloadReceiver reloadable)
                    reloadable.OnDomainReload();
            }
        }
#endif

        private static void CoreInitialize()
        {
            // Layout finders
            HidLayoutFinder.Initialize();
            XInputLayoutFinder.Initialize();
            SantrollerLayoutFinder.Initialize();

            // General controls
            IntegerAxisControl.Initialize();
            IntegerButtonControl.Initialize();
            MaskButtonControl.Initialize();

            // Gamepads
            XInputControllerUniversal.Initialize();
            SwitchProControllerPatches.Initialize();
            AndroidGamepad.Initialize();
            SantrollerHIDGamepad.Initialize();
            SantrollerV2HIDGamepad.Initialize();
#if HIDROGEN_0_6_0_OR_LATER
            SantrollerEvdevGamepad.Initialize();
            SantrollerV2EvdevGamepad.Initialize();
#endif

            // 5-fret guitars
            FiveFretGuitar.Initialize();
            GuitarPraiseGuitar.Initialize();

            // Guitar Hero guitars
            GuitarHeroGuitar.Initialize();
            XInputGuitarHeroGuitar.Initialize();
            PS3GuitarHeroGuitar.Initialize();
            PCGuitarHeroGuitar.Initialize();
            SantrollerHIDGuitarHeroGuitar.Initialize();
            SantrollerV2HIDGuitarHeroGuitar.Initialize();
            SantrollerXInputGuitarHeroGuitar.Initialize();
#if HIDROGEN_0_6_0_OR_LATER
            XpadEvdevGuitarHeroGuitar.Initialize();
            SantrollerEvdevGuitarHeroGuitar.Initialize();
            SantrollerV2EvdevGuitarHeroGuitar.Initialize();
            PS3EvdevGuitarHeroGuitar_Sony.Initialize();
            PS3EvdevGuitarHeroGuitar_Generic.Initialize();
            PCEvdevGuitarHeroGuitar_Sony.Initialize();
            PCEvdevGuitarHeroGuitar_Generic.Initialize();
            WiiEvdevGuitarHeroGuitar.Initialize();
#endif

            // Rock Band guitars
            RockBandGuitar.Initialize();
            XInputRockBandGuitar.Initialize();
            XboxOneRockBandGuitar.Initialize();
            PS3RockBandGuitar.Initialize();
            PS4RockBandGuitar.Initialize();
            WiiRockBandGuitar.Initialize();
            SantrollerHIDRockBandGuitar.Initialize();
            SantrollerV2HIDRockBandGuitar.Initialize();
            SantrollerXInputRockBandGuitar.Initialize();
#if HIDROGEN_0_6_0_OR_LATER
            XpadEvdevRockBandGuitar.Initialize();
            XoneEvdevRockBandGuitar.Initialize();
            SantrollerEvdevRockBandGuitar.Initialize();
            SantrollerV2EvdevRockBandGuitar.Initialize();
            PS3EvdevRockBandGuitar_Sony.Initialize();
            PS3EvdevRockBandGuitar_Generic.Initialize();
            PS4EvdevRockBandGuitar_Sony.Initialize();
            PS4EvdevRockBandGuitar_Generic.Initialize();
            PS5EvdevRockBandGuitar_Sony.Initialize();
            PS5EvdevRockBandGuitar_Generic.Initialize();
            WiiEvdevRockBandGuitar_Sony.Initialize();
            WiiEvdevRockBandGuitar_Generic.Initialize();
#endif

            // Riffmaster guitars
            RiffmasterGuitar.Initialize();
            XboxOneRiffmasterGuitar.Initialize();
            PS4RiffmasterGuitar.Initialize();
            PS5RiffmasterGuitar.Initialize();

            // CRKD guitars
            XboxCrkdGuitar.Initialize();
            PS4CrkdGuitar.Initialize();
            PS5CrkdGuitar.Initialize();
            SwitchCrkdGuitar.Initialize();

            // 6-fret guitars
            SixFretGuitar.Initialize();
            XInputSixFretGuitar.Initialize();
            XboxOneSixFretGuitar.Initialize();
            PS3WiiUSixFretGuitar.Initialize();
            PS4SixFretGuitar.Initialize();
            SantrollerHIDSixFretGuitar.Initialize();
            SantrollerV2HIDSixFretGuitar.Initialize();
            SantrollerXInputSixFretGuitar.Initialize();
#if HIDROGEN_0_6_0_OR_LATER
            XpadEvdevSixFretGuitar.Initialize();
            SantrollerEvdevSixFretGuitar.Initialize();
            SantrollerV2EvdevSixFretGuitar.Initialize();
            PS3EvdevSixFretGuitar_Sony.Initialize();
            PS3EvdevSixFretGuitar_Generic.Initialize();
            PS4EvdevSixFretGuitar_Sony.Initialize();
            PS4EvdevSixFretGuitar_Generic.Initialize();
#endif

            // Pro Guitars
            ProGuitar.Initialize();
            XInputProGuitar.Initialize();
            PS3ProGuitar.Initialize();
            WiiProGuitar.Initialize();

            // 4-lane drumkits
            FourLaneDrumkit.Initialize();
            XInputFourLaneDrumkit.Initialize();
            XboxOneFourLaneDrumkit.Initialize();
            PS3FourLaneDrumkit.Initialize();
            PS4FourLaneDrumkit.Initialize();
            PS5FourLaneDrumkit.Initialize();
            WiiFourLaneDrumkit.Initialize();
            SantrollerHIDFourLaneDrumkit.Initialize();
            SantrollerV2HIDFourLaneDrumkit.Initialize();
            SantrollerXInputFourLaneDrumkit.Initialize();
#if HIDROGEN_0_6_0_OR_LATER
            XpadEvdevFourLaneDrumkit.Initialize();
            XoneEvdevFourLaneDrumkit.Initialize();
            SantrollerEvdevFourLaneDrumkit.Initialize();
            SantrollerV2EvdevFourLaneDrumkit.Initialize();
            PS3EvdevFourLaneDrumkit_Sony.Initialize();
            PS3EvdevFourLaneDrumkit_Generic.Initialize();
            WiiEvdevFourLaneDrumkit_Sony.Initialize();
            WiiEvdevFourLaneDrumkit_Generic.Initialize();
#endif

            // CRKD drumkits
            XboxCrkdDrumkit.Initialize();
            PS4CrkdDrumkit.Initialize();
            PS5CrkdDrumkit.Initialize();
            SwitchCrkdDrumkit.Initialize();

            // 5-lane drumkits
            FiveLaneDrumkit.Initialize();
            XInputFiveLaneDrumkit.Initialize();
            PS3FiveLaneDrumkit.Initialize();
            SantrollerHIDFiveLaneDrumkit.Initialize();
            SantrollerV2HIDFiveLaneDrumkit.Initialize();
            SantrollerXInputFiveLaneDrumkit.Initialize();
#if HIDROGEN_0_6_0_OR_LATER
            XpadEvdevFiveLaneDrumkit.Initialize();
            SantrollerEvdevFiveLaneDrumkit.Initialize();
            SantrollerV2EvdevFiveLaneDrumkit.Initialize();
            PS3EvdevFiveLaneDrumkit_Sony.Initialize();
            PS3EvdevFiveLaneDrumkit_Generic.Initialize();
            WiiEvdevFiveLaneDrumkit.Initialize();
#endif

            // Turntables
            Turntable.Initialize();
            XInputTurntable.Initialize();
            PS3Turntable.Initialize();
            SantrollerHIDTurntable.Initialize();
            SantrollerV2HIDTurntable.Initialize();
            SantrollerXInputTurntable.Initialize();
#if HIDROGEN_0_6_0_OR_LATER
            XpadEvdevTurntable.Initialize();
            SantrollerEvdevTurntable.Initialize();
            SantrollerV2EvdevTurntable.Initialize();
            PS3EvdevTurntable.Initialize();
            WiiEvdevTurntable.Initialize();
#endif

            // Pro Keyboards
            ProKeyboard.Initialize();
            XInputProKeyboard.Initialize();
            PS3ProKeyboard.Initialize();
            WiiProKeyboard.Initialize();

            // Rock Band stage kit
            StageKit.Initialize();
            XInputStageKit.Initialize();
            SantrollerHIDStageKit.Initialize();
            SantrollerV2HIDStageKit.Initialize();
            SantrollerXInputStageKit.Initialize();
#if HIDROGEN_0_6_0_OR_LATER
            SantrollerEvdevStageKit.Initialize();
            SantrollerV2EvdevStageKit.Initialize();
            XpadEvdevStageKit.Initialize();
#endif

            // Variant devices
            XboxOneWirelessLegacyAdapter.Initialize();
            XboxOneWiredLegacyAdapter.Initialize();
            SantrollerHIDAdapter.Initialize();
        }
    }
}
