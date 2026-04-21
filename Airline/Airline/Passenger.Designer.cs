namespace Airline
{
    partial class Passenger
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Passenger));
            label1 = new Label();
            panel1 = new Panel();
            btnCancel = new Button();
            btnDone = new Button();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            numericInfants = new NumericUpDown();
            numericChildren = new NumericUpDown();
            numericAdults = new NumericUpDown();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numericInfants).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericChildren).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericAdults).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.ButtonHighlight;
            label1.Location = new Point(149, 19);
            label1.Name = "label1";
            label1.Size = new Size(129, 32);
            label1.TabIndex = 0;
            label1.Text = "Passenger";
            // 
            // panel1
            // 
            panel1.Controls.Add(btnCancel);
            panel1.Controls.Add(btnDone);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(numericInfants);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(numericChildren);
            panel1.Controls.Add(numericAdults);
            panel1.Location = new Point(33, 40);
            panel1.Margin = new Padding(3, 4, 3, 4);
            panel1.Name = "panel1";
            panel1.Size = new Size(421, 531);
            panel1.TabIndex = 1;
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(225, 483);
            btnCancel.Margin = new Padding(3, 4, 3, 4);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(86, 31);
            btnCancel.TabIndex = 7;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // btnDone
            // 
            btnDone.Location = new Point(65, 483);
            btnDone.Margin = new Padding(3, 4, 3, 4);
            btnDone.Name = "btnDone";
            btnDone.Size = new Size(86, 31);
            btnDone.TabIndex = 6;
            btnDone.Text = "Done";
            btnDone.UseVisualStyleBackColor = true;
            btnDone.Click += btnDone_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.Transparent;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.ForeColor = SystemColors.ButtonHighlight;
            label4.Location = new Point(35, 373);
            label4.Name = "label4";
            label4.Size = new Size(171, 28);
            label4.TabIndex = 5;
            label4.Text = "Infants (under 1yr)";
            label4.Click += label4_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.ForeColor = SystemColors.ButtonHighlight;
            label3.Location = new Point(39, 230);
            label3.Name = "label3";
            label3.Size = new Size(168, 28);
            label3.TabIndex = 4;
            label3.Text = "Minors (under 18)";
            label3.Click += label3_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.ForeColor = SystemColors.ButtonHighlight;
            label2.Location = new Point(35, 115);
            label2.Name = "label2";
            label2.Size = new Size(172, 28);
            label2.TabIndex = 3;
            label2.Text = "Adult (18+yrs old)";
            // 
            // numericInfants
            // 
            numericInfants.Location = new Point(257, 378);
            numericInfants.Margin = new Padding(3, 4, 3, 4);
            numericInfants.Name = "numericInfants";
            numericInfants.ReadOnly = true;
            numericInfants.Size = new Size(101, 27);
            numericInfants.TabIndex = 2;
            // 
            // numericChildren
            // 
            numericChildren.Location = new Point(257, 240);
            numericChildren.Margin = new Padding(3, 4, 3, 4);
            numericChildren.Name = "numericChildren";
            numericChildren.ReadOnly = true;
            numericChildren.Size = new Size(101, 27);
            numericChildren.TabIndex = 1;
            // 
            // numericAdults
            // 
            numericAdults.Location = new Point(257, 124);
            numericAdults.Margin = new Padding(3, 4, 3, 4);
            numericAdults.Name = "numericAdults";
            numericAdults.ReadOnly = true;
            numericAdults.Size = new Size(101, 27);
            numericAdults.TabIndex = 0;
            // 
            // Passenger
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(491, 589);
            Controls.Add(panel1);
            Margin = new Padding(3, 4, 3, 4);
            MaximumSize = new Size(509, 636);
            MinimumSize = new Size(509, 636);
            Name = "Passenger";
            Text = "Passenger";
            Load += Passenger_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numericInfants).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericChildren).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericAdults).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Label label1;
        private Panel panel1;
        private Label label2;
        private NumericUpDown numericInfants;
        private NumericUpDown numericChildren;
        private NumericUpDown numericAdults;
        private Label label3;
        private Label label4;
        private Button btnDone;
        private Button btnCancel;
    }
}