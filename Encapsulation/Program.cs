using System.Drawing;
using System.Runtime.InteropServices;
using System.Runtime.Intrinsics.X86;
using System.Security.AccessControl;

namespace Encapsulation
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Q1: Explain with code example how class and struct behave differently
            // STRUCT ,value type, store value type in stack,Cannot inherit from other structs or classes

            //Point p1;
            //p1.X = 10;
            //p1.Y = 20;

            //Point p2 = p1;   // p2 is a COPY of p1
            //p2.X = 99;        // 

            // CLASS ,Reference type, store value type in heap reference on stack

            //    class Student
            //{
            //    public string Name;
            //    public int Age;

            //    public void Introduce()
            //    {
            //        Name = "Asma";
            //        Age = 26;

            //        Console.WriteLine($"Hi, I'm {Name}, age {Age}");
            //    }
            //}

            // Q2: Explain the difference between public and private access modifiers with an example.

            //private Accessibility: The member is only accessible within the class or struct it is defined in. It cannot be accessed from outside the class.
            // Usage: Use for members that should only be accessible within the class, often for internal implementation details.
            // like Password not appear to anyone.



            //public Accessibility: The member is accessible from anywhere in the application, both within the same assembly(project) and from other assemblies.
            //Usage: Use when you want to expose a class or method to other code.
            // example like login() accessable for each one.


            //  Q3 : Describe the steps to create and use a class library in Visual Studio.
            // create class library project 
            // then use it in main project console app


            // Q4 : What is a class library? Why do we use class libraries?
            // like a toolbox  it contains tools (classes) you can carry to any job (project).has no Main method and cannot run on its own.
            //  for Maintainance ,reusability, Teamwork ,organization,




        }

    }
