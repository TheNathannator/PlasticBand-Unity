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

            // Turntables
            Turntable.Initialize();
            XInputTurntable.Initialize();
            PS3Turntable.Initialize();
            SantrollerHIDTurntable.Initialize();
            SantrollerV2HIDTurntable.Initialize();
            SantrollerXInputTurntable.Initialize();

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

            // Variant devices
            XboxOneWirelessLegacyAdapter.Initialize();
            XboxOneWiredLegacyAdapter.Initialize();
            SantrollerHIDAdapter.Initialize();
        }
    }
}
