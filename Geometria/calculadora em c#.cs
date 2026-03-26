int opcao;
int num1;
int num2;
int result;
do {
    Console.Clear();
    Console.WriteLine("Escolha uma opção:");
    Console.WriteLine("1- Soma");
    Console.WriteLine("2- Subtração");
    Console.WriteLine("3- Divisão");
    Console.WriteLine("4- Multiplicação");
    Console.WriteLine("5- Encerrar");
    opcao = Convert.ToInt32(Console.ReadLine());

    if (opcao == 1)
    {
        Console.Clear();
        Console.WriteLine("Soma");
        Console.WriteLine("Digire o primeiro número:");
        num1 = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("Digire o segundo número:");
        num2 = Convert.ToInt32(Console.ReadLine());
        result = num1 + num2;
        Console.WriteLine("O resultado é: " + result);
        Console.WriteLine("Aperte qualquer tecla para voltar");
        Console.ReadKey();
    }

    else if (opcao == 2) 
    {
        Console.Clear();
        Console.WriteLine("Subtração");
        Console.WriteLine("Digire o primeiro número:");
        num1 = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("Digire o segundo número:");
        num2 = Convert.ToInt32(Console.ReadLine());
        result = num1 - num2;
        Console.WriteLine("O resultado é: " + result);
        Console.WriteLine("Aperte qualquer tecla para voltar");
        Console.ReadKey();
    }

    else if (opcao == 3) 
    {
        Console.Clear();
        Console.WriteLine("Divisão");
        Console.WriteLine("Digire o primeiro número:");
        num1 = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("Digire o segundo número:");
        num2 = Convert.ToInt32(Console.ReadLine());
        result = num1 / num2;
        Console.WriteLine("O resultado é: " + result);
        Console.WriteLine("Aperte qualquer tecla para voltar");
        Console.ReadKey();
    }

    else if (opcao == 4) 
    {
        Console.Clear();
        Console.WriteLine("Multiplicação");
        Console.WriteLine("Digire o primeiro número:");
        num1 = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("Digire o segundo número:");
        num2 = Convert.ToInt32(Console.ReadLine());
        result = num1 * num2;
        Console.WriteLine("O resultado é: " + result);
        Console.WriteLine("Aperte qualquer tecla para voltar");
        Console.ReadKey();
    }

    else if (opcao == 5)
    {

    }
    else {
        Console.Clear();
        Console.WriteLine("Opção Inválida");
        Console.WriteLine("Aperte qualquer tecla para voltar");
        Console.ReadKey();
    }
} while(opcao != 5);
