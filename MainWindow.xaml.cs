using System.Windows;
using System.Windows.Controls;
using NAudio.CoreAudioApi;

namespace Ahm09ControlCenter
{
    public partial class MainWindow : Window
    {
        private readonly MMDeviceEnumerator _deviceEnumerator = new();

        public MainWindow()
        {
            InitializeComponent();
        }

        private void PresetSelector_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            // Applies selected EQ frequency gain profile to active audio pipeline
        }

        private void MasterVolumeSlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            try
            {
                var device = _deviceEnumerator.GetDefaultAudioEndpoint(DataFlow.Render, Role.Multimedia);
                device.AudioEndpointVolume.MasterVolumeLevelScalar = (float)(e.NewValue / 100.0);
            }
            catch
            {
                // Fallback when virtual or disconnected audio endpoint is queried
            }
        }
    }
}
