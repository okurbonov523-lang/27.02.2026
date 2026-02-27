// using System;

// interface IVehicle
// {
//     void Drive();
//     bool Refuel(int amount);
// }

// class Car : IVehicle
// {
//     private int gasoline;

//     public Car(int startGasoline)
//     {
//         gasoline = startGasoline;
//     }

//     public void Drive()
//     {
//         if (gasoline > 0)
//         {
//             Console.WriteLine("Driving");
//         }
//     }

//     public bool Refuel(int amount)
//     {
//         gasoline = gasoline + amount;
//         return true;
//     }
// }

// partial class Program
// {
//     static void Main()
//     {
//         Car car = new(0);
//         int refuelAmount = Convert.ToInt32(Console.ReadLine());
//         car.Refuel(refuelAmount);
//         car.Drive();
//     }
// }

// // _---------------Task-2



// abstract class Animal
// {
//     public string Name { get; set; }

//     public void SetName(string name)
//     {
//         Name = name;
//     }

//     public string GetName()
//     {
//         return Name;
//     }

//     public abstract void Eat();
// }

// class Dog : Animal
// {
//     public override void Eat()
//     {
//         Console.WriteLine("Eating");
//     }
// }




// Dog dog = new();
//         string name = Console.ReadLine();
//         dog.SetName(name);
//         Console.WriteLine(dog.GetName());
//         dog.Eat();



// // --------task-3



// interface Readable
// {
//     void Read();
// }

// interface Borrowable
// {
//     void Borrow();
//     void ReturnBook();
// }

// abstract class AbstractBook : Readable
// {
//     public string Title { get; set; }
//     public string Author { get; set; }

//     public void Read()
//     {
//         Console.WriteLine("The book is being read");
//     }
// }

// class Book : AbstractBook, Borrowable
// {
//     public void Borrow()
//     {
//         Console.WriteLine("The book has been borrowed");
//     }

//     public void ReturnBook()
//     {
//         Console.WriteLine("The book has been returned");
//     }
// }


    
    
//         Book book = new();
//         book.Title = "C# Programming";
//         book.Author = "John Doe";
        
//         book.Read();
//         book.Borrow();
//         book.ReturnBook();
   
