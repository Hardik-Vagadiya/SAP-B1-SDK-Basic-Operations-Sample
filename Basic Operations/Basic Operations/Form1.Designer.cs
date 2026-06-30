namespace Basic_Operations
{
    partial class Form1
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
            this.btnChCmpDb = new System.Windows.Forms.Button();
            this.btnRecSet = new System.Windows.Forms.Button();
            this.btnDataBrowse = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnChCmpDb
            // 
            this.btnChCmpDb.Location = new System.Drawing.Point(40, 37);
            this.btnChCmpDb.Name = "btnChCmpDb";
            this.btnChCmpDb.Size = new System.Drawing.Size(468, 88);
            this.btnChCmpDb.TabIndex = 0;
            this.btnChCmpDb.Text = "Choose Company DB";
            this.btnChCmpDb.UseVisualStyleBackColor = true;
            this.btnChCmpDb.Click += new System.EventHandler(this.btnChCmpDb_Click);
            // 
            // btnRecSet
            // 
            this.btnRecSet.Location = new System.Drawing.Point(40, 176);
            this.btnRecSet.Name = "btnRecSet";
            this.btnRecSet.Size = new System.Drawing.Size(468, 88);
            this.btnRecSet.TabIndex = 1;
            this.btnRecSet.Text = "Recordset Operations";
            this.btnRecSet.UseVisualStyleBackColor = true;
            // 
            // btnDataBrowse
            // 
            this.btnDataBrowse.Location = new System.Drawing.Point(40, 310);
            this.btnDataBrowse.Name = "btnDataBrowse";
            this.btnDataBrowse.Size = new System.Drawing.Size(468, 88);
            this.btnDataBrowse.TabIndex = 2;
            this.btnDataBrowse.Text = "Data Browser Operations";
            this.btnDataBrowse.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(560, 460);
            this.Controls.Add(this.btnDataBrowse);
            this.Controls.Add(this.btnRecSet);
            this.Controls.Add(this.btnChCmpDb);
            this.Name = "Form1";
            this.Text = "Basic Operations";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnChCmpDb;
        private System.Windows.Forms.Button btnRecSet;
        private System.Windows.Forms.Button btnDataBrowse;
    }
}

