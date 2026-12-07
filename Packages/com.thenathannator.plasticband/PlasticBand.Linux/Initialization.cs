using PlasticBand.Linux.Devices;

namespace PlasticBand.Linux
{
    /// <summary>
    /// Handles initialization of the package.
    /// </summary>
    internal static class Initialization
    {
#if UNITY_EDITOR
        [UnityEditor.InitializeOnLoadMethod]
#else
        [UnityEngine.RuntimeInitializeOnLoadMethod(UnityEngine.RuntimeInitializeLoadType.AfterAssembliesLoaded)]
#endif
        private static void Register()
        {
            PlasticBand.Initialization.RegisterAction(Initialize);
        }

        private static void Initialize()
        {
            // Gamepads
            SantrollerEvdevGamepad.Initialize();
            SantrollerV2EvdevGamepad.Initialize();

            // 5-fret guitars
            EvdevGuitarPraiseGuitar.Initialize();

            // Guitar Hero guitars
            XpadEvdevGuitarHeroGuitar.Initialize();
            SantrollerEvdevGuitarHeroGuitar.Initialize();
            SantrollerV2EvdevGuitarHeroGuitar.Initialize();
            PS3EvdevGuitarHeroGuitar_Sony.Initialize();
            PS3EvdevGuitarHeroGuitar_Generic.Initialize();
            PCEvdevGuitarHeroGuitar_Sony.Initialize();
            PCEvdevGuitarHeroGuitar_Generic.Initialize();
            WiiEvdevGuitarHeroGuitar.Initialize();

            // Rock Band guitars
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

            // 6-fret guitars
            XpadEvdevSixFretGuitar.Initialize();
            SantrollerEvdevSixFretGuitar.Initialize();
            SantrollerV2EvdevSixFretGuitar.Initialize();
            PS3EvdevSixFretGuitar_Sony.Initialize();
            PS3EvdevSixFretGuitar_Generic.Initialize();
            PS4EvdevSixFretGuitar_Sony.Initialize();
            PS4EvdevSixFretGuitar_Generic.Initialize();

            // Pro Guitars
            // XpadEvdevProGuitar.Initialize();
            // PS3EvdevProGuitar_Sony.Initialize();
            // PS3EvdevProGuitar_Generic.Initialize();
            // WiiEvdevProGuitar_Sony.Initialize();
            // WiiEvdevProGuitar_Generic.Initialize();

            // 4-lane drumkits
            XpadEvdevFourLaneDrumkit.Initialize();
            XoneEvdevFourLaneDrumkit.Initialize();
            SantrollerEvdevFourLaneDrumkit.Initialize();
            SantrollerV2EvdevFourLaneDrumkit.Initialize();
            PS3EvdevFourLaneDrumkit_Sony.Initialize();
            PS3EvdevFourLaneDrumkit_Generic.Initialize();
            WiiEvdevFourLaneDrumkit_Sony.Initialize();
            WiiEvdevFourLaneDrumkit_Generic.Initialize();

            // 5-lane drumkits
            XpadEvdevFiveLaneDrumkit.Initialize();
            SantrollerEvdevFiveLaneDrumkit.Initialize();
            SantrollerV2EvdevFiveLaneDrumkit.Initialize();
            PS3EvdevFiveLaneDrumkit_Sony.Initialize();
            PS3EvdevFiveLaneDrumkit_Generic.Initialize();
            WiiEvdevFiveLaneDrumkit.Initialize();

            // Turntables
            XpadEvdevTurntable.Initialize();
            SantrollerEvdevTurntable.Initialize();
            SantrollerV2EvdevTurntable.Initialize();
            PS3EvdevTurntable.Initialize();
            WiiEvdevTurntable.Initialize();

            // Pro Keyboards
            // XpadEvdevProKeyboard.Initialize();
            // PS3EvdevProKeyboard_Sony.Initialize();
            // PS3EvdevProKeyboard_Generic.Initialize();
            // WiiEvdevProKeyboard_Sony.Initialize();
            // WiiEvdevProKeyboard_Generic.Initialize();

            // Rock Band stage kit
            SantrollerEvdevStageKit.Initialize();
            SantrollerV2EvdevStageKit.Initialize();
            XpadEvdevStageKit.Initialize();
        }
    }
}
