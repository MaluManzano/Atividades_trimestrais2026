// Heroi variavel.cpp : Este arquivo contém a função 'main'. A execução do programa começa e termina ali.
Console.WriteLine("Escolha sua classe:");
Console.WriteLine("1 - Mago");
Console.WriteLine("2 - Clérigo");
Console.WriteLine("3 - Guerreiro");
Console.WriteLine("4 - Druida");
Console.WriteLine("5 - Anão");
Console.WriteLine("6 - Elfo");
Console.WriteLine("7 - Troll");

string opçaoclasse = Console.ReadLine();

switch (opçaoclasse)
{
    case "1":
        Console.WriteLine("Você escolheu o: Mago.");
        opçaoclasse = "Mago";
        break;
    case "2":
        Console.WriteLine("Você escolheu o: Clérigo.");
        opçaoclasse = "Clérigo";
        break;
    case "3":
        Console.WriteLine("Você escolheu o: Guerreiro.");
        opçaoclasse = "Guerreiro";
        break;
    case "4":
        Console.WriteLine("Você escolheu o: Druida.");
        opçaoclasse = "Druida";
        break;
    case "5":
        Console.WriteLine("Você escolheu o: Anão.");
        opçaoclasse = "Anão";
        break;
    case "6":
        Console.WriteLine("Você escolheu o: Elfo.");
        opçaoclasse = "Elfo";
        break;
    case "7":
        Console.WriteLine("Você escolheu o: Troll.");
        opçaoclasse = "Troll";
        break;
    default:
        Console.WriteLine("Opção inválida!");
        return;
}

Console.WriteLine("Escreva o nome do seu personagem:");
string nome = Console.ReadLine();

//  OUTRAS ENTRADAS
Console.WriteLine("Digite o nível:");
int nivel;
int.TryParse(Console.ReadLine(), out nivel);

Console.WriteLine("Digite o HP:");
double hp;
double.TryParse(Console.ReadLine(), out hp);

Console.WriteLine("Digite a Mana:");
int mana;
int.TryParse(Console.ReadLine(), out mana);

Console.WriteLine("Digite o Ouro:");
double ouro;
double.TryParse(Console.ReadLine(), out ouro);

Console.WriteLine("\n--- AVALIAÇÃO ---");

// REGRA DA RAÇA INIMIGA
if (opçaoclasse == "Troll")
{
    Console.WriteLine("Troll detectado! Expulso da guilda! ");
    return;
}
else if (opçaoclasse != "Troll" && !(nivel < 5))
{
    Console.WriteLine("Herói pode entrar na guilda! 🏛️");
}
else
{
    Console.WriteLine("Nível insuficiente.");
    return;
}

// CÁLCULO DO PODER BASE
double poderBase = (nivel * 10) + (hp / 2) - 5;
Console.WriteLine($"Poder Base: {poderBase}");

// REGRA DO DANO CRÍTICO
if (poderBase % 2 == 0)
{
    Console.WriteLine("Ataque Crítico ativado! ⚔️✨");
}

bool podeAtacar = false;

//  REGRA DA MAGIA
if (opçaoclasse == "Mago" || opçaoclasse == "Druida" || opçaoclasse == "Clérigo")
{
    if (mana >= 30 && nivel <= 100)
    {
        Console.WriteLine("Ataque mágico realizado! 🔮");
        podeAtacar = true;
    }
    else
    {
        Console.WriteLine("Sem mana suficiente! 🪵");
    }
}

//  REGRA DO ATAQUE FÍSICO
else if (opçaoclasse == "Guerreiro" || opçaoclasse == "Anão" || opçaoclasse == "Elfo")
{
    if (hp > 20 && poderBase > 50)
    {
        Console.WriteLine("Ataque físico realizado! 💥");
        podeAtacar = true;
    }
    else
    {
        Console.WriteLine("Fraco para ataque físico.");
    }
}

// SUBORNO AO DRAGÃO
if (!podeAtacar)
{
    Console.WriteLine("Tentando subornar o dragão... 🐉");

    if (ouro > 1000 || opçaoclasse == "Anão")
    {
        Console.WriteLine("Suborno aceito! Você sobreviveu ");
    }
    else
    {
        Console.WriteLine("Virou churrasco... 🔥");
    }
}
else
{
    Console.WriteLine($"{nome} enfrentou o dragão com coragem! ⚔️🐉");
}
