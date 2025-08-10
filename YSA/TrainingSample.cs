using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace YSA
{
    public class TrainingSample
    {
        public double[] Inputs { get; set; }
        public double[] Outputs { get; set; }

        public TrainingSample(double[] inputs, double[] outputs)
        {
            Inputs = inputs;
            Outputs = outputs;
        }
    }

}
