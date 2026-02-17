using System;

namespace Task6
{
    #region Problem 1 - Struct Point + Constructors + ToString()

    public struct Point
    {
        public int X;
        public int Y;

        // Constructor 1
        public Point(int x)
        {
            X = x;
            Y = 0;
        }

        // Constructor 2
        public Point(int x, int y)
        {
            X = x;
            Y = y;
        }

        public override string ToString()
        {
            return $"Point => X: {X}, Y: {Y}";
        }
    }

    #endregion

    #region Question 1 - Why struct can't inherit?

    /*
     Struct is a Value Type.
     Inheritance requires Reference Type behavior.
     Structs cannot inherit from classes or other structs
     but can implement interfaces.
    */

    #endregion


    #region Problem 2 - Access Modifiers

    public class TypeA
    {
        private int F = 10;
        internal int G = 20;
        public int H = 30;

        public void ShowPrivate()
        {
            Console.WriteLine($"Private F = {F}");
        }
    }

    #endregion

    #region Question 2 - Access Modifiers Impact

    /*
     private  -> accessible inside same class only
     internal -> accessible inside same project
     public   -> accessible everywhere

     They control scope, security, and visibility.
    */

    #endregion


    #region Problem 3 - Struct Employee + Encapsulation

    public struct Employee
    {
        private int EmpId;
        private string Name;
        private double Salary;

        public Employee(int id, string name, double salary)
        {
            EmpId = id;
            Name = name;
            Salary = salary;
        }

        public string GetName()
        {
            return Name;
        }

        public void SetName(string name)
        {
            Name = name;
        }

        public double SalaryProp
        {
            get { return Salary; }
            set
            {
                if (value > 0)
                    Salary = value;
            }
        }

        public override string ToString()
        {
            return $"ID: {EmpId}, Name: {Name}, Salary: {Salary}";
        }
    }

    #endregion

    #region Question 3 - Why Encapsulation Important?

    /*
     - Protects data
     - Prevents invalid values
     - Controls modification
     - Improves maintainability
    */

    #endregion


    #region Problem 4 - Constructor Overloading Demo

    /*
     Constructors in structs are special methods
     used to initialize fields when object is created.
     They must initialize all fields.
    */

    #endregion


    #region Problem 5 - Custom ToString() Test

    /*
     Overriding ToString improves:
     - Readability
     - Debugging
     - Clear object representation
    */

    #endregion


    #region Problem 6 - Value Type vs Reference Type

    public class EmployeeClass
    {
        public string Name;
    }

    class Program
    {
        static void ModifyPoint(Point p)
        {
            p.X = 999; // Won't affect original (Value Type)
        }

        static void ModifyEmployee(EmployeeClass e)
        {
            e.Name = "Changed"; // Will affect original (Reference Type)
        }

        static void Main(string[] args)
        {
            // Struct Test
            Point p1 = new Point(5, 10);
            Console.WriteLine(p1);

            ModifyPoint(p1);
            Console.WriteLine("After ModifyPoint: " + p1);

            // Class Test
            EmployeeClass emp = new EmployeeClass();
            emp.Name = "Mohamed";

            ModifyEmployee(emp);
            Console.WriteLine("After ModifyEmployee: " + emp.Name);

            // Encapsulation Test
            Employee e1 = new Employee(1, "Ali", 5000);
            Console.WriteLine(e1);

            e1.SalaryProp = -100; // won't change
            e1.SalaryProp = 7000;
            Console.WriteLine("After Salary Update: " + e1);
        }
    }

    #endregion


    #region Question 6 - Memory Allocation Difference

    /*
     Struct:
        - Stored in Stack
        - Passed by value (copy)
        - Faster

     Class:
        - Stored in Heap
        - Passed by reference
        - Supports inheritance
    */

    #endregion

    #region Part 02 - Copy Constructor

    /*
     Copy Constructor:
     A constructor that takes object of same type
     and copies its data.

     Example:

     public Employee(Employee other)
     {
         this.Name = other.Name;
     }
    */

    #endregion


    #region Part 02 - Indexer

    /*
     Indexer allows object to be accessed like array.

     Example:

     public string this[int index]
     {
         get { return names[index]; }
         set { names[index] = value; }
     }

     Business Cases:
     - Inventory System
     - Student Grades
     - Bank Transactions
    */

    #endregion


    #region Part 02 - Keywords Summary

    /*
     struct
     class
     constructor
     overloading
     encapsulation
     access modifiers
     override
     ToString
     value type
     reference type
     indexer
    */

    #endregion

    #region Linkdin article
    //Linkdin Article
    //https://www.linkedin.com/posts/mohammed-elnakib-936244303_csharp-dotnet-oop-share-7429324300240785408-dFb7?utm_source=social_share_send&utm_medium=member_desktop_web&rcm=ACoAAE10rDoBzJ1AE_ec1NGEm6GmRGmwcceO8lU
    #endregion
}