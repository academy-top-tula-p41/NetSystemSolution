namespace NetSystemThreadsDesktopApp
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
            buttonBlueStart = new Button();
            buttonBlueStop = new Button();
            buttonRedStart = new Button();
            buttonRedStop = new Button();
            buttonBlueCancel = new Button();
            buttonRedCancel = new Button();
            SuspendLayout();
            // 
            // buttonBlueStart
            // 
            buttonBlueStart.BackColor = Color.DodgerBlue;
            buttonBlueStart.Font = new Font("Segoe UI", 12F);
            buttonBlueStart.ForeColor = SystemColors.ControlLightLight;
            buttonBlueStart.Location = new Point(12, 12);
            buttonBlueStart.Name = "buttonBlueStart";
            buttonBlueStart.Size = new Size(96, 39);
            buttonBlueStart.TabIndex = 0;
            buttonBlueStart.Text = "Start";
            buttonBlueStart.UseVisualStyleBackColor = false;
            buttonBlueStart.Click += buttonBlueStart_Click;
            // 
            // buttonBlueStop
            // 
            buttonBlueStop.BackColor = Color.DodgerBlue;
            buttonBlueStop.Enabled = false;
            buttonBlueStop.Font = new Font("Segoe UI", 12F);
            buttonBlueStop.ForeColor = SystemColors.ControlLightLight;
            buttonBlueStop.Location = new Point(132, 12);
            buttonBlueStop.Name = "buttonBlueStop";
            buttonBlueStop.Size = new Size(96, 39);
            buttonBlueStop.TabIndex = 0;
            buttonBlueStop.Text = "Stop";
            buttonBlueStop.UseVisualStyleBackColor = false;
            buttonBlueStop.Click += buttonBlueStop_Click;
            // 
            // buttonRedStart
            // 
            buttonRedStart.BackColor = Color.Crimson;
            buttonRedStart.Font = new Font("Segoe UI", 12F);
            buttonRedStart.ForeColor = SystemColors.ControlLightLight;
            buttonRedStart.Location = new Point(511, 12);
            buttonRedStart.Name = "buttonRedStart";
            buttonRedStart.Size = new Size(96, 39);
            buttonRedStart.TabIndex = 0;
            buttonRedStart.Text = "Start";
            buttonRedStart.UseVisualStyleBackColor = false;
            buttonRedStart.Click += buttonRedStart_Click;
            // 
            // buttonRedStop
            // 
            buttonRedStop.BackColor = Color.Crimson;
            buttonRedStop.Enabled = false;
            buttonRedStop.Font = new Font("Segoe UI", 12F);
            buttonRedStop.ForeColor = SystemColors.ControlLightLight;
            buttonRedStop.Location = new Point(632, 12);
            buttonRedStop.Name = "buttonRedStop";
            buttonRedStop.Size = new Size(96, 39);
            buttonRedStop.TabIndex = 0;
            buttonRedStop.Text = "Stop";
            buttonRedStop.UseVisualStyleBackColor = false;
            buttonRedStop.Click += buttonRedStop_Click;
            // 
            // buttonBlueCancel
            // 
            buttonBlueCancel.BackColor = Color.DodgerBlue;
            buttonBlueCancel.Font = new Font("Segoe UI", 12F);
            buttonBlueCancel.ForeColor = SystemColors.ControlLightLight;
            buttonBlueCancel.Location = new Point(255, 12);
            buttonBlueCancel.Name = "buttonBlueCancel";
            buttonBlueCancel.Size = new Size(96, 39);
            buttonBlueCancel.TabIndex = 0;
            buttonBlueCancel.Text = "Cancel";
            buttonBlueCancel.UseVisualStyleBackColor = false;
            buttonBlueCancel.Click += buttonBlueCancel_Click;
            // 
            // buttonRedCancel
            // 
            buttonRedCancel.BackColor = Color.Crimson;
            buttonRedCancel.Font = new Font("Segoe UI", 12F);
            buttonRedCancel.ForeColor = SystemColors.ControlLightLight;
            buttonRedCancel.Location = new Point(747, 12);
            buttonRedCancel.Name = "buttonRedCancel";
            buttonRedCancel.Size = new Size(96, 39);
            buttonRedCancel.TabIndex = 0;
            buttonRedCancel.Text = "Cancel";
            buttonRedCancel.UseVisualStyleBackColor = false;
            buttonRedCancel.Click += buttonRedCancel_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(878, 489);
            Controls.Add(buttonRedCancel);
            Controls.Add(buttonRedStop);
            Controls.Add(buttonRedStart);
            Controls.Add(buttonBlueCancel);
            Controls.Add(buttonBlueStop);
            Controls.Add(buttonBlueStart);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
        }

        #endregion

        private Button buttonBlueStart;
        private Button buttonBlueStop;
        private Button buttonRedStart;
        private Button buttonRedStop;
        private Button buttonBlueCancel;
        private Button buttonRedCancel;
    }
}
