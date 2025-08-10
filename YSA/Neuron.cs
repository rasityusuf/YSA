using System;

namespace YSA
{
    public class Neuron
    {
        public double[] Weights { get; private set; }
        public double Bias { get; set; }
        public double Output { get; private set; }
        public double Delta { get; set; }

        private static Random rnd = new Random();

        public Neuron(int inputCount)
        {
            Weights = new double[inputCount];
            for (int i = 0; i < inputCount; i++)
                Weights[i] = rnd.NextDouble() * 2 - 1;
            Bias = rnd.NextDouble() * 2 - 1;
        }

        public double Activate(double[] inputs)
        {
            double sum = 0;
            for (int i = 0; i < Weights.Length; i++)
                sum += inputs[i] * Weights[i];

            sum += Bias;
            Output = Sigmoid(sum);
            return Output;
        }

        public static double Sigmoid(double x)
        {
            return 1.0 / (1.0 + Math.Exp(-x));
        }

        public static double SigmoidDerivative(double x)
        {
            return x * (1 - x);
        }
    }

}
