using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace YSA
{
    public class Layer
    {
        public Neuron[] Neurons { get; private set; }

        public Layer(int neuronCount, int inputCountPerNeuron)
        {
            Neurons = new Neuron[neuronCount];
            for (int i = 0; i < neuronCount; i++)
                Neurons[i] = new Neuron(inputCountPerNeuron);
        }

        public double[] FeedForward(double[] inputs)
        {
            double[] outputs = new double[Neurons.Length];
            for (int i = 0; i < Neurons.Length; i++)
                outputs[i] = Neurons[i].Activate(inputs);
            return outputs;
        }
    }

}
