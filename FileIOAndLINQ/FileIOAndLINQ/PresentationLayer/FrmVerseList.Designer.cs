namespace FileIOAndLINQ.PresentationLayer
{
    partial class FrmVerseList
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
            this.components = new System.ComponentModel.Container();
            this.mnsFileActions = new System.Windows.Forms.MenuStrip();
            this.tsmFile = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmSave = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmLoad = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmExit = new System.Windows.Forms.ToolStripMenuItem();
            this.grpAddVerse = new System.Windows.Forms.GroupBox();
            this.lblBook = new System.Windows.Forms.Label();
            this.cmbVerseBook = new System.Windows.Forms.ComboBox();
            this.lblBookError = new System.Windows.Forms.Label();
            this.lblChapter = new System.Windows.Forms.Label();
            this.txtVerseChapter = new System.Windows.Forms.TextBox();
            this.lblChapterError = new System.Windows.Forms.Label();
            this.lblVerse = new System.Windows.Forms.Label();
            this.txtVerseVerse = new System.Windows.Forms.TextBox();
            this.lblVerseError = new System.Windows.Forms.Label();
            this.lblText = new System.Windows.Forms.Label();
            this.txtVerseText = new System.Windows.Forms.TextBox();
            this.lblTextError = new System.Windows.Forms.Label();
            this.lblMeaning = new System.Windows.Forms.Label();
            this.txtVerseMeaning = new System.Windows.Forms.TextBox();
            this.lblMeaningError = new System.Windows.Forms.Label();
            this.lblImportance = new System.Windows.Forms.Label();
            this.nudVerseImportance = new System.Windows.Forms.NumericUpDown();
            this.lblImportanceError = new System.Windows.Forms.Label();
            this.btnAddVerse = new System.Windows.Forms.Button();
            this.grpFilterAndSort = new System.Windows.Forms.GroupBox();
            this.rdoShowAll = new System.Windows.Forms.RadioButton();
            this.rdoShowLeastImportant = new System.Windows.Forms.RadioButton();
            this.rdoShowMostImportant = new System.Windows.Forms.RadioButton();
            this.trbNumberToShow = new System.Windows.Forms.TrackBar();
            this.dgvVerseDisplay = new System.Windows.Forms.DataGridView();
            this.mnsFileActions.SuspendLayout();
            this.grpAddVerse.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudVerseImportance)).BeginInit();
            this.grpFilterAndSort.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trbNumberToShow)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvVerseDisplay)).BeginInit();
            this.SuspendLayout();
            //
            // mnsFileActions
            //
            this.mnsFileActions.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsmFile});
            this.mnsFileActions.Location = new System.Drawing.Point(0, 0);
            this.mnsFileActions.Name = "mnsFileActions";
            this.mnsFileActions.Size = new System.Drawing.Size(984, 24);
            this.mnsFileActions.TabIndex = 0;
            this.mnsFileActions.Text = "menuStrip1";
            //
            // tsmFile
            //
            this.tsmFile.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsmSave,
            this.tsmLoad,
            this.tsmExit});
            this.tsmFile.Name = "tsmFile";
            this.tsmFile.Size = new System.Drawing.Size(37, 20);
            this.tsmFile.Text = "File";
            //
            // tsmSave
            //
            this.tsmSave.Name = "tsmSave";
            this.tsmSave.Size = new System.Drawing.Size(100, 22);
            this.tsmSave.Text = "Save";
            this.tsmSave.Click += new System.EventHandler(this.TsmSaveClickEH);
            //
            // tsmLoad
            //
            this.tsmLoad.Name = "tsmLoad";
            this.tsmLoad.Size = new System.Drawing.Size(100, 22);
            this.tsmLoad.Text = "Load";
            this.tsmLoad.Click += new System.EventHandler(this.TsmLoadClickEH);
            //
            // tsmExit
            //
            this.tsmExit.Name = "tsmExit";
            this.tsmExit.Size = new System.Drawing.Size(100, 22);
            this.tsmExit.Text = "Exit";
            this.tsmExit.Click += new System.EventHandler(this.TsmExitClickEH);
            //
            // grpAddVerse
            //
            this.grpAddVerse.Controls.Add(this.lblBook);
            this.grpAddVerse.Controls.Add(this.cmbVerseBook);
            this.grpAddVerse.Controls.Add(this.lblBookError);
            this.grpAddVerse.Controls.Add(this.lblChapter);
            this.grpAddVerse.Controls.Add(this.txtVerseChapter);
            this.grpAddVerse.Controls.Add(this.lblChapterError);
            this.grpAddVerse.Controls.Add(this.lblVerse);
            this.grpAddVerse.Controls.Add(this.txtVerseVerse);
            this.grpAddVerse.Controls.Add(this.lblVerseError);
            this.grpAddVerse.Controls.Add(this.lblText);
            this.grpAddVerse.Controls.Add(this.txtVerseText);
            this.grpAddVerse.Controls.Add(this.lblTextError);
            this.grpAddVerse.Controls.Add(this.lblMeaning);
            this.grpAddVerse.Controls.Add(this.txtVerseMeaning);
            this.grpAddVerse.Controls.Add(this.lblMeaningError);
            this.grpAddVerse.Controls.Add(this.lblImportance);
            this.grpAddVerse.Controls.Add(this.nudVerseImportance);
            this.grpAddVerse.Controls.Add(this.lblImportanceError);
            this.grpAddVerse.Controls.Add(this.btnAddVerse);
            this.grpAddVerse.Location = new System.Drawing.Point(12, 27);
            this.grpAddVerse.Name = "grpAddVerse";
            this.grpAddVerse.Size = new System.Drawing.Size(300, 480);
            this.grpAddVerse.TabIndex = 1;
            this.grpAddVerse.TabStop = false;
            this.grpAddVerse.Text = "Add A Bible Verse";
            //
            // lblBook
            //
            this.lblBook.AutoSize = true;
            this.lblBook.Location = new System.Drawing.Point(15, 30);
            this.lblBook.Name = "lblBook";
            this.lblBook.Size = new System.Drawing.Size(32, 15);
            this.lblBook.TabIndex = 0;
            this.lblBook.Text = "Book:";
            //
            // cmbVerseBook
            //
            this.cmbVerseBook.FormattingEnabled = true;
            this.cmbVerseBook.Location = new System.Drawing.Point(90, 27);
            this.cmbVerseBook.Name = "cmbVerseBook";
            this.cmbVerseBook.Size = new System.Drawing.Size(190, 23);
            this.cmbVerseBook.TabIndex = 1;
            this.cmbVerseBook.Leave += new System.EventHandler(this.CmbVerseBookLeaveEH);
            //
            // lblBookError
            //
            this.lblBookError.AutoSize = true;
            this.lblBookError.ForeColor = System.Drawing.Color.Red;
            this.lblBookError.Location = new System.Drawing.Point(87, 53);
            this.lblBookError.Name = "lblBookError";
            this.lblBookError.Size = new System.Drawing.Size(66, 15);
            this.lblBookError.TabIndex = 2;
            this.lblBookError.Text = "Book Error";
            //
            // lblChapter
            //
            this.lblChapter.AutoSize = true;
            this.lblChapter.Location = new System.Drawing.Point(15, 75);
            this.lblChapter.Name = "lblChapter";
            this.lblChapter.Size = new System.Drawing.Size(52, 15);
            this.lblChapter.TabIndex = 3;
            this.lblChapter.Text = "Chapter:";
            //
            // txtVerseChapter
            //
            this.txtVerseChapter.Location = new System.Drawing.Point(90, 72);
            this.txtVerseChapter.Name = "txtVerseChapter";
            this.txtVerseChapter.Size = new System.Drawing.Size(190, 23);
            this.txtVerseChapter.TabIndex = 4;
            this.txtVerseChapter.Leave += new System.EventHandler(this.TxtVerseChapterLeaveEH);
            //
            // lblChapterError
            //
            this.lblChapterError.AutoSize = true;
            this.lblChapterError.ForeColor = System.Drawing.Color.Red;
            this.lblChapterError.Location = new System.Drawing.Point(87, 98);
            this.lblChapterError.Name = "lblChapterError";
            this.lblChapterError.Size = new System.Drawing.Size(87, 15);
            this.lblChapterError.TabIndex = 5;
            this.lblChapterError.Text = "Chapter Error";
            //
            // lblVerse
            //
            this.lblVerse.AutoSize = true;
            this.lblVerse.Location = new System.Drawing.Point(15, 120);
            this.lblVerse.Name = "lblVerse";
            this.lblVerse.Size = new System.Drawing.Size(38, 15);
            this.lblVerse.TabIndex = 6;
            this.lblVerse.Text = "Verse:";
            //
            // txtVerseVerse
            //
            this.txtVerseVerse.Location = new System.Drawing.Point(90, 117);
            this.txtVerseVerse.Name = "txtVerseVerse";
            this.txtVerseVerse.Size = new System.Drawing.Size(190, 23);
            this.txtVerseVerse.TabIndex = 7;
            this.txtVerseVerse.Leave += new System.EventHandler(this.TxtVerseVerseLeaveEH);
            //
            // lblVerseError
            //
            this.lblVerseError.AutoSize = true;
            this.lblVerseError.ForeColor = System.Drawing.Color.Red;
            this.lblVerseError.Location = new System.Drawing.Point(87, 143);
            this.lblVerseError.Name = "lblVerseError";
            this.lblVerseError.Size = new System.Drawing.Size(68, 15);
            this.lblVerseError.TabIndex = 8;
            this.lblVerseError.Text = "Verse Error";
            //
            // lblText
            //
            this.lblText.AutoSize = true;
            this.lblText.Location = new System.Drawing.Point(15, 165);
            this.lblText.Name = "lblText";
            this.lblText.Size = new System.Drawing.Size(31, 15);
            this.lblText.TabIndex = 9;
            this.lblText.Text = "Text:";
            //
            // txtVerseText
            //
            this.txtVerseText.Location = new System.Drawing.Point(90, 162);
            this.txtVerseText.Multiline = true;
            this.txtVerseText.Name = "txtVerseText";
            this.txtVerseText.Size = new System.Drawing.Size(190, 60);
            this.txtVerseText.TabIndex = 10;
            this.txtVerseText.Leave += new System.EventHandler(this.TxtVerseTextLeaveEH);
            //
            // lblTextError
            //
            this.lblTextError.AutoSize = true;
            this.lblTextError.ForeColor = System.Drawing.Color.Red;
            this.lblTextError.Location = new System.Drawing.Point(87, 225);
            this.lblTextError.Name = "lblTextError";
            this.lblTextError.Size = new System.Drawing.Size(63, 15);
            this.lblTextError.TabIndex = 11;
            this.lblTextError.Text = "Text Error";
            //
            // lblMeaning
            //
            this.lblMeaning.AutoSize = true;
            this.lblMeaning.Location = new System.Drawing.Point(15, 248);
            this.lblMeaning.Name = "lblMeaning";
            this.lblMeaning.Size = new System.Drawing.Size(56, 15);
            this.lblMeaning.TabIndex = 12;
            this.lblMeaning.Text = "Meaning:";
            //
            // txtVerseMeaning
            //
            this.txtVerseMeaning.Location = new System.Drawing.Point(90, 245);
            this.txtVerseMeaning.Multiline = true;
            this.txtVerseMeaning.Name = "txtVerseMeaning";
            this.txtVerseMeaning.Size = new System.Drawing.Size(190, 60);
            this.txtVerseMeaning.TabIndex = 13;
            this.txtVerseMeaning.Leave += new System.EventHandler(this.TxtVerseMeaningLeaveEH);
            //
            // lblMeaningError
            //
            this.lblMeaningError.AutoSize = true;
            this.lblMeaningError.ForeColor = System.Drawing.Color.Red;
            this.lblMeaningError.Location = new System.Drawing.Point(87, 308);
            this.lblMeaningError.Name = "lblMeaningError";
            this.lblMeaningError.Size = new System.Drawing.Size(91, 15);
            this.lblMeaningError.TabIndex = 14;
            this.lblMeaningError.Text = "Meaning Error";
            //
            // lblImportance
            //
            this.lblImportance.AutoSize = true;
            this.lblImportance.Location = new System.Drawing.Point(15, 331);
            this.lblImportance.Name = "lblImportance";
            this.lblImportance.Size = new System.Drawing.Size(68, 15);
            this.lblImportance.TabIndex = 15;
            this.lblImportance.Text = "Importance:";
            //
            // nudVerseImportance
            //
            this.nudVerseImportance.Location = new System.Drawing.Point(90, 329);
            this.nudVerseImportance.Maximum = new decimal(new int[] { 10, 0, 0, 0 });
            this.nudVerseImportance.Name = "nudVerseImportance";
            this.nudVerseImportance.Size = new System.Drawing.Size(190, 23);
            this.nudVerseImportance.TabIndex = 16;
            this.nudVerseImportance.Leave += new System.EventHandler(this.NudVerseImportanceLeaveEH);
            //
            // lblImportanceError
            //
            this.lblImportanceError.AutoSize = true;
            this.lblImportanceError.ForeColor = System.Drawing.Color.Red;
            this.lblImportanceError.Location = new System.Drawing.Point(87, 355);
            this.lblImportanceError.Name = "lblImportanceError";
            this.lblImportanceError.Size = new System.Drawing.Size(102, 15);
            this.lblImportanceError.TabIndex = 17;
            this.lblImportanceError.Text = "Importance Error";
            //
            // btnAddVerse
            //
            this.btnAddVerse.Location = new System.Drawing.Point(90, 385);
            this.btnAddVerse.Name = "btnAddVerse";
            this.btnAddVerse.Size = new System.Drawing.Size(120, 30);
            this.btnAddVerse.TabIndex = 18;
            this.btnAddVerse.Text = "Add Verse";
            this.btnAddVerse.UseVisualStyleBackColor = true;
            this.btnAddVerse.Click += new System.EventHandler(this.BtnAddVerseClickEH);
            //
            // grpFilterAndSort
            //
            this.grpFilterAndSort.Controls.Add(this.rdoShowAll);
            this.grpFilterAndSort.Controls.Add(this.rdoShowLeastImportant);
            this.grpFilterAndSort.Controls.Add(this.rdoShowMostImportant);
            this.grpFilterAndSort.Location = new System.Drawing.Point(12, 513);
            this.grpFilterAndSort.Name = "grpFilterAndSort";
            this.grpFilterAndSort.Size = new System.Drawing.Size(300, 120);
            this.grpFilterAndSort.TabIndex = 2;
            this.grpFilterAndSort.TabStop = false;
            this.grpFilterAndSort.Text = "Filter And Sort";
            //
            // rdoShowAll
            //
            this.rdoShowAll.AutoSize = true;
            this.rdoShowAll.Location = new System.Drawing.Point(15, 25);
            this.rdoShowAll.Name = "rdoShowAll";
            this.rdoShowAll.Size = new System.Drawing.Size(69, 19);
            this.rdoShowAll.TabIndex = 0;
            this.rdoShowAll.Text = "Show All";
            this.rdoShowAll.UseVisualStyleBackColor = true;
            this.rdoShowAll.CheckedChanged += new System.EventHandler(this.RdoShowAllCheckedChangedEH);
            //
            // rdoShowLeastImportant
            //
            this.rdoShowLeastImportant.AutoSize = true;
            this.rdoShowLeastImportant.Location = new System.Drawing.Point(15, 55);
            this.rdoShowLeastImportant.Name = "rdoShowLeastImportant";
            this.rdoShowLeastImportant.Size = new System.Drawing.Size(130, 19);
            this.rdoShowLeastImportant.TabIndex = 1;
            this.rdoShowLeastImportant.Text = "Show Least Important";
            this.rdoShowLeastImportant.UseVisualStyleBackColor = true;
            this.rdoShowLeastImportant.CheckedChanged += new System.EventHandler(this.RdoShowLeastImportantCheckChangedEH);
            //
            // rdoShowMostImportant
            //
            this.rdoShowMostImportant.AutoSize = true;
            this.rdoShowMostImportant.Location = new System.Drawing.Point(15, 85);
            this.rdoShowMostImportant.Name = "rdoShowMostImportant";
            this.rdoShowMostImportant.Size = new System.Drawing.Size(129, 19);
            this.rdoShowMostImportant.TabIndex = 2;
            this.rdoShowMostImportant.Text = "Show Most Important";
            this.rdoShowMostImportant.UseVisualStyleBackColor = true;
            this.rdoShowMostImportant.CheckedChanged += new System.EventHandler(this.RdoShowMostImportantCheckedChangedEH);
            //
            // trbNumberToShow
            //
            this.trbNumberToShow.Location = new System.Drawing.Point(12, 640);
            this.trbNumberToShow.Name = "trbNumberToShow";
            this.trbNumberToShow.Size = new System.Drawing.Size(300, 45);
            this.trbNumberToShow.TabIndex = 3;
            this.trbNumberToShow.Scroll += new System.EventHandler(this.TrbNumberToShowScrollEH);
            //
            // dgvVerseDisplay
            //
            this.dgvVerseDisplay.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvVerseDisplay.Location = new System.Drawing.Point(330, 27);
            this.dgvVerseDisplay.Name = "dgvVerseDisplay";
            this.dgvVerseDisplay.Size = new System.Drawing.Size(642, 658);
            this.dgvVerseDisplay.TabIndex = 4;
            //
            // FrmVerseList
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(984, 701);
            this.Controls.Add(this.dgvVerseDisplay);
            this.Controls.Add(this.trbNumberToShow);
            this.Controls.Add(this.grpFilterAndSort);
            this.Controls.Add(this.grpAddVerse);
            this.Controls.Add(this.mnsFileActions);
            this.MainMenuStrip = this.mnsFileActions;
            this.Name = "FrmVerseList";
            this.Text = "Bible Verses";
            this.Load += new System.EventHandler(this.FrmVerseListLoadEH);
            this.mnsFileActions.ResumeLayout(false);
            this.mnsFileActions.PerformLayout();
            this.grpAddVerse.ResumeLayout(false);
            this.grpAddVerse.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudVerseImportance)).EndInit();
            this.grpFilterAndSort.ResumeLayout(false);
            this.grpFilterAndSort.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trbNumberToShow)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvVerseDisplay)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.MenuStrip mnsFileActions;
        private System.Windows.Forms.ToolStripMenuItem tsmFile;
        private System.Windows.Forms.ToolStripMenuItem tsmSave;
        private System.Windows.Forms.ToolStripMenuItem tsmLoad;
        private System.Windows.Forms.ToolStripMenuItem tsmExit;
        private System.Windows.Forms.GroupBox grpAddVerse;
        private System.Windows.Forms.Label lblBook;
        private System.Windows.Forms.ComboBox cmbVerseBook;
        private System.Windows.Forms.Label lblBookError;
        private System.Windows.Forms.Label lblChapter;
        private System.Windows.Forms.TextBox txtVerseChapter;
        private System.Windows.Forms.Label lblChapterError;
        private System.Windows.Forms.Label lblVerse;
        private System.Windows.Forms.TextBox txtVerseVerse;
        private System.Windows.Forms.Label lblVerseError;
        private System.Windows.Forms.Label lblText;
        private System.Windows.Forms.TextBox txtVerseText;
        private System.Windows.Forms.Label lblTextError;
        private System.Windows.Forms.Label lblMeaning;
        private System.Windows.Forms.TextBox txtVerseMeaning;
        private System.Windows.Forms.Label lblMeaningError;
        private System.Windows.Forms.Label lblImportance;
        private System.Windows.Forms.NumericUpDown nudVerseImportance;
        private System.Windows.Forms.Label lblImportanceError;
        private System.Windows.Forms.Button btnAddVerse;
        private System.Windows.Forms.GroupBox grpFilterAndSort;
        private System.Windows.Forms.RadioButton rdoShowAll;
        private System.Windows.Forms.RadioButton rdoShowLeastImportant;
        private System.Windows.Forms.RadioButton rdoShowMostImportant;
        private System.Windows.Forms.TrackBar trbNumberToShow;
        private System.Windows.Forms.DataGridView dgvVerseDisplay;
    }
}
