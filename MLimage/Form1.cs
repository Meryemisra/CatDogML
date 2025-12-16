using System;
using System.Drawing;
using System.Windows.Forms;

namespace MLimage
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnTrain_Click(object sender, EventArgs e)
        {
            ModelTrainer.Train("Data\\Images");
            MessageBox.Show("Model Eðitildi");
        }

        private void btnSelect_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                pictureBox1.Image = Image.FromFile(ofd.FileName);
                lblResult.Text = Predictor.Predict(ofd.FileName);
            }
        }
        private void Form1_Load(object sender, EventArgs e)
        {
     
        }

    }
}
