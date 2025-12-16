namespace MLimage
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
            btnTrain = new Button();
            btnSelect = new Button();
            pictureBox1 = new PictureBox();
            lblResult = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // btnTrain
            // 
            btnTrain.Location = new Point(602, 48);
            btnTrain.Name = "btnTrain";
            btnTrain.Size = new Size(135, 76);
            btnTrain.TabIndex = 0;
            btnTrain.Text = "Modeli Eğit";
            btnTrain.UseVisualStyleBackColor = true;
            btnTrain.Click += btnTrain_Click;
            // 
            // btnSelect
            // 
            btnSelect.Location = new Point(602, 145);
            btnSelect.Name = "btnSelect";
            btnSelect.Size = new Size(135, 69);
            btnSelect.TabIndex = 1;
            btnSelect.Text = "Resim Seç";
            btnSelect.UseVisualStyleBackColor = true;
            btnSelect.Click += btnSelect_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Location = new Point(54, 48);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(482, 365);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 2;
            pictureBox1.TabStop = false;
            // 
            // lblResult
            // 
            lblResult.AutoSize = true;
            lblResult.Location = new Point(642, 255);
            lblResult.Name = "lblResult";
            lblResult.Size = new Size(49, 20);
            lblResult.TabIndex = 3;
            lblResult.Text = "Sonuç";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblResult);
            Controls.Add(pictureBox1);
            Controls.Add(btnSelect);
            Controls.Add(btnTrain);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnTrain;
        private Button btnSelect;
        private PictureBox pictureBox1;
        private Label lblResult;
    }
}
