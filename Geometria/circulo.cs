using System;
using System.Collections.Generic;
using System.Text;

namespace Geometria
{
    internal class Circulo: FormaGeometrica
    {
        public double raio;
        public void calcularArea()
        {
            double area = Math.PI * Math.Pow(raio, 2);
            Console.WriteLine($"A área do círculo é: {area}");
        }
    }
}
