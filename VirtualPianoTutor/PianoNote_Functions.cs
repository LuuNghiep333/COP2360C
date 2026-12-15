using System.Media;
using System.Diagnostics;

namespace VirtualPianoTutor
{
    class PianoNote_Functions
    {
        public static SoundPlayer Add_SoundPlayer(Stream ResourcePath)
        {
            /*
             How to Get Sound Player from Resources
             ResourcesPath = Resources.{YourResoureName}
             SoundPlayer soundPlayer = new SoundPlayer(ResourcesPath);
            */
            SoundPlayer soundPlayer = new SoundPlayer(ResourcePath);
            return soundPlayer;
        }
        public static string GetDefaultName_PianoNote(object sender)
        {
            Button PianoNote_Button = (Button)sender;
            string DefaultName_PianoNote = "";
            try
            {
                DefaultName_PianoNote = PianoNote_Button.Name.Replace("Note", "");
                DefaultName_PianoNote = DefaultName_PianoNote.Split('_')[0];
                if (DefaultName_PianoNote.EndsWith("Sharp"))
                    DefaultName_PianoNote = DefaultName_PianoNote.Replace("Sharp", "#");
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error: {ex.Message}");
            }
            return DefaultName_PianoNote;
        }
        public static void Play_PianoNote(object sender, SoundPlayer[] PianoNote, int PitchLevels)
        {
            Button PianoNote_Button = (Button)sender;
            try
            {
                // Play current piano note based on the value of octave
                PianoNote[PitchLevels - 1].Load();
                PianoNote[PitchLevels - 1].Play();
                Debug.WriteLine($"{PianoNote_Button.Name} is played");
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error: {ex.Message}");
            }
        }

        public static bool Click_PianoNote(Button PianoNote_Button, KeyEventArgs TempKey)
        {
            bool isClicked;
            try
            {
                // Perform click on current piano note
                // If its tag = key code from keyboard
                if (TempKey.KeyCode.ToString() == PianoNote_Button.Tag.ToString())
                {
                    PianoNote_Button.PerformClick();
                    Debug.WriteLine($"{PianoNote_Button.Name} is clicked");
                    isClicked = true;
                }
                else isClicked = false;
            }
            catch (Exception ex)
            {
                isClicked = false;
                Debug.WriteLine($"Error: {ex.Message}");
            }
            return isClicked;
        }
    }
}
