
namespace VirtualPianoTutor
{
    partial class Piano_Form
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            Octave_TrackBar = new TrackBar();
            PianoNotes_Panel = new Panel();
            NoteASharp_Button = new Button();
            NoteGSharp_Button = new Button();
            NoteFSharp_Button = new Button();
            NoteCSharp_Button = new Button();
            NoteDSharp_Button = new Button();
            NoteB_Button = new Button();
            NoteD_Button = new Button();
            NoteC_Button = new Button();
            NoteF_Button = new Button();
            NoteA_Button = new Button();
            NoteE_Button = new Button();
            NoteG_Button = new Button();
            PianoTextReview_DomainUpDown = new DomainUpDown();
            PianoNoteName_TextBox = new TextBox();
            ((System.ComponentModel.ISupportInitialize)Octave_TrackBar).BeginInit();
            PianoNotes_Panel.SuspendLayout();
            SuspendLayout();
            // 
            // Octave_TrackBar
            // 
            Octave_TrackBar.BackColor = Color.DimGray;
            Octave_TrackBar.Cursor = Cursors.Hand;
            Octave_TrackBar.Dock = DockStyle.Right;
            Octave_TrackBar.LargeChange = 1;
            Octave_TrackBar.Location = new Point(732, 0);
            Octave_TrackBar.Maximum = 7;
            Octave_TrackBar.Minimum = 1;
            Octave_TrackBar.Name = "Octave_TrackBar";
            Octave_TrackBar.Orientation = Orientation.Vertical;
            Octave_TrackBar.RightToLeft = RightToLeft.No;
            Octave_TrackBar.Size = new Size(56, 293);
            Octave_TrackBar.TabIndex = 15;
            Octave_TrackBar.Value = 4;
            Octave_TrackBar.Scroll += Octave_TrackBar_Scroll;
            // 
            // PianoNotes_Panel
            // 
            PianoNotes_Panel.BackColor = Color.Silver;
            PianoNotes_Panel.BorderStyle = BorderStyle.FixedSingle;
            PianoNotes_Panel.Controls.Add(NoteASharp_Button);
            PianoNotes_Panel.Controls.Add(NoteGSharp_Button);
            PianoNotes_Panel.Controls.Add(NoteFSharp_Button);
            PianoNotes_Panel.Controls.Add(NoteCSharp_Button);
            PianoNotes_Panel.Controls.Add(NoteDSharp_Button);
            PianoNotes_Panel.Controls.Add(NoteB_Button);
            PianoNotes_Panel.Controls.Add(NoteD_Button);
            PianoNotes_Panel.Controls.Add(NoteC_Button);
            PianoNotes_Panel.Controls.Add(NoteF_Button);
            PianoNotes_Panel.Controls.Add(NoteA_Button);
            PianoNotes_Panel.Controls.Add(NoteE_Button);
            PianoNotes_Panel.Controls.Add(NoteG_Button);
            PianoNotes_Panel.Location = new Point(12, 32);
            PianoNotes_Panel.Name = "PianoNotes_Panel";
            PianoNotes_Panel.Size = new Size(714, 228);
            PianoNotes_Panel.TabIndex = 13;
            // 
            // NoteASharp_Button
            // 
            NoteASharp_Button.Anchor = AnchorStyles.Bottom;
            NoteASharp_Button.BackColor = Color.DimGray;
            NoteASharp_Button.Cursor = Cursors.Hand;
            NoteASharp_Button.FlatAppearance.BorderColor = Color.Silver;
            NoteASharp_Button.FlatAppearance.BorderSize = 6;
            NoteASharp_Button.FlatAppearance.CheckedBackColor = SystemColors.Highlight;
            NoteASharp_Button.FlatStyle = FlatStyle.Flat;
            NoteASharp_Button.Font = new Font("Agency FB", 16.2F, FontStyle.Bold, GraphicsUnit.Point);
            NoteASharp_Button.ForeColor = Color.White;
            NoteASharp_Button.Location = new Point(477, 31);
            NoteASharp_Button.Name = "NoteASharp_Button";
            NoteASharp_Button.Size = new Size(61, 112);
            NoteASharp_Button.TabIndex = 9;
            NoteASharp_Button.Tag = "J";
            NoteASharp_Button.Text = "A#";
            NoteASharp_Button.UseVisualStyleBackColor = false;
            NoteASharp_Button.Click += NoteASharp_Button_Click;
            // 
            // NoteGSharp_Button
            // 
            NoteGSharp_Button.Anchor = AnchorStyles.Bottom;
            NoteGSharp_Button.BackColor = Color.DimGray;
            NoteGSharp_Button.Cursor = Cursors.Hand;
            NoteGSharp_Button.FlatAppearance.BorderColor = Color.Silver;
            NoteGSharp_Button.FlatAppearance.BorderSize = 6;
            NoteGSharp_Button.FlatAppearance.CheckedBackColor = SystemColors.Highlight;
            NoteGSharp_Button.FlatStyle = FlatStyle.Flat;
            NoteGSharp_Button.Font = new Font("Agency FB", 16.2F, FontStyle.Bold, GraphicsUnit.Point);
            NoteGSharp_Button.ForeColor = Color.White;
            NoteGSharp_Button.Location = new Point(574, 31);
            NoteGSharp_Button.Name = "NoteGSharp_Button";
            NoteGSharp_Button.Size = new Size(62, 112);
            NoteGSharp_Button.TabIndex = 10;
            NoteGSharp_Button.Tag = "H";
            NoteGSharp_Button.Text = "G#";
            NoteGSharp_Button.UseVisualStyleBackColor = false;
            NoteGSharp_Button.Click += NoteGSharp_Button_Click;
            // 
            // NoteFSharp_Button
            // 
            NoteFSharp_Button.Anchor = AnchorStyles.Bottom;
            NoteFSharp_Button.BackColor = Color.DimGray;
            NoteFSharp_Button.Cursor = Cursors.Hand;
            NoteFSharp_Button.FlatAppearance.BorderColor = Color.Silver;
            NoteFSharp_Button.FlatAppearance.BorderSize = 6;
            NoteFSharp_Button.FlatAppearance.CheckedBackColor = SystemColors.Highlight;
            NoteFSharp_Button.FlatStyle = FlatStyle.Flat;
            NoteFSharp_Button.Font = new Font("Agency FB", 16.2F, FontStyle.Bold, GraphicsUnit.Point);
            NoteFSharp_Button.ForeColor = Color.White;
            NoteFSharp_Button.Location = new Point(376, 31);
            NoteFSharp_Button.Name = "NoteFSharp_Button";
            NoteFSharp_Button.Size = new Size(60, 112);
            NoteFSharp_Button.TabIndex = 7;
            NoteFSharp_Button.Tag = "G";
            NoteFSharp_Button.Text = "F#";
            NoteFSharp_Button.UseVisualStyleBackColor = false;
            NoteFSharp_Button.Click += NoteFSharp_Button_Click;
            // 
            // NoteCSharp_Button
            // 
            NoteCSharp_Button.Anchor = AnchorStyles.Bottom;
            NoteCSharp_Button.BackColor = Color.DimGray;
            NoteCSharp_Button.Cursor = Cursors.Hand;
            NoteCSharp_Button.FlatAppearance.BorderColor = Color.Silver;
            NoteCSharp_Button.FlatAppearance.BorderSize = 6;
            NoteCSharp_Button.FlatAppearance.CheckedBackColor = SystemColors.Highlight;
            NoteCSharp_Button.FlatStyle = FlatStyle.Flat;
            NoteCSharp_Button.Font = new Font("Agency FB", 16.2F, FontStyle.Bold, GraphicsUnit.Point);
            NoteCSharp_Button.ForeColor = Color.White;
            NoteCSharp_Button.Location = new Point(76, 31);
            NoteCSharp_Button.Name = "NoteCSharp_Button";
            NoteCSharp_Button.Size = new Size(62, 112);
            NoteCSharp_Button.TabIndex = 2;
            NoteCSharp_Button.Tag = "S";
            NoteCSharp_Button.Text = "C#";
            NoteCSharp_Button.UseVisualStyleBackColor = false;
            NoteCSharp_Button.Click += NoteCSharp_Button_Click;
            // 
            // NoteDSharp_Button
            // 
            NoteDSharp_Button.Anchor = AnchorStyles.Bottom;
            NoteDSharp_Button.BackColor = Color.DimGray;
            NoteDSharp_Button.Cursor = Cursors.Hand;
            NoteDSharp_Button.FlatAppearance.BorderColor = Color.Silver;
            NoteDSharp_Button.FlatAppearance.BorderSize = 6;
            NoteDSharp_Button.FlatAppearance.CheckedBackColor = SystemColors.Highlight;
            NoteDSharp_Button.FlatStyle = FlatStyle.Flat;
            NoteDSharp_Button.Font = new Font("Agency FB", 16.2F, FontStyle.Bold, GraphicsUnit.Point);
            NoteDSharp_Button.ForeColor = Color.White;
            NoteDSharp_Button.Location = new Point(176, 31);
            NoteDSharp_Button.Name = "NoteDSharp_Button";
            NoteDSharp_Button.Size = new Size(62, 112);
            NoteDSharp_Button.TabIndex = 4;
            NoteDSharp_Button.Tag = "D";
            NoteDSharp_Button.Text = "D#";
            NoteDSharp_Button.UseVisualStyleBackColor = false;
            NoteDSharp_Button.Click += NoteDSharp_Button_Click;
            // 
            // NoteB_Button
            // 
            NoteB_Button.Anchor = AnchorStyles.Bottom;
            NoteB_Button.BackColor = Color.White;
            NoteB_Button.Cursor = Cursors.Hand;
            NoteB_Button.FlatAppearance.BorderColor = Color.Silver;
            NoteB_Button.FlatAppearance.BorderSize = 6;
            NoteB_Button.FlatAppearance.CheckedBackColor = SystemColors.Highlight;
            NoteB_Button.FlatStyle = FlatStyle.Flat;
            NoteB_Button.Font = new Font("Agency FB", 16.2F, FontStyle.Bold, GraphicsUnit.Point);
            NoteB_Button.ForeColor = Color.DimGray;
            NoteB_Button.Location = new Point(510, 31);
            NoteB_Button.Name = "NoteB_Button";
            NoteB_Button.Size = new Size(94, 170);
            NoteB_Button.TabIndex = 10;
            NoteB_Button.Tag = "M";
            NoteB_Button.Text = "B";
            NoteB_Button.TextAlign = ContentAlignment.BottomCenter;
            NoteB_Button.UseVisualStyleBackColor = false;
            NoteB_Button.Click += NoteB_Button_Click;
            // 
            // NoteD_Button
            // 
            NoteD_Button.Anchor = AnchorStyles.Bottom;
            NoteD_Button.BackColor = Color.White;
            NoteD_Button.Cursor = Cursors.Hand;
            NoteD_Button.FlatAppearance.BorderColor = Color.Silver;
            NoteD_Button.FlatAppearance.BorderSize = 6;
            NoteD_Button.FlatAppearance.CheckedBackColor = SystemColors.Highlight;
            NoteD_Button.FlatStyle = FlatStyle.Flat;
            NoteD_Button.Font = new Font("Agency FB", 16.2F, FontStyle.Bold, GraphicsUnit.Point);
            NoteD_Button.ForeColor = Color.DimGray;
            NoteD_Button.Location = new Point(110, 31);
            NoteD_Button.Name = "NoteD_Button";
            NoteD_Button.Size = new Size(94, 170);
            NoteD_Button.TabIndex = 3;
            NoteD_Button.Tag = "X";
            NoteD_Button.Text = "D";
            NoteD_Button.TextAlign = ContentAlignment.BottomCenter;
            NoteD_Button.UseVisualStyleBackColor = false;
            NoteD_Button.Click += NoteD_Button_Click;
            // 
            // NoteC_Button
            // 
            NoteC_Button.Anchor = AnchorStyles.Bottom;
            NoteC_Button.BackColor = Color.White;
            NoteC_Button.Cursor = Cursors.Hand;
            NoteC_Button.FlatAppearance.BorderColor = Color.Silver;
            NoteC_Button.FlatAppearance.BorderSize = 6;
            NoteC_Button.FlatAppearance.CheckedBackColor = SystemColors.Highlight;
            NoteC_Button.FlatStyle = FlatStyle.Flat;
            NoteC_Button.Font = new Font("Agency FB", 16.2F, FontStyle.Bold, GraphicsUnit.Point);
            NoteC_Button.ForeColor = Color.DimGray;
            NoteC_Button.Location = new Point(10, 31);
            NoteC_Button.Name = "NoteC_Button";
            NoteC_Button.Size = new Size(94, 170);
            NoteC_Button.TabIndex = 1;
            NoteC_Button.Tag = "Z";
            NoteC_Button.Text = "C";
            NoteC_Button.TextAlign = ContentAlignment.BottomCenter;
            NoteC_Button.UseVisualStyleBackColor = false;
            NoteC_Button.Click += NoteC_Button_Click;
            // 
            // NoteF_Button
            // 
            NoteF_Button.Anchor = AnchorStyles.Bottom;
            NoteF_Button.BackColor = Color.White;
            NoteF_Button.Cursor = Cursors.Hand;
            NoteF_Button.FlatAppearance.BorderColor = Color.Silver;
            NoteF_Button.FlatAppearance.BorderSize = 6;
            NoteF_Button.FlatAppearance.CheckedBackColor = SystemColors.Highlight;
            NoteF_Button.FlatStyle = FlatStyle.Flat;
            NoteF_Button.Font = new Font("Agency FB", 16.2F, FontStyle.Bold, GraphicsUnit.Point);
            NoteF_Button.ForeColor = Color.DimGray;
            NoteF_Button.Location = new Point(311, 31);
            NoteF_Button.Name = "NoteF_Button";
            NoteF_Button.Size = new Size(94, 170);
            NoteF_Button.TabIndex = 6;
            NoteF_Button.Tag = "V";
            NoteF_Button.Text = "F";
            NoteF_Button.TextAlign = ContentAlignment.BottomCenter;
            NoteF_Button.UseVisualStyleBackColor = false;
            NoteF_Button.Click += NoteF_Button_Click;
            // 
            // NoteA_Button
            // 
            NoteA_Button.Anchor = AnchorStyles.Bottom;
            NoteA_Button.BackColor = Color.White;
            NoteA_Button.Cursor = Cursors.Hand;
            NoteA_Button.FlatAppearance.BorderColor = Color.Silver;
            NoteA_Button.FlatAppearance.BorderSize = 6;
            NoteA_Button.FlatAppearance.CheckedBackColor = SystemColors.Highlight;
            NoteA_Button.FlatStyle = FlatStyle.Flat;
            NoteA_Button.Font = new Font("Agency FB", 16.2F, FontStyle.Bold, GraphicsUnit.Point);
            NoteA_Button.ForeColor = Color.DimGray;
            NoteA_Button.Location = new Point(608, 31);
            NoteA_Button.Name = "NoteA_Button";
            NoteA_Button.Size = new Size(94, 170);
            NoteA_Button.TabIndex = 11;
            NoteA_Button.Tag = "N";
            NoteA_Button.Text = "A";
            NoteA_Button.TextAlign = ContentAlignment.BottomCenter;
            NoteA_Button.UseVisualStyleBackColor = false;
            NoteA_Button.Click += NoteA_Button_Click;
            // 
            // NoteE_Button
            // 
            NoteE_Button.Anchor = AnchorStyles.Bottom;
            NoteE_Button.BackColor = Color.White;
            NoteE_Button.Cursor = Cursors.Hand;
            NoteE_Button.FlatAppearance.BorderColor = Color.Silver;
            NoteE_Button.FlatAppearance.BorderSize = 6;
            NoteE_Button.FlatAppearance.CheckedBackColor = SystemColors.Highlight;
            NoteE_Button.FlatStyle = FlatStyle.Flat;
            NoteE_Button.Font = new Font("Agency FB", 16.2F, FontStyle.Bold, GraphicsUnit.Point);
            NoteE_Button.ForeColor = Color.DimGray;
            NoteE_Button.Location = new Point(210, 31);
            NoteE_Button.Name = "NoteE_Button";
            NoteE_Button.Size = new Size(94, 170);
            NoteE_Button.TabIndex = 5;
            NoteE_Button.Tag = "C";
            NoteE_Button.Text = "E";
            NoteE_Button.TextAlign = ContentAlignment.BottomCenter;
            NoteE_Button.UseVisualStyleBackColor = false;
            NoteE_Button.Click += NoteE_Button_Click;
            // 
            // NoteG_Button
            // 
            NoteG_Button.Anchor = AnchorStyles.Bottom;
            NoteG_Button.BackColor = Color.White;
            NoteG_Button.Cursor = Cursors.Hand;
            NoteG_Button.FlatAppearance.BorderColor = Color.Silver;
            NoteG_Button.FlatAppearance.BorderSize = 6;
            NoteG_Button.FlatAppearance.CheckedBackColor = SystemColors.Highlight;
            NoteG_Button.FlatStyle = FlatStyle.Flat;
            NoteG_Button.Font = new Font("Agency FB", 16.2F, FontStyle.Bold, GraphicsUnit.Point);
            NoteG_Button.ForeColor = Color.DimGray;
            NoteG_Button.Location = new Point(409, 31);
            NoteG_Button.Name = "NoteG_Button";
            NoteG_Button.Size = new Size(94, 170);
            NoteG_Button.TabIndex = 8;
            NoteG_Button.Tag = "B";
            NoteG_Button.Text = "G";
            NoteG_Button.TextAlign = ContentAlignment.BottomCenter;
            NoteG_Button.UseVisualStyleBackColor = false;
            NoteG_Button.Click += NoteG_Button_Click;
            // 
            // PianoTextReview_DomainUpDown
            // 
            PianoTextReview_DomainUpDown.BackColor = Color.White;
            PianoTextReview_DomainUpDown.BorderStyle = BorderStyle.None;
            PianoTextReview_DomainUpDown.Cursor = Cursors.Hand;
            PianoTextReview_DomainUpDown.Font = new Font("Agency FB", 16.2F, FontStyle.Regular, GraphicsUnit.Point);
            PianoTextReview_DomainUpDown.ForeColor = Color.DimGray;
            PianoTextReview_DomainUpDown.Items.Add("Hide Text of Piano Note");
            PianoTextReview_DomainUpDown.Items.Add("Review Keyboard Chararters");
            PianoTextReview_DomainUpDown.Items.Add("Review Name of Piano Note");
            PianoTextReview_DomainUpDown.Location = new Point(23, 13);
            PianoTextReview_DomainUpDown.Name = "PianoTextReview_DomainUpDown";
            PianoTextReview_DomainUpDown.ReadOnly = true;
            PianoTextReview_DomainUpDown.Size = new Size(278, 35);
            PianoTextReview_DomainUpDown.TabIndex = 12;
            PianoTextReview_DomainUpDown.Text = "Review Name of Piano Note";
            PianoTextReview_DomainUpDown.TextAlign = HorizontalAlignment.Center;
            PianoTextReview_DomainUpDown.SelectedItemChanged += PianoTextReview_DomainUpDown_SelectedItemChanged;
            // 
            // PianoNoteName_TextBox
            // 
            PianoNoteName_TextBox.BackColor = Color.Gray;
            PianoNoteName_TextBox.BorderStyle = BorderStyle.None;
            PianoNoteName_TextBox.Font = new Font("Agency FB", 16.2F, FontStyle.Bold, GraphicsUnit.Point);
            PianoNoteName_TextBox.ForeColor = Color.White;
            PianoNoteName_TextBox.Location = new Point(323, 241);
            PianoNoteName_TextBox.Name = "PianoNoteName_TextBox";
            PianoNoteName_TextBox.ReadOnly = true;
            PianoNoteName_TextBox.Size = new Size(94, 33);
            PianoNoteName_TextBox.TabIndex = 14;
            PianoNoteName_TextBox.Text = "?";
            PianoNoteName_TextBox.TextAlign = HorizontalAlignment.Center;
            PianoNoteName_TextBox.Visible = false;
            // 
            // Piano_Form
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSize = true;
            BackColor = Color.DimGray;
            ClientSize = new Size(788, 293);
            Controls.Add(PianoNoteName_TextBox);
            Controls.Add(PianoTextReview_DomainUpDown);
            Controls.Add(Octave_TrackBar);
            Controls.Add(PianoNotes_Panel);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            KeyPreview = true;
            MaximizeBox = false;
            MdiChildrenMinimizedAnchorBottom = false;
            MinimizeBox = false;
            Name = "Piano_Form";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Virtual Piano Practice";
            Load += Piano_Form_Load;
            KeyDown += Piano_Form_KeyDown;
            ((System.ComponentModel.ISupportInitialize)Octave_TrackBar).EndInit();
            PianoNotes_Panel.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private TrackBar Octave_TrackBar;
        private Panel PianoNotes_Panel;
        private Button NoteC_Button;
        private Button NoteD_Button;
        private Button NoteE_Button;
        private Button NoteF_Button;
        private Button NoteG_Button;
        private Button NoteA_Button;
        private Button NoteB_Button;
        private Button NoteCSharp_Button;
        private Button NoteDSharp_Button;
        private Button NoteFSharp_Button;
        private Button NoteGSharp_Button;
        private Button NoteASharp_Button;
        private DomainUpDown PianoTextReview_DomainUpDown;
        private TextBox PianoNoteName_TextBox;
    }
}
