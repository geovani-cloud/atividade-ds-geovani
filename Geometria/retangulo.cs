using System;
using System.Collections.Generic;
using System.Text;

namespace Geometria
{
    internal class Retangulo: FormaGeometrica
    {
        public double largura;
        public double altura;
        public void calcularArea()
        {
            double area = largura * altura;
            Console.WriteLine($"A área do retângulo é: {area}");
        }
    }
}
