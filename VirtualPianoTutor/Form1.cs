using System.Diagnostics;
using static VirtualPianoTutor.PianoNote_Arrays;
using static VirtualPianoTutor.PianoNote_Functions;

namespace VirtualPianoTutor
{
    public partial class Piano_Form : Form
    {
        public Piano_Form()
        {
            InitializeComponent();
        }

        private void Piano_Form_Load(object sender, EventArgs e)
        {
            // Piano_Form will show name of each piano notes
            // When Piano_Form is loaded
            PianoTextReview_DomainUpDown.SelectedIndex = 2;
        }

        private void NoteC_Button_Click(object sender, EventArgs e)
        {
            Play_PianoNote(sender, NoteC, Octave_TrackBar.Value);
            PianoNoteName_TextBox.Text = GetDefaultName_PianoNote(sender);
        }

        private void NoteD_Button_Click(object sender, EventArgs e)
        {
            Play_PianoNote(sender, NoteD, Octave_TrackBar.Value);
            PianoNoteName_TextBox.Text = GetDefaultName_PianoNote(sender);
        }

        private void NoteE_Button_Click(object sender, EventArgs e)
        {
            Play_PianoNote(sender, NoteE, Octave_TrackBar.Value);
            PianoNoteName_TextBox.Text = GetDefaultName_PianoNote(sender);
        }

        private void NoteF_Button_Click(object sender, EventArgs e)
        {
            Play_PianoNote(sender, NoteF, Octave_TrackBar.Value);
            PianoNoteName_TextBox.Text = GetDefaultName_PianoNote(sender);
        }

        private void NoteG_Button_Click(object sender, EventArgs e)
        {
            Play_PianoNote(sender, NoteG, Octave_TrackBar.Value);
            PianoNoteName_TextBox.Text = GetDefaultName_PianoNote(sender);
        }

        private void NoteA_Button_Click(object sender, EventArgs e)
        {
            Play_PianoNote(sender, NoteA, Octave_TrackBar.Value);
            PianoNoteName_TextBox.Text = GetDefaultName_PianoNote(sender);
        }

        private void NoteB_Button_Click(object sender, EventArgs e)
        {
            Play_PianoNote(sender, NoteB, Octave_TrackBar.Value);
            PianoNoteName_TextBox.Text = GetDefaultName_PianoNote(sender);
        }

        private void NoteCSharp_Button_Click(object sender, EventArgs e)
        {
            Play_PianoNote(sender, NoteCSharp, Octave_TrackBar.Value);
            PianoNoteName_TextBox.Text = GetDefaultName_PianoNote(sender);
        }

        private void NoteDSharp_Button_Click(object sender, EventArgs e)
        {
            Play_PianoNote(sender, NoteDSharp, Octave_TrackBar.Value);
            PianoNoteName_TextBox.Text = GetDefaultName_PianoNote(sender);
        }
        private void NoteFSharp_Button_Click(object sender, EventArgs e)
        {
            Play_PianoNote(sender, NoteDSharp, Octave_TrackBar.Value);
            PianoNoteName_TextBox.Text = GetDefaultName_PianoNote(sender);
        }

        private void NoteGSharp_Button_Click(object sender, EventArgs e)
        {
            Play_PianoNote(sender, NoteGSharp, Octave_TrackBar.Value);
            PianoNoteName_TextBox.Text = GetDefaultName_PianoNote(sender);
        }

        private void NoteASharp_Button_Click(object sender, EventArgs e)
        {
            Play_PianoNote(sender, NoteASharp, Octave_TrackBar.Value);
            PianoNoteName_TextBox.Text = GetDefaultName_PianoNote(sender);
        }

        private void Octave_TrackBar_Scroll(object sender, EventArgs e)
        {
            // Output will get current value of Octave_TrackBar
            TrackBar trackBar = (TrackBar)sender;
            Debug.WriteLine($"{trackBar.Name} is at \"Octave {trackBar.Value}\"");
        }

        private void Piano_Form_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                // Set default border color of every piano notes
                foreach (Button button in PianoNotes_Panel.Controls)
                    button.FlatAppearance.BorderColor = PianoNotes_Panel.BackColor; // <= Color.Silver

                // Set default text and background color of PianoNoteName_TextBox
                PianoNoteName_TextBox.Text = "?";
                PianoNoteName_TextBox.BackColor = Color.Gray;

                foreach (Button button in PianoNotes_Panel.Controls)
                {
                    // PianoNoteName_TextBox will get text if button is clicked
                    if (Click_PianoNote(button, e) == true)
                    {
                        // PianoNoteName_TextBox BackColor from clicked button
                        button.FlatAppearance.BorderColor = Color.FromName("Highlight");
                        PianoNoteName_TextBox.BackColor = button.FlatAppearance.BorderColor;
                        break;
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error: {ex.Message}");
            }
        }

        private void PianoTextReview_DomainUpDown_SelectedItemChanged(object sender, EventArgs e)
        {
            DomainUpDown domainUpDown = (DomainUpDown)sender;
            try
            {
                PianoNoteName_TextBox.Visible = false;
                foreach (Button PianoNote in PianoNotes_Panel.Controls)
                {
                    switch (domainUpDown.SelectedIndex)
                    {
                        // Piano_Form will remove text of every piano note
                        case 0:
                            PianoNote.Text = String.Empty;
                            PianoNoteName_TextBox.Visible = true;
                            break;

                        // Piano_Form will show tag of every piano note
                        case 1:
                            PianoNote.Text = PianoNote.Tag.ToString();
                            break;

                        // Piano_Form will show name of every piano note
                        default:
                            PianoNote.Text = GetDefaultName_PianoNote(PianoNote);
                            break;
                    }
                }
                Debug.WriteLine($"Current Selection of {domainUpDown.Name}: \"{domainUpDown.Text}\"");
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error: {ex.Message}");
            }
        }
    }
}
