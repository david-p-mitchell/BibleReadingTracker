namespace Bible_Reading_Tracker
{
    partial class frmBibleTracker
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
            rngBibleRange = new RangeSlider();
            lblStart = new Label();
            lblFinish = new Label();
            cmbStartingBook = new ComboBox();
            lblProgress = new Label();
            btnExportProgress = new Button();
            SuspendLayout();
            // 
            // rngBibleRange
            // 
            rngBibleRange.Location = new Point(33, 66);
            rngBibleRange.Name = "rngBibleRange";
            rngBibleRange.Size = new Size(755, 23);
            rngBibleRange.TabIndex = 0;
            rngBibleRange.Text = "rangeSlider1";
            // 
            // lblStart
            // 
            lblStart.AutoSize = true;
            lblStart.Location = new Point(30, 35);
            lblStart.Name = "lblStart";
            lblStart.Size = new Size(38, 15);
            lblStart.TabIndex = 1;
            lblStart.Text = "label1";
            // 
            // lblFinish
            // 
            lblFinish.AutoSize = true;
            lblFinish.Location = new Point(750, 35);
            lblFinish.Name = "lblFinish";
            lblFinish.Size = new Size(38, 15);
            lblFinish.TabIndex = 2;
            lblFinish.Text = "label1";
            // 
            // cmbStartingBook
            // 
            cmbStartingBook.FormattingEnabled = true;
            cmbStartingBook.Location = new Point(325, 27);
            cmbStartingBook.Name = "cmbStartingBook";
            cmbStartingBook.Size = new Size(121, 23);
            cmbStartingBook.TabIndex = 3;
            cmbStartingBook.SelectedIndexChanged += cmbStartingBook_SelectedIndexChanged;
            // 
            // lblProgress
            // 
            lblProgress.AutoSize = true;
            lblProgress.Location = new Point(332, 109);
            lblProgress.Name = "lblProgress";
            lblProgress.Size = new Size(38, 15);
            lblProgress.TabIndex = 4;
            lblProgress.Text = "label1";
            // 
            // btnExportProgress
            // 
            btnExportProgress.Location = new Point(102, 190);
            btnExportProgress.Name = "btnExportProgress";
            btnExportProgress.Size = new Size(333, 89);
            btnExportProgress.TabIndex = 5;
            btnExportProgress.Text = "Export Progress";
            btnExportProgress.UseVisualStyleBackColor = true;
            btnExportProgress.Click += btnExportProgress_Click;
            // 
            // frmBibleTracker
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(845, 450);
            Controls.Add(btnExportProgress);
            Controls.Add(lblProgress);
            Controls.Add(cmbStartingBook);
            Controls.Add(lblFinish);
            Controls.Add(lblStart);
            Controls.Add(rngBibleRange);
            Name = "frmBibleTracker";
            Text = "Bible Reading Tracker";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private RangeSlider rngBibleRange;
        private Label lblStart;
        private Label lblFinish;
        private ComboBox cmbStartingBook;
        private Label lblProgress;
        private Button btnExportProgress;
    }
}
