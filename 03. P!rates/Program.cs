
using System;
using System.Collections.Generic;
using System.Linq;
public class Hero
{
    public string Name { get; set; }

    public int HP { get; set; }

    public int MP { get; set; }

    public Hero(string name, int hp, int mp)
    {
        Name = name;
        Heal(hp);
        Recharge(mp);

    }

    public int Heal(int hp)
    {
        int recoveredHP = Math.Min(hp, 100 - HP);
        HP += recoveredHP;
        return recoveredHP;
    }
    public int Recharge(int mp)
    {
        int recoveredMP = Math.Min(mp, 200 - MP);
        MP += recoveredMP;
        return recoveredMP;

    }

    public override string ToString()
    {
        return $"{Name}\n  HP: {HP}\n  MP: {MP}";

    }
}
class Program
{
    public static List<Hero> party = new List<Hero>();
    static void Main()
    {

        int heroesCount = int.Parse(Console.ReadLine());

        for (int i = 0; i < heroesCount; i++)
        {
            string[] heroArguements = Console.ReadLine().Split(" ");
            Hero newHero = new Hero(heroArguements[0],
                int.Parse(heroArguements[1]),
                int.Parse(heroArguements[2]));

            party.Add(newHero);
        }
        string input = "";
        while ((input = Console.ReadLine()) != "End")
        {
            string[] arguements = input.Split(" - ");
            switch (arguements[0])
            {
                case "CastSpell":
                    CastSpell(arguements[1], int.Parse(arguements[2]), arguements[3]);
                    break;
                case "TakeDamage":
                    TakeDamage(arguements[1], int.Parse(arguements[2]), arguements[3]);
                    break;
                case "Recharge":
                    Recharge(arguements[1], int.Parse(arguements[2]));
                    break;
                case "Heal":
                    Heal(arguements[1], int.Parse(arguements[2]));
                    break;


            }
        }
        foreach (Hero hero in party)
        {
            Console.WriteLine(hero.ToString());
        }

    }

    private static void CastSpell(string hero, int mp, string spellName)
    {
        Hero foundHero = FindHeroByName(hero);
        if (foundHero != null && foundHero.MP >= mp)
        {
            foundHero.MP -= mp;
            Console.WriteLine($"{foundHero.Name} has successfully cast {spellName} and now has {foundHero.MP} MP!");
        }
        else
        {
            Console.WriteLine($"{foundHero.Name} does not have enough MP to cast {spellName}!");
        }
    }
    private static void TakeDamage(string hero, int damage, string attacker)
    {
        Hero foundHero = FindHeroByName(hero);
        if (foundHero == null) return;
        {
            foundHero.HP -= damage;
        }
        if (foundHero.HP > 0)
        {
            Console.WriteLine($"{foundHero.Name} was hit for {damage} HP by {attacker} and now has {foundHero.HP} HP left!");
        }
        else
        {
            party.Remove(foundHero);
            Console.WriteLine($"{foundHero.Name} has been killed by {attacker}!");
        }
    }
    static private void Recharge(string hero, int ammount)
    {
        Hero foundHero = FindHeroByName(hero);
        if (foundHero != null)
        {
            int recoveredMP = foundHero.Recharge(ammount);
            Console.WriteLine($"{foundHero.Name} recharged for {recoveredMP} MP!");
        }
    }
    private static void Heal(string hero, int ammount)
    {
        Hero foundHero = FindHeroByName(hero);
        if (foundHero != null)
        {
            int recoveredHP = foundHero.Heal(ammount);
            Console.WriteLine($"{foundHero.Name} healed for {recoveredHP} HP!");
        }
    }
    private static Hero FindHeroByName(string hero)
    {
        return party.FirstOrDefault(h => h.Name == hero);
    }
}
