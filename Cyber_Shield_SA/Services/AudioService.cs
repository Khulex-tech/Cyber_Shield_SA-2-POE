using System.Media;

namespace Cyber_Shield_SA.Services
{
    /// <summary>
    /// handles audio playback for welcome greeting
    /// </summary>
    public class AudioService
    {
        private SoundPlayer soundPlayer;

        public AudioService()
        {
            soundPlayer = new SoundPlayer();
        }

        /// <summary>
        /// plays welcome audio from embedded resources asynchronously
        /// </summary>
        public async Task PlayWelcomeAudioAsync()
        {
            await Task.Run(() =>
            {
                try
                {
                    var assembly = System.Reflection.Assembly.GetExecutingAssembly();

                    // find the embedded resource that contains the audio filename
                    string resourceName = assembly.GetManifestResourceNames()
                        .FirstOrDefault(n => n.IndexOf("WelcomeAudio", StringComparison.OrdinalIgnoreCase) >= 0) ?? "";

                    if (string.IsNullOrEmpty(resourceName))
                    {
                        System.Diagnostics.Debug.WriteLine("audio resource not found in assembly");
                        return;
                    }

                    using var stream = assembly.GetManifestResourceStream(resourceName);
                    if (stream == null)
                        return;

                    soundPlayer.Stream = stream;
                    soundPlayer.PlaySync();
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"audio error: {ex.Message}");
                }
            });
        }

        /// <summary>
        /// stops current audio playback
        /// </summary>
        public void StopAudio()
        {
            soundPlayer?.Stop();
        }

        /// <summary>
        /// releases audio resources
        /// </summary>
        public void Dispose()
        {
            soundPlayer?.Dispose();
        }
    }
}