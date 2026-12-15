using System.Media;
using VirtualPianoTutor.Properties;
using static VirtualPianoTutor.PianoNote_Functions;

namespace VirtualPianoTutor
{
    class PianoNote_Arrays
    {
        // Groups of Piano Notes based on Character Cases
        // Audio Sourses from Properties.Resources
        /*
        Template:
        NoteX = new SoundPlayer[]
        {
            Add_SoundPlayer(Resources.x1),
            Add_SoundPlayer(Resources.x2),
            ...
            Add_SoundPlayer(Resources.x7),
        }
        NoteX is the name of your note type
        The number after each element name is presented as the pitch level of the octave
        Your must add each element in ascdending order!
        Ex: "Properties.Resources.x1" => Index 0, Octave 1
        */
        internal static SoundPlayer[] NoteC = new SoundPlayer[]
        {
            Add_SoundPlayer(Resources.c1),
            Add_SoundPlayer(Resources.c2),
            Add_SoundPlayer(Resources.c3),
            Add_SoundPlayer(Resources.c4),
            Add_SoundPlayer(Resources.c5),
            Add_SoundPlayer(Resources.c6),
            Add_SoundPlayer(Resources.c7),
        };
        internal static SoundPlayer[] NoteD = new SoundPlayer[]
        {
            Add_SoundPlayer(Resources.d1),
            Add_SoundPlayer(Resources.d2),
            Add_SoundPlayer(Resources.d3),
            Add_SoundPlayer(Resources.d4),
            Add_SoundPlayer(Resources.d5),
            Add_SoundPlayer(Resources.d6),
            Add_SoundPlayer(Resources.d7),
        };
        internal static SoundPlayer[] NoteE = new SoundPlayer[]
        {
             Add_SoundPlayer(Resources.e1),
             Add_SoundPlayer(Resources.e2),
             Add_SoundPlayer(Resources.e3),
             Add_SoundPlayer(Resources.e4),
             Add_SoundPlayer(Resources.e5),
             Add_SoundPlayer(Resources.e6),
             Add_SoundPlayer(Resources.e7),
        };
        internal static SoundPlayer[] NoteF = new SoundPlayer[]
        {
            Add_SoundPlayer(Resources.f1),
            Add_SoundPlayer(Resources.f2),
            Add_SoundPlayer(Resources.f3),
            Add_SoundPlayer(Resources.f4),
            Add_SoundPlayer(Resources.f5),
            Add_SoundPlayer(Resources.f6),
            Add_SoundPlayer(Resources.f7),
        };
        internal static SoundPlayer[] NoteG = new SoundPlayer[]
        {
            Add_SoundPlayer(Resources.g1),
            Add_SoundPlayer(Resources.g2),
            Add_SoundPlayer(Resources.g3),
            Add_SoundPlayer(Resources.g4),
            Add_SoundPlayer(Resources.g5),
            Add_SoundPlayer(Resources.g6),
            Add_SoundPlayer(Resources.g7),
        };
        internal static SoundPlayer[] NoteA = new SoundPlayer[]
        {
            Add_SoundPlayer(Resources.a1),
            Add_SoundPlayer(Resources.a2),
            Add_SoundPlayer(Resources.a3),
            Add_SoundPlayer(Resources.a4),
            Add_SoundPlayer(Resources.a5),
            Add_SoundPlayer(Resources.a6),
            Add_SoundPlayer(Resources.a7),
        };
        internal static SoundPlayer[] NoteB = new SoundPlayer[]
        {
            Add_SoundPlayer(Resources.b1),
            Add_SoundPlayer(Resources.b2),
            Add_SoundPlayer(Resources.b3),
            Add_SoundPlayer(Resources.b4),
            Add_SoundPlayer(Resources.b5),
            Add_SoundPlayer(Resources.b6),
            Add_SoundPlayer(Resources.b7),
        };
        internal static SoundPlayer[] NoteCSharp = new SoundPlayer[]
        {
            Add_SoundPlayer(Resources.c1_sharp),
            Add_SoundPlayer(Resources.c2_sharp),
            Add_SoundPlayer(Resources.c3_sharp),
            Add_SoundPlayer(Resources.c4_sharp),
            Add_SoundPlayer(Resources.c5_sharp),
            Add_SoundPlayer(Resources.c6_sharp),
            Add_SoundPlayer(Resources.c7_sharp),
        };
        internal static SoundPlayer[] NoteDSharp = new SoundPlayer[]
        {
            Add_SoundPlayer(Resources.d1_sharp),
            Add_SoundPlayer(Resources.d2_sharp),
            Add_SoundPlayer(Resources.d3_sharp),
            Add_SoundPlayer(Resources.d4_sharp),
            Add_SoundPlayer(Resources.d5_sharp),
            Add_SoundPlayer(Resources.d6_sharp),
            Add_SoundPlayer(Resources.d7_sharp),
        };
        internal static SoundPlayer[] NoteFSharp = new SoundPlayer[]
        {
            Add_SoundPlayer(Resources.f1_sharp),
            Add_SoundPlayer(Resources.f2_sharp),
            Add_SoundPlayer(Resources.f3_sharp),
            Add_SoundPlayer(Resources.f4_sharp),
            Add_SoundPlayer(Resources.f5_sharp),
            Add_SoundPlayer(Resources.f6_sharp),
            Add_SoundPlayer(Resources.f7_sharp),
        };
        internal static SoundPlayer[] NoteGSharp = new SoundPlayer[]
        {
            Add_SoundPlayer(Resources.g1_sharp),
            Add_SoundPlayer(Resources.g2_sharp),
            Add_SoundPlayer(Resources.g3_sharp),
            Add_SoundPlayer(Resources.g4_sharp),
            Add_SoundPlayer(Resources.g5_sharp),
            Add_SoundPlayer(Resources.g6_sharp),
            Add_SoundPlayer(Resources.g7_sharp),
        };
        internal static SoundPlayer[] NoteASharp = new SoundPlayer[]
        {
             Add_SoundPlayer(Resources.a1_sharp),
             Add_SoundPlayer(Resources.a2_sharp),
             Add_SoundPlayer(Resources.a3_sharp),
             Add_SoundPlayer(Resources.a4_sharp),
             Add_SoundPlayer(Resources.a5_sharp),
             Add_SoundPlayer(Resources.a6_sharp),
             Add_SoundPlayer(Resources.a7_sharp),
        };
    }
};
