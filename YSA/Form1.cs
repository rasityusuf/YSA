using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace YSA
{

    public partial class Form1 : Form
    {
        private Button[,] inputButtons = new Button[7, 5];
        private int[,] inputValues = new int[7, 5];
        private List<TrainingSample> trainingData;
        private NeuralNetwork network;
        public Form1()
        {
            InitializeComponent();
            InitializeTrainingData();
            network = new NeuralNetwork(35, 10, 5, 0.1);
            CreateInputGrid();
        }

        private void InitializeTrainingData()
        {
            trainingData = new List<TrainingSample>
{
    // A
    new TrainingSample(
        new double[]
        {
            0,0,1,0,0,
            0,1,0,1,0,
            1,0,0,0,1,
            1,0,0,0,1,
            1,1,1,1,1,
            1,0,0,0,1,
            1,0,0,0,1
        },
        new double[] { 1, 0, 0, 0, 0 }
    ),

    // B
    new TrainingSample(
        new double[]
        {
            1,1,1,1,0,
            1,0,0,0,1,
            1,0,0,0,1,
            1,1,1,1,0,
            1,0,0,0,1,
            1,0,0,0,1,
            1,1,1,1,0
        },
        new double[] { 0, 1, 0, 0, 0 }
    ),

    // C
    new TrainingSample(
        new double[]
        {
            0,0,1,1,1,
            0,1,0,0,0,
            1,0,0,0,0,
            1,0,0,0,0,
            1,0,0,0,0,
            0,1,0,0,0,
            0,0,1,1,1
        },
        new double[] { 0, 0, 1, 0, 0 }
    ),

    // D
    new TrainingSample(
        new double[]
        {
            1,1,1,0,0,
            1,0,0,1,0,
            1,0,0,0,1,
            1,0,0,0,1,
            1,0,0,0,1,
            1,0,0,1,0,
            1,1,1,0,0
        },
        new double[] { 0, 0, 0, 1, 0 }
    ),

    // E
    new TrainingSample(
        new double[]
        {
            1,1,1,1,1,
            1,0,0,0,0,
            1,0,0,0,0,
            1,1,1,1,1,
            1,0,0,0,0,
            1,0,0,0,0,
            1,1,1,1,1
        },
        new double[] { 0, 0, 0, 0, 1 }
    ),
};
        }

        private void btnPredict_Click(object sender, EventArgs e)
        {
            PredictCharacter();
        }

        private void btnTrain_Click(object sender, EventArgs e)
        {
            TrainAll(1000);
        }
        private void TrainAll(int epochCount = 1000)
        {
            for (int epoch = 0; epoch < epochCount; epoch++)
            {
                double totalError = 0;

                foreach (var sample in trainingData)
                {
                    network.Train(sample.Inputs, sample.Outputs);
                    var predicted = network.Predict(sample.Inputs);
                    for (int i = 0; i < predicted.Length; i++)
                    {
                        double error = sample.Outputs[i] - predicted[i];
                        totalError += error * error;
                    }
                }
                if (epoch % 100 == 0)
                {
                    Console.WriteLine($"Epoch {epoch} - Total Error: {totalError:F4}");
                }
            }
            MessageBox.Show("Eğitim tamamlandı!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        private void CreateInputGrid()
        {
            int buttonSize = 40;
            int startX = 50;
            int startY = 20;

            for (int row = 0; row < 7; row++)
            {
                for (int col = 0; col < 5; col++)
                {
                    var btn = new Button();
                    btn.Width = btn.Height = buttonSize;
                    btn.Left = startX + col * (buttonSize + 5);
                    btn.Top = startY + row * (buttonSize + 5);
                    btn.BackColor = Color.White;
                    btn.Tag = new Point(row, col);
                    btn.Click += GridButton_Click;

                    this.Controls.Add(btn);
                    inputButtons[row, col] = btn;
                }
            }
        }

        private void GridButton_Click(object sender, EventArgs e)
        {
            Button clicked = sender as Button;
            Point pos = (Point)clicked.Tag;

            int row = pos.X;
            int col = pos.Y;

            if (inputValues[row, col] == 0)
            {
                inputValues[row, col] = 1;
                clicked.BackColor = Color.Black;
            }
            else
            {
                inputValues[row, col] = 0;
                clicked.BackColor = Color.White;
            }
        }
        private double[] GetInputVector()
        {
            double[] vector = new double[35];
            int index = 0;

            for (int i = 0; i < 7; i++)
                for (int j = 0; j < 5; j++)
                    vector[index++] = inputValues[i, j];

            return vector;
        }
        private void PredictCharacter()
        {
            double[] input = GetInputVector();
            double[] output = network.Predict(input);

            lblOutA.Text = $"A Çıkışı : {output[0]:F2}";
            lblOutB.Text = $"B Çıkışı : {output[1]:F2}";
            lblOutC.Text = $"C Çıkışı : {output[2]:F2}";
            lblOutD.Text = $"D Çıkışı : {output[3]:F2}";
            lblOutE.Text = $"E Çıkışı : {output[4]:F2}";

            int maxIndex = 0;
            double maxVal = output[0];

            for (int i = 1; i < output.Length; i++)
            {
                if (output[i] > maxVal)
                {
                    maxVal = output[i];
                    maxIndex = i;
                }
            }

            char predictedChar = (char)('A' + maxIndex);
            lblTahminSonucu.Text = $"Tahmin: {predictedChar}";
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearGrid();
        }
        private void ClearGrid()
        {
            for (int i = 0; i < 7; i++)
            {
                for (int j = 0; j < 5; j++)
                {
                    inputValues[i, j] = 0;
                    inputButtons[i, j].BackColor = Color.White;
                }
            }

            lblTahminSonucu.Text = "Tahmin: ";
            lblOutA.Text = "A: ";
            lblOutB.Text = "B: ";
            lblOutC.Text = "C: ";
            lblOutD.Text = "D: ";
            lblOutE.Text = "E: ";
        }
    }
}
