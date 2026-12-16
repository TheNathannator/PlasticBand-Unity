using PlasticBand.LowLevel;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.HID;
using UnityEngine.InputSystem.Layouts;
using UnityEngine.InputSystem.LowLevel;

namespace PlasticBand.Devices
{
    [InputControlLayout(stateType = typeof(VariantDeviceDummyState), hideInUI = true)]
    internal class SantrollerHIDAdapter : VariantSingleDevice
    {
        internal static void Initialize()
        {
            // Checking for generic desktop stops this matching the config interface
            InputSystem.RegisterLayout<SantrollerHIDAdapter>(matches: new InputDeviceMatcher()
                .WithInterface(HidDefinitions.InterfaceName)
                .WithCapability("vendorId", SantrollerLayoutFinder.VendorID)
                .WithCapability("productId", SantrollerLayoutFinder.ProductIDV2)
                .WithCapability("usagePage", (int)HID.UsagePage.GenericDesktop)
            );
        }

        private const double kRequestRetryInterval = 0.5; // seconds
        private const int kMaxRequestAttempts = 8;

        private bool m_FeaturesRequested;
        private SantrollerCapabilities m_Capabilities;

        private int m_RequestAttempts;
        private double m_NextRequestTime;

        protected override void OnAdded()
        {
            base.OnAdded();

            Logging.Verbose($"[SantrollerHIDAdapter] Santroller V2 device detected. Waiting for update tick to request capabilities...");
        }

        protected override void OnNextUpdate()
        {
            base.OnNextUpdate();
            TryRequestFeatures();
        }

        private void TryRequestFeatures()
        {
            if (m_RealDevice != null)
            {
                return;
            }

            double currentTime = InputState.currentTime;
            if (!m_FeaturesRequested || (currentTime >= m_NextRequestTime && m_RequestAttempts < kMaxRequestAttempts))
            {
                m_FeaturesRequested = true;
                m_RequestAttempts++;
                m_NextRequestTime = currentTime + kRequestRetryInterval;
                Logging.Verbose($"[SantrollerHIDAdapter] Requesting capabilities (attempt {m_RequestAttempts}/{kMaxRequestAttempts})...");
                RequestFeatures();
            }
        }

        private void RequestFeatures()
        {
            var command = SantrollerRequestFeaturesCommand.Create();
            long result = ExecuteCommand(ref command);
            if (result < 0)
            {
                Logging.Warning($"[SantrollerHIDAdapter] Capabilities request failed with error code: {result}");
            }
        }

        protected override unsafe void OnStateEvent(InputEventPtr eventPtr)
        {
            if (eventPtr.type != StateEvent.Type)
            {
                return;
            }

            var stateEvent = StateEvent.From(eventPtr);

            // V2 Features response report (ID 0x10)
            if (StateReader.ReadState(stateEvent, out SantrollerFeaturesResponse* features))
            {
                m_Capabilities = features->capabilities;

                CreateRealDevice(SantrollerHIDProtocol.V2, features->subType, features->capabilities,
                    $"capabilities {features->capabilities}");
                return;
            }

            if (m_RealDevice == null)
            {
                TryRequestFeatures();
                return;
            }

            m_RealDevice.OnStateEvent(stateEvent->stateFormat, stateEvent->state, (int)stateEvent->stateSizeInBytes);
        }

        private void CreateRealDevice(SantrollerHIDProtocol protocol, SantrollerDeviceType subType,
            SantrollerCapabilities capabilities, string details)
        {
            var realDescription = SantrollerLayoutFinder.GetHIDDescription(description, protocol, subType, capabilities);
            string layout = InputSystem.TryFindMatchingLayout(realDescription);
            if (string.IsNullOrEmpty(layout))
            {
                Logging.Warning($"[SantrollerHIDAdapter] No {protocol} Santroller layout available for subtype {subType} ({details}).");
                return;
            }

            if (m_RealDevice != null)
            {
                Logging.Verbose($"[SantrollerHIDAdapter] Previous real device was not cleaned up!");
                m_RealDevice.Dispose();
            }

            Logging.Verbose($"[SantrollerHIDAdapter] Creating {protocol} Santroller device {layout} for subtype {subType} ({details}).");
            m_RealDevice = VariantRealDevice.Create(this, realDescription);
        }
    }
}
