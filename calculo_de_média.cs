Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.WriteLine("Cálculo de Média");
int cont = 0;
while (true)
{

    cont++;
    Console.Write("Quer Sair do Programa [S/N]: ");
    string sair = Console.ReadLine()!.ToLower()!;
    while (sair != "s" || sair != "n") ;
}

