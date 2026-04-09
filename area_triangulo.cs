Console.WriteLine("Digite a base do triângulo:");
string entradaBase = Console.ReadLine();
double baseTriangulo = Convert.ToDouble(entradaBase);
Console.WriteLine("Digite a altura do Triângulo:");
string entradaAltura = Console.ReadLine();
double altura = Convert.ToDouble(entradaAltura);
double area = (baseTriangulo * altura) / 2;
Console.WriteLine($"A área do triângulo é: {area}");

