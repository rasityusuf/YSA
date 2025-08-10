using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace YSA
{
    public class NeuralNetwork
    {
        private Layer hiddenLayer;
        private Layer outputLayer;
        private double learningRate;

        public NeuralNetwork(int inputCount, int hiddenCount, int outputCount, double learningRate = 0.1)
        {
            hiddenLayer = new Layer(hiddenCount, inputCount);
            outputLayer = new Layer(outputCount, hiddenCount);
            this.learningRate = learningRate;
        }

        public double[] Predict(double[] input)
        {
            var hiddenOutputs = hiddenLayer.FeedForward(input);
            var outputOutputs = outputLayer.FeedForward(hiddenOutputs);
            return outputOutputs;
        }

        public void Train(double[] input, double[] expected)
        {
            var hiddenOutputs = hiddenLayer.FeedForward(input);
            var outputs = outputLayer.FeedForward(hiddenOutputs);

            for (int i = 0; i < outputLayer.Neurons.Length; i++)
            {
                var neuron = outputLayer.Neurons[i];
                double error = expected[i] - neuron.Output;
                neuron.Delta = error * Neuron.SigmoidDerivative(neuron.Output);
            }

            for (int i = 0; i < hiddenLayer.Neurons.Length; i++)
            {
                var hiddenNeuron = hiddenLayer.Neurons[i];
                double error = 0.0;

                for (int j = 0; j < outputLayer.Neurons.Length; j++)
                {
                    error += outputLayer.Neurons[j].Delta * outputLayer.Neurons[j].Weights[i];
                }

                hiddenNeuron.Delta = error * Neuron.SigmoidDerivative(hiddenNeuron.Output);
            }

            for (int i = 0; i < outputLayer.Neurons.Length; i++)
            {
                var neuron = outputLayer.Neurons[i];
                for (int j = 0; j < neuron.Weights.Length; j++)
                {
                    neuron.Weights[j] += learningRate * neuron.Delta * hiddenOutputs[j];
                }
                neuron.Bias += learningRate * neuron.Delta;
            }

            for (int i = 0; i < hiddenLayer.Neurons.Length; i++)
            {
                var neuron = hiddenLayer.Neurons[i];
                for (int j = 0; j < neuron.Weights.Length; j++)
                {
                    neuron.Weights[j] += learningRate * neuron.Delta * input[j];
                }
                neuron.Bias += learningRate * neuron.Delta;
            }
        }
    }

}
