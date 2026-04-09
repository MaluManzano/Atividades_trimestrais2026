using System;

class Program
{
    static void Main(string[] args)
    {
        // Nome do Herói (STRING)
        string nomeHeroi = "Kael, o Guerreiro";

        // SOMA - INT (Ataque Total)
        int ataqueBase = 25;
        int bonusArma = 12;
        int ataqueTotal = ataqueBase + bonusArma;

        // SUBTRAÇÃO - DOUBLE (Dano Sofrido)
        double vidaInimigo = 250.5;
        double vidaRestante = vidaInimigo - 75.5;

        // MULTIPLICAÇÃO - FLOAT (Moedas de Ouro)
        float moedas = 45.5f;
        float moedasBonus = moedas * 2;

        // DIVISÃO - LONG (Média de XP)
        long xp = 5000;
        long mediaXP = xp / 2;

        // BOOL
        bool entendiMateria = true;

        // VAR
        var nivel = 10;

        // HISTÓRIA INICIAL
        Console.WriteLine("===== A BATALHA FINAL =====\n");

        Console.WriteLine("O herói " + nomeHeroi + " entrou na arena no nível " + nivel + ".");
        Console.WriteLine("Com um ataque base de " + ataqueBase + " e uma arma lendária que concede +" + bonusArma + " de dano,");
        Console.WriteLine("seu ataque total chegou a impressionantes " + ataqueTotal + " pontos de dano!");

        Console.WriteLine("\nO inimigo possuía " + vidaInimigo + " pontos de vida.");
        Console.WriteLine("Após o golpe devastador, sua vida caiu para " + vidaRestante + ".");

        Console.WriteLine("\nApós a vitória, o herói coletou " + moedas + " moedas de ouro.");
        Console.WriteLine("Com o bônus de vitória, ficou com " + moedasBonus + " moedas!");

        Console.WriteLine("\nCom " + xp + " pontos de experiência,");
        Console.WriteLine("a média de XP por nível ficou em " + mediaXP + ".");

        // HISTÓRIA FINAL
        Console.WriteLine("\nApós uma batalha intensa, o herói retornou ao reino como vencedor.");
        Console.WriteLine("No nível " + nivel + ", seu poder se tornou lendário.");
        Console.WriteLine("Seu ataque total de " + ataqueTotal + " foi essencial para derrotar o inimigo.");
        Console.WriteLine("Agora ele segue sua jornada em busca de novos desafios.");
        Console.WriteLine("Sua aventura está apenas começando...");

        Console.WriteLine("\nEntendeu a matéria? " + entendiMateria);
        Console.WriteLine("\n===== FIM DA AVENTURA =====");

        Console.ReadLine();
    }
}
