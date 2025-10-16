using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SRPOCP.Shape
{
    public class Triangle: IShape
    {
        private double @base;
        private double height;
        public Triangle(double @base, double height)
        {
            this.@base = @base;
            this.height = height;
        }
        public double Area()
        {
            return 0.5 * @base * height;
        }
    }
}
