namespace HelpDesk.UI
{
    partial class ShowTikcketForms
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            dgTickets = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgTickets).BeginInit();
            SuspendLayout();
            // 
            // dgTickets
            // 
            dgTickets.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgTickets.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgTickets.Location = new Point(11, 11);
            dgTickets.Margin = new Padding(2);
            dgTickets.Name = "dgTickets";
            dgTickets.RowHeadersWidth = 62;
            dgTickets.Size = new Size(778, 428);
            dgTickets.TabIndex = 5;
            // 
            // ShowTikcketForms
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dgTickets);
            Name = "ShowTikcketForms";
            Text = "ShowTikcketForms";
            Load += ShowTikcketForms_Load;
            ((System.ComponentModel.ISupportInitialize)dgTickets).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgTickets;
    }
}