namespace U1.InnerJoin_Views
{
    partial class Form1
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
            btnShow = new Button();
            cbxNumbers = new ComboBox();
            dgvData = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvData).BeginInit();
            SuspendLayout();
            // 
            // btnShow
            // 
            btnShow.Location = new Point(92, 152);
            btnShow.Name = "btnShow";
            btnShow.Size = new Size(128, 43);
            btnShow.TabIndex = 0;
            btnShow.Text = "Show";
            btnShow.UseVisualStyleBackColor = true;
            btnShow.Click += btnShow_Click;
            // 
            // cbxNumbers
            // 
            cbxNumbers.FormattingEnabled = true;
            cbxNumbers.Location = new Point(92, 108);
            cbxNumbers.Name = "cbxNumbers";
            cbxNumbers.Size = new Size(128, 23);
            cbxNumbers.TabIndex = 1;
            cbxNumbers.SelectedIndexChanged += cbxNumbers_SelectedIndexChanged;
            // 
            // dgvData
            // 
            dgvData.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvData.Location = new Point(274, 19);
            dgvData.Name = "dgvData";
            dgvData.Size = new Size(484, 337);
            dgvData.TabIndex = 2;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dgvData);
            Controls.Add(cbxNumbers);
            Controls.Add(btnShow);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)dgvData).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Button btnShow;
        private ComboBox cbxNumbers;
        private DataGridView dgvData;
    }
}
