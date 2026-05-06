using System;
using System.Collections;
using System.Diagnostics;
using System.Globalization;
using System.Reflection.Metadata.Ecma335;
using System.Runtime.InteropServices;

namespace Daniel
{
    class Battle
    {
        static bool Valid = false;
        //Lógica 1 - Regra = Força + Agilidade;
        //Personagem 1: 
        static string Name1 = "Loid Forger";
        static int Strength1 = 18;
        static int Agility1 = 15;
        static int Inteligence1 = 20;
        static int Health1 = 17;

        //Personagem 2:
        static string Name2 = "Hatsune Miku";
        static int Strength2 = 16;
        static int Agility2 = 16;
        static int Inteligence2 = 14;
        static int Health2 = 19;

        static void Main()
        {
            Console.Clear();
            Console.WriteLine("Bem-vindo a batalha de personagens!");
            Console.WriteLine("\nOs combatentes de hoje são:");
            Console.WriteLine($"{Name1}, seus status são: Str = {Strength1}, Agi = {Agility1}, Int = {Inteligence1} e HP = {Health1}");
            Console.WriteLine($"{Name2}, seus status são: Str = {Strength2}, Agi = {Agility2}, Int = {Inteligence2} e HP = {Health2}");
            while(!Valid)
            {
                Console.WriteLine("\nQuem você acha que ganha? O personagem 1 ou 2?");
                string input = Console.ReadLine();
                int number = 0;
                if(int.TryParse(input, out number))
                {
                    Console.Clear();
                    switch(number)
                    {
                        case 1:
                            Console.WriteLine($"Você acha que o(a) {Name1} vai vencer!");
                            Valid = true;
                            break;
                        case 2:
                            Console.WriteLine($"Você acha que o(a) {Name2} vai vencer!");
                            Valid = true;
                            break;
                        default:
                            Console.WriteLine("Opção inválida!");
                            break;
                    }
                }
            }
            string result = CalcularWinner();
            if(result == "b")
            {
                Console.WriteLine("\n\nO embate terminou em um empate!");
                Console.WriteLine("\nOs embatentes foram:");
                Console.WriteLine($"{Name1}, seus status são: Str = {Strength1}, Agi = {Agility1}, Int = {Inteligence1} e HP = {Health1}");
                Console.WriteLine($"{Name2}, seus status são: Str = {Strength2}, Agi = {Agility2}, Int = {Inteligence2} e HP = {Health2}");
                Console.WriteLine("\nA regra utilizada foi quem tiver mais força e mais agilidade vence!");

            }
            else
            {
                Console.WriteLine($"\n\nO personagem vencedor nesse embate foi o(a) {result}!");
                Console.WriteLine("\nOs embatentes foram:");
                Console.WriteLine($"{Name1}, seus status são: Str = {Strength1}, Agi = {Agility1}, Int = {Inteligence1} e HP = {Health1}");
                Console.WriteLine($"{Name2}, seus status são: Str = {Strength2}, Agi = {Agility2}, Int = {Inteligence2} e HP = {Health2}");
                Console.WriteLine("\nA regra utilizada foi quem tiver mais força e mais agilidade vence!");
            }
            Console.WriteLine("\nEsse foi o embate de hoje, até a próxima luta pessoal!");
        }

        static string CalcularWinner()
        {
            int Status1 = 0, Status2 = 0;
            Status1 = Agility1 + Strength1;
            Status2 = Agility2 + Strength2;
            if(Status1 > Status2)
                return Name1;
            else if(Status1 < Status2)
                return Name2;
            else
                return "b";
        }
    }
}