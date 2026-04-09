
Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.WriteLine ("Calculadora de IMC!😎");
//DECLARAÇÃO DE VARIAVEIS
float peso, altura, imc;
Console.Write("Digite o peso: ");
//leitura da variavel peso
float.TryParse(Console.ReadLine()!, out peso);
Console.Write("Digite a Altura: ");
//leitura da variavel peso
float.TryParse(Console.ReadLine()!, out altura);
imc = (float)(peso / Math.Pow(altura, 2));
Console.WriteLine($"\nPeso: {peso}\nAltura:{altura}\nIMC:{Math.Round(imc, 2)}");
if (imc < 18.5) 
  Console.WriteLine($"\nPeso: {peso}\nAltura:{altura}\nIMC:{Math.Round(imc, 2)}abaixo do peso");
else if (imc < 24.9) {
  Console.WriteLine($"\nPeso: {peso}\nAltura: {altura}\nIMC:{Math.Round(imc, 2)} peso normal");
Console.WriteLine($"\npeso: {peso}\nAltura:{altura}\nIMC:{Math.Round(imc, 2)} Sobre peso");
}else if (imc < 34.9) ;
{
    Console.WriteLine($"\npeso: {peso}\nAltura:{altura}\nIMC:{Math.Round(imc, 2)} obeso");
}
