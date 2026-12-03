# Zoo_Management_System

## Description

I built this small C# (.NET 8) console app to show how basic object-oriented programming and SOLID principles work in practice. The zoo has a lion, a parrot, and a snake, each with its own sound and feeding behavior.

Feel free to use it as a learning example. I hope it helps if you're getting started with classes and interfaces.

## Features
- **Abstraction & Inheritance**: `Animal` is an abstract base class for all animals.  
- **Polymorphism**: Each animal overrides the `MakeSound()` method, returning a unique sound.  
- **Encapsulation**: Properties use private fields with getters/setters.  
- **Interface Segregation**: `IFeedable` defines the feeding behavior for feedable animals.  

## Example Usage
```csharp
List<Animal> zoo = new List<Animal>
{
    new Lion("Simba", 5, true),
    new Parrot("Polly", 2),
    new Snake("Nagini", 4, true)
};

foreach (var animal in zoo)
{
    Console.WriteLine($"{animal.Name} says: {animal.MakeSound()}");
}

foreach (var animal in zoo.OfType<IFeedable>())
{
    animal.Feed();
}
```
<img width="963" height="315" alt="image" src="https://github.com/user-attachments/assets/67750358-9a22-4642-ab85-ac657c6f4e5d" />

