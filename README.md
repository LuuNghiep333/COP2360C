# Project Requirements
The Virtual Piano Tutor is an interactive C# application aimed at teaching users how to play the piano. By combining visual and auditory cues with hands-on practice, the program makes it easier for beginners to understand and remember piano lessons. In this scenario, the majority of the audience of this project will be amateur pianists who decided to self-learn through applications or online websites instead of joining music courses. To achieve this goal, the application will be designed as a simplified version of the actual piano with a minimum of 12 standard notes. To set up the default functionality, this application will require highlighting specific clicked notes from users and adjusting octaves from 1 to 7, allowing pianists to play from low to high pitch like a standard piano. In addition, this application will need some methods to guide and educate users about piano notes as the main objective of this requirement.

In a basic understanding of piano notes, they present the note sounds on the music sheet from “Do” to “Si”, whereas the piano presents their name from “C” to “B”. The pitch level of each depends on the octave. Piano notes are separated into light keys (Alphabetical notes) and dark keys (Alphabetical notes with a “#” symbol). As with practice keyboard typing applications, users must be familiar with the definition of piano notes before the practice. Besides, users will struggle if typing piano notes using the keyboard due to its incorrect layout. Due to this issue, keyboard keys must be reselected for better recognition. Below is the arrangement of piano notes in comparison to the letter keys on the keyboard that has been selected for this application.

| 12-Note Piano Layout                                                                                                               | Letter Keys on Keyboard                               |
| ---------------------------------------------------------------------------------------------------------------------------------- | ----------------------------------------------------- |
| <img width="600" height="300" alt="image" src="https://github.com/user-attachments/assets/e866fa53-f467-499a-b0d4-9ff16f8236b0" /> | <img width="600" height="300" alt="image" src="https://github.com/user-attachments/assets/a0a80caf-2d0d-4064-9633-cc070610d0c9" /> |

To maintain accessibility for clicking each piano note, each piano note button will have a tag presenting the valid keys from the keyboard, and the text will be the name of each piano note. To improve user learning ability, this application will add a feature to display the names of piano notes based on the 3 states below.
* State 1: Piano notes with empty content in their shapes.
* State 2: The letter key corresponding to each piano note will be displayed.
* State 3: The name of each piano note will be displayed.

In addition, this application will prepare audio sources from Esuji Tou on YouTube to set the sounds of piano notes. Because of the poor quality of these recordings, they are unsuitable. Besides, this resource covers pitch levels from octave 1 to 7.

## A. Input Declarations
Before component initialization, this application will add internal SoundPlayer arrays for each name of the piano note. These arrays will be stored in PianoNote_Arrays.cs. Users can use the octave to track the index of each item in each array. The template pseudocode below shows the organization of items inside a SoundPlayer array.
| Template                                                                                                                    | Example                                                     |
| --------------------------------------------------------------------------------------------------------------------------- | ----------------------------------------------------------- |
| Create SoundPlayer Array NoteX; <br> Add x1.wav to NoteX; <br> Add x2.wav to NoteX; <br> ... <br> Add x7.wav to NoteX. | Create SoundPlayer Array NoteC; <br> Add c1.wav to NoteC <br> Add c2.wav to NoteC <br> ... <br> Add c7.wav to NoteC. |

By the advance of adding these arrays, programmers can track a specific note users are clicking. For instance, if users click note C when the pitch level is at octave 4, the program will play the audio at index 3 in Note C. Besides, the main restriction is that these arrays cannot be unsorted like variable arrays. This means the program will technically play an incorrect piano note if programmers misplace or remove any audio sources in the SoundPlayer array. Therefore, these items must be added in ascending order. 

### 1. Components of Windows Application Form
| Component Name                            | Usage / Definition                                                                                                                             |
| ----------------------------------------- | ---------------------------------------------------------------------------------------------------------------------------------------------- |
| TrackBar Octave_TrackBar                  | The main trackbar that can adjust the pitch levels from 1 to 7. By default, the indicator of the trackbar is at octave 4. <br> => The value of Octave_TrackBar = 4. |
| Panel PianoNotes_Panel                    | The piano layout in this application has a silver background color. The button color of light keys will be white with dim gray text. Dark keys will show the reverse color pattern of the light keys. |
| DomainUpDown PianoTextReview_DomainUpDown | The feature to display text of piano notes. By default, this DomainUpDown is in state 3 when the form is loaded.                              |
| Light Notes: NoteC_Button, NoteD_Button, NoteE_Button, NoteF_Button, NoteG_Button, NoteA_Button, NoteB_Button <br><br> Dark Notes: NoteC_Button, NoteD_Button, NoteE_Button, NoteF_Button, NoteG_Button, NoteA_Button, NoteB_Button    | Like the SoundPlayer arrays, their names correspond to their specific piano note. These buttons will play a specific piano sound when users click a piano note with the current octave. By means, programmers are required to create click functions for each button. Therefore, it is essential to include 1 user-defined function to apply them. By default, the border outline of the clicked piano note will be highlighted in blue. |
| TextBox PianoNoteName_TextBox             | This textbox will only display when the PianoTextReview_DomainUpDown sets at state 1. By default, this textbox is gray and contains a white question mark until users either click directly on the form or use the keyboard to perform a piano note click. Its text will display the exact piano note name when that piano note is clicked. Its background color will also be highlighted in blue |

### 2. User-Defined Functions in PianoNote_Functions.cs
| Function Name                                                                              | Usage / Definition                                                                           |
| ------------------------------------------------------------------------------------------ | -------------------------------------------------------------------------------------------- |
| public static SoundPlayer Add_SoundPlayer(Stream ResourcePath)                             | First, Properties.Resources will store audio sources in this program. This step ensures that their object type is Stream. Then, programmers can take them by sending them to the parameter “ResourcePath” and converting them to SoundPlayer instead of getting them directly from the Resources file path. |
| public static string GetDefaultName_PianoNote(object sender)                               | Based on the button names of each piano note, programmers can get their exact names. If the name of PianoNote_Button is NoteCSharp_Butto, then it's C#. By purpose, it is because this program will reset each button text when users change the current state of PianoTextReview_DomainUpDown. |
| public static void Play_PianoNote(object sender, SoundPlayer[] PianoNote, int PitchLevels) | This function will load and play a specific piano note based on the sender, whose type is a button. The parameter “PianoNote” will access the SoundPlayer array presented in this note. To play exact audio from the SoundPlayer array based on pitch level, the index of that audio will equal the current value of Octave_TrackBar - 1. Example: To play c4.wav in NoteC, the index will be PitchLevels at 4 - 1; PitchLevels = Octave_TrackBar at 4. This function will apply to the click functions of each piano note button in this application. |
| public static bool Click_PianoNote(Button PianoNote_Button, KeyEventArgs tempKey)          | This function will check if the button tag matches the key from the keyboard. If the condition is true, then request to click that button. |

### 2. Functions in Windows Application Form
| Function Name                                                                                              | Usage / Defintion                                                            |
| ---------------------------------------------------------------------------------------------------------- | ---------------------------------------------------------------------------- |
| private void Piano_Form_Load(object sender, EventArgs e)                                                   | This function will set the selected index of PianoTextReview_DomainUpDown is 2 and it wil be at state 3. |
| private void Octave_TrackBar_Scroll(object sender, EventArgs e)                                            | This function will track the current value of this track bar when users scroll its indicator. The debug output will print it whenever the user changes it. |
| private void PianoTextReview_DomainUpDown_SelectedItemChanged(object sender, EventArgs e)                  | This function will set the text and color properties of each button whenever users change the current state of PianoTextReview_DomainUpDown. |
| NoteC_Button_Click(object sender, EventArgs e) <br> NoteD_Button_Click(object sender, EventArgs e) <br> NoteE_Button_Click(object sender, EventArgs e) <br> NoteF_Button_Click(object sender, EventArgs e) <br> NoteG_Button_Click(object sender, EventArgs e) <br> NoteA_Button_Click(object sender, EventArgs e) <br> NoteB_Button_Click(object sender, EventArgs e) <br> NoteCSharp_Button_Click(object sender, EventArgs e) <br> NoteDSharp_Button_Click(object sender, EventArgs e) | Each function will play specific audio in the SoundPlayer array that corresponds to the exact piano note using Play_PianoNote(object sender, SoundPlayer[] PianoNote,  int PitchLevels). At the same time, the text of PianoNoteName_TextBox displays which button is played. Example: <br><br> private void NoteC_Button_Click(object sender, EventArgs e) { <br> &nbsp; &nbsp; Play_PianoNote(sender, NoteC, Octave_TrackBar.Value); <br> &nbsp; &nbsp; PianoNoteName_TextBox.Text = GetDefaultName_PianNote(sender); <br> } <br><br> Notes: The current sender is the NoteC_Button. The text of PianoNoteName_TextBox will be “C”. Play_PianoNote will find the selected index audio of NoteC using the current value of Octave_TrackBar. For instance, if the value of Octave_TrackBar is 4, then play c4.wav in NoteC at index 3. |
| private void Piano_Form_KeyDown(object sender, KeyEventArgs e)                                             | This function will capture the specific key from the keyboard using the parameter “e”. Using the function Click_PianoNote (Button PianoNote_Button, KeyEventArgs tempKey), it will scan any piano button clicked by users by checking if the key matches any button tag. The clicked button will be highlighted in blue along with the background color of PianoNoteName_TextBox, except when the key does not match any button tag in PianoNoteName_TextBox. By design, it is because users will first interact with the form either by keyboard or mouse before they can access the piano note button remotely. |

## B. Exception Handling
Based on the requirement, this application has met the objective of helping non-professional pianists by allowing them to view the text of piano notes in different states. In addition, this application can handle the keyboard inputs and play the exact piano notes either clicked directly or remotely by users, and users can adjust the current octave to play higher or lower pitches. Besides, there were minor issues related to button highlighting. First, the button is supposed to be blue highlighted when users use the mouse to click the button directly like when using the keyboard. Second, users can use the arrows “Left” and “Right” to navigate to the button and then press the “Spacebar” to click it instead of pressing the exact key that matches the button tag. Still, the button has the same result as the mouse clicking.

However, this application needs several critical fixes to improve its audio management and responsiveness. First, this application fails to perform automatic ascent order of these sources sorting due to the unavailability of the SoundPlayer array. In addition, the main reason the parameter in Add_SoundPlayer(Stream ResourcePath) must be Stream is to avoid using a null string to get audio directly from its file path. By means,  the programmer must add these sources in Properties. Resources to ensure they can be usable as Stream instances instead of finding their file path. Second, this application plays the incorrect note or gets delayed responses when encountering multiple keyboard inputs in a short time. During the debugging process, the audio-playing process overlaps between piano notes and even prevents playing audio, even though this application captures the correct key from the keyboard. In other words, continuously typing from the keyboard will result in these logical errors. The last improvement will be learning enhancement. This application misses the most important feature of allowing users to choose random music sheets to test their memory. With this feature, this application can clarify whether users understand how to play the music sheet and can play completed songs.

### 1. Without Button Interaction
State 1 of PianoTextReview_DomainUpDown
<img width="870" height="364" alt="image" src="https://github.com/user-attachments/assets/5431fd30-284f-4f28-b79e-eee321ab1687" />

State 2 of PianoTextReview_DomainUpDown
<img width="870" height="364" alt="image" src="https://github.com/user-attachments/assets/796af89a-88de-44dc-b540-a38ff9e61c1c" />

State 3 of PianoTextReview_DomainUpDown
<img width="870" height="364" alt="image" src="https://github.com/user-attachments/assets/2c04b067-6816-44e7-af14-850964b914ff" />

### 2. Mouse Clicking vs Keyboard Pressing
Example: Click Note G (Mouse Clicking)
<img width="870" height="364" alt="image" src="https://github.com/user-attachments/assets/9bf310d8-1185-4ce7-bda0-6706e274a216" />

Example: Click Note G (Press “B” on the keyboard)
<img width="870" height="364" alt="image" src="https://github.com/user-attachments/assets/1fa7f4d5-d396-453a-a243-b2b962a53cf9" />

Example: Click Note E (Mouse clicking after Note G is highlighted)
<img width="870" height="364" alt="image" src="https://github.com/user-attachments/assets/af86032c-426c-40ab-94dd-774521051009" />

### 3. Press the Spacebar (Use Left or Right to Navigate the Button)
Example: Navigate and Hold the Spacebar to Note G
<img width="870" height="364" alt="image" src="https://github.com/user-attachments/assets/1bcb690a-c379-4e19-bdff-bc0de50b04e2" />

Example: Release the Spacebar (When Note G is held)
<img width="870" height="364" alt="image" src="https://github.com/user-attachments/assets/8f212ef1-efa2-474e-8d61-7a32e9318300" />


























