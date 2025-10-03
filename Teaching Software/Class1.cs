using System.IO;
using NAudio.Wave;
namespace Teaching_Software
{
    public static class AudioPlayer
    {
        public static void PlayAudio(byte[] audioBytes)
        {
            using (MemoryStream ms = new MemoryStream(audioBytes))
            using (WaveStream ws = new Mp3FileReader(ms))   // Use Mp3FileReader for mp3
            using (WaveOutEvent player = new WaveOutEvent())
            {
                player.Init(ws);
                player.Play();

                // Wait until playback is finished
                while (player.PlaybackState == PlaybackState.Playing)
                {
                    System.Threading.Thread.Sleep(100);
                }
            }
        }
    }

}