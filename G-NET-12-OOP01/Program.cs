using System;
using System.ComponentModel;
using System.Diagnostics.Metrics;
using System.Security.AccessControl;
using System.Security.Claims;
using static System.Net.Mime.MediaTypeNames;
/*
class MyClass
{
    public int Value;
}

struct MyStruct
{
    public int Value;
}

class Program
{
    static void Main()
    {
        // Class (Reference Type)
        MyClass c1 = new MyClass();
        c1.Value = 10;

        MyClass c2 = c1; // Copies reference
        c2.Value = 20;

        Console.WriteLine("Class c1.Value = " + c1.Value); // 20
        Console.WriteLine("Class c2.Value = " + c2.Value); // 20

        // Struct (Value Type)
        MyStruct s1;
        s1.Value = 10;

        MyStruct s2 = s1; // Copies actual data
        s2.Value = 20;

        Console.WriteLine("Struct s1.Value = " + s1.Value); // 10
        Console.WriteLine("Struct s2.Value = " + s2.Value); // 20
    }}*/

//>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>

// public → Accessible from anywhere(inside and outside the class)
// private → Accessible only (inside the same class)

/*
class Person
{
    public string Name;      // Accessible from anywhere
    private int Age;         // Accessible only inside the same class

    public void SetAge(int age)
    {
        Age = age; // Allowed because it's inside the same class
    }

    public void Display()
    {
        Console.WriteLine("Name: " + Name);
        Console.WriteLine("Age: " + Age);
    }
}

class Program
{
    static void Main()
    {
        Person p = new Person();

        p.Name = "Mahmoud"; // Allowed (public)
        // p.Age = 25;      // Error (private - not accessible here)

        p.SetAge(25);       // Correct way to set private field
        p.Display();
    }
}

*/
//>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>
//Click Create a new project

//Search for Class Library

//Select Class Library and click Next

//Enter: Project Name( MyLibrary)

//Click Create
//--------------
//Step 2: Add Classes and Methods to the Library
//--------------
//Step 3: Build the Class Library

//Right - click the Class Library project

//Click Build
//--------------
//Step 5: Add Reference to the Class Library

//Right - click the main project

//Click Add → Project Reference

//Check the Class Library project

//Click OK
//--------------
//Step 6: Use the Class Library in Your Main Project
using MyLibrary;

class Program
{
    static void Main()
    {
        Calculator calc = new Calculator();
        int result = calc.Add(5, 3);

        Console.WriteLine("Result = " + result);
    }
}
//--------------
//Step 7: Run the Application

//*****************************************

//What is a Class Library?

//A Class Library in C# is a collection of reusable classes, methods, and components compiled into a DLL
// that can be used by multiple applications.

//Why Do We Use Class Libraries?
//1. Code Reusability:
//2. Better Code Organization
//3. Easy Maintenance
//4. Team Development
//5. Security and Encapsulation