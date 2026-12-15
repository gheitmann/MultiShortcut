namespace MediaPortal.MultiShortcut
{
    partial class Config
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
          System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Config));
          this.propertyGrid1 = new System.Windows.Forms.PropertyGrid();
          this.button1 = new System.Windows.Forms.Button();
          this.button2 = new System.Windows.Forms.Button();
          this.LibVersion = new System.Windows.Forms.Label();
          this.VarVersion = new System.Windows.Forms.Label();
          this.SuspendLayout();
          // 
          // propertyGrid1
          // 
          this.propertyGrid1.HelpVisible = false;
          this.propertyGrid1.Location = new System.Drawing.Point(12, 12);
          this.propertyGrid1.Name = "propertyGrid1";
          this.propertyGrid1.PropertySort = System.Windows.Forms.PropertySort.Categorized;
          this.propertyGrid1.Size = new System.Drawing.Size(505, 617);
          this.propertyGrid1.TabIndex = 0;
          this.propertyGrid1.ToolbarVisible = false;
          // 
          // button1
          // 
          this.button1.DialogResult = System.Windows.Forms.DialogResult.OK;
          this.button1.Location = new System.Drawing.Point(350, 635);
          this.button1.Name = "button1";
          this.button1.Size = new System.Drawing.Size(75, 23);
          this.button1.TabIndex = 1;
          this.button1.Text = "&Save";
          this.button1.UseVisualStyleBackColor = true;
          // 
          // button2
          // 
          this.button2.DialogResult = System.Windows.Forms.DialogResult.Cancel;
          this.button2.Location = new System.Drawing.Point(442, 635);
          this.button2.Name = "button2";
          this.button2.Size = new System.Drawing.Size(75, 23);
          this.button2.TabIndex = 2;
          this.button2.Text = "Cancel";
          this.button2.UseVisualStyleBackColor = true;
          // 
          // LibVersion
          // 
          this.LibVersion.AutoSize = true;
          this.LibVersion.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
          this.LibVersion.Location = new System.Drawing.Point(12, 640);
          this.LibVersion.Name = "LibVersion";
          this.LibVersion.Size = new System.Drawing.Size(57, 13);
          this.LibVersion.TabIndex = 11;
          this.LibVersion.Text = "Version :";
          // 
          // VarVersion
          // 
          this.VarVersion.AutoSize = true;
          this.VarVersion.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
          this.VarVersion.Location = new System.Drawing.Point(75, 640);
          this.VarVersion.Name = "VarVersion";
          this.VarVersion.Size = new System.Drawing.Size(25, 13);
          this.VarVersion.TabIndex = 16;
          this.VarVersion.Text = "ver";
          // 
          // Config
          // 
          this.AcceptButton = this.button1;
          this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
          this.AutoSize = true;
          this.CancelButton = this.button2;
          this.ClientSize = new System.Drawing.Size(529, 666);
          this.Controls.Add(this.VarVersion);
          this.Controls.Add(this.LibVersion);
          this.Controls.Add(this.button2);
          this.Controls.Add(this.button1);
          this.Controls.Add(this.propertyGrid1);
          this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
          this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
          this.MaximizeBox = false;
          this.MinimizeBox = false;
          this.Name = "Config";
          this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
          this.Text = "MultiShortcut Configuration";
          this.ResumeLayout(false);
          this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PropertyGrid propertyGrid1;
        public System.Windows.Forms.Button button1;
        public System.Windows.Forms.Button button2;
        private System.Windows.Forms.Label LibVersion;
        public System.Windows.Forms.Label VarVersion;
    }
}