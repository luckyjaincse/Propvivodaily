// practice session

// Warrior w1 = new Warrior("warrior1", "attack");
//         w1.show();

//         Mage m1=new Mage("mage 1","heal");
//         m1.show();

//         Character c1=new Character("character 1");
//         c1.show();


// class Character
// {
//     public string name;
//     public Character(string Name)
//     {
//         this.name=Name;
//     }

//     public virtual void show()
//     {
//         Console.WriteLine($"The charcter name is {name}");
//     }
// } ;
// class Warrior : Character
// {
//     private string ability="";
//     public Warrior(string name,string ability) : base(name)
//     {
//         this.name=name;
//         this.ability=ability;
//     }
//      public override void show()
//     {
//         Console.WriteLine($"The name is {name}  and the ability is {ability}");
//     }
// }
// class Mage : Character
// {
//     private string ability="";
//     public Mage(string name,string ability) : base(name)
//     {
//         this.name=name;
//         this.ability=ability;
//     }
//      public override void show()
//     {
//         Console.WriteLine($"The name is {name}  and the ability is {ability}");
//     }
// }

// class Program
// {
//     static void Main(string[] args)
//     {
//         Warrior w1 = new Warrior("warrior1", "attack");
//         w1.show();

//         Mage m1=new Mage("mage 1","heal");
//         m1.show();

//         Character c1=new Character("character 1");
//         c1.show();
//     }
// }



// interface IFlyable{void fly();}
// interface Healable{void heal();}
// class Warrior: IFlyable
// {
//     public void fly()
//     {
//         Console.WriteLine("A Warrior can fly");
//     }
// }
// class Mage: Healable
// {
//     public void heal()
//     {
//         Console.WriteLine("A Mage can heal");
//     }
// }


// Main


// access modifiers 
// int Add( ref int a,int b,int c=0,int d = 10)
// {
//     int sum=a+b+c+d;
//     return sum;
// }

// modules and collections 
using System;
class Program{
    public static void Main()
    {
        // int []marks = new int[1];

        // marks[0]=5;
        // marks[1]=6;


        // Console.WriteLine($"First student marks {marks[0]}");
        // Console.WriteLine($"second student marks {marks[1]}");
        // return 0;


        // int[] prices={100,140,120,130};
        // Array.Sort(prices);
        // Array.Reverse(prices);
        // // foreach(int price in prices)
        // // {
        // //     Console.Write($"{price},");
        // // }

        // Console.WriteLine($"My highest price is {prices[0]}");



        // var cities = new List<string> {"bhilwara","jaipur","surat"};
        // Console.WriteLine($"Total cities : {cities.Count}");

        // cities.Remove("surat");
        // cities.Add("delhi");

        // foreach(String city in cities)
        // {
        //     Console.Write($"--{city}");
        // }

        var studentrecords=new Dictionary<string, int>
        {
            {"Lucky",12},
            {"Siya",20}
        };

        foreach(var entry in studentrecords)
        {
            Console.WriteLine($"--{entry.Key}:{entry.Value}");
        }
    }
}





// debugging 
// int count=10;
// count++;

// Console.WriteLine("Hello World");

