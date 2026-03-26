using Geometria;

Circulo objcirculo = new Circulo();
Console.WriteLine("Qual a cor do círculo?: ");
objcirculo.cor = Console.ReadLine();
Console.WriteLine("Qual o raio do círculo?: ");
objcirculo.raio = Convert.ToDouble(Console.ReadLine());
Console.WriteLine("O círculo é da cor: " + objcirculo.cor); 
objcirculo.calcularArea();

Triangulo objtriangulo = new Triangulo();
Console.WriteLine("Qual a cor do triângulo?: ");
objtriangulo.cor = Console.ReadLine();
Console.WriteLine("Qual é a base do triângulo?: ");
objtriangulo.baseTriangulo = Convert.ToDouble(Console.ReadLine());
Console.WriteLine("Qual é a altura do triângulo?: ");
objtriangulo.altura = Convert.ToDouble(Console.ReadLine());
Console.WriteLine("O triângulo é da cor " + objtriangulo.cor);
objtriangulo.calcularArea();

Retangulo objretangulo = new Retangulo();
Console.WriteLine("Qual a cor do retãngulo: ");
objretangulo.cor = Console.ReadLine();
Console.WriteLine("Qual é a largura do retângulo?: ");
objretangulo.largura = Convert.ToDouble(Console.ReadLine());
Console.WriteLine("Qual é a altura do retângulo?: ");
objretangulo.altura = Convert.ToDouble(Console.ReadLine());
Console.WriteLine("O retângulo é da cor " + objretangulo.cor);
objretangulo.calcularArea();


