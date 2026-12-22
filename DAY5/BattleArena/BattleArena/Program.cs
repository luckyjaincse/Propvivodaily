//    Character hero1 = new Character();
//    hero1.Name="Lucky";
//    Character hero2 = new Character();
//    hero2.Name="Luck";
//Console.WriteLine($"{hero1.Name}--HP:{hero1.Health}");
//Console.WriteLine($"{hero2.Name}--HP:{hero2.Health}");



//Character hero1 = new Character("lucky");
//Console.WriteLine($"{hero1.Name} joined HP:{hero1.Health}");


Character hero1 = new Character("Lucky");

hero1.TakeDamage(1000);
Console.WriteLine($"{hero1.Name}--HP:{hero1.Health}");


List<Character> squad = new()
{
    new Warrior("Thor"),
    new Mage("Merrlin"),
    new Dragon("smuang")
};




