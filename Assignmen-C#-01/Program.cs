using System.Collections;
using System.ComponentModel;
using System.Reflection.Emit;
using System.Reflection.Metadata;
using System.Security.AccessControl;
using System.Security.Claims;
using System.Threading.Channels;
using static System.Collections.Specialized.BitVector32;
using static System.Formats.Asn1.AsnWriter;
using static System.Net.WebRequestMethods;
using static System.Reflection.Metadata.BlobBuilder;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Assignmen_C__01
{
    internal class Program
    {
        static void Main(string[] args)
        {

            #region Question 1: Regions
            // ══════════════════════════════════════════════════════════════════════
            // QUESTION 2: REGIONS
            // ══════════════════════════════════════════════════════════════════════
            //
            // Q: What is the purpose of #region and #endregion directives in C#? 
            //    How do they help in code organization?
            //The purpose of #region and #endregion in C# is to organize code by allowing developers to group and collapse sections of code in the IDE.

            //They help in code organization by:

            //Improving readability of large files

            //Allowing developers to hide or expand code sections

            //Making navigation easier
            //Structuring code into logical groups
            // ══════════════════════════════════════════════════════════════════════

            //Nested Region Example

            #endregion

            #region Question 2: Variable Declaration - Explicit vs Implicit
            // ══════════════════════════════════════════════════════════════════════
            // QUESTION 3: VARIABLE DECLARATION - EXPLICIT VS IMPLICIT
            // ══════════════════════════════════════════════════════════════════════
            //
            // Q: What is the difference between explicit and implicit variable 
            //    declaration in C#? Provide examples of both.


            // ══════════════════════════════════════════════════════════════════════


            //Explicit variable declaration is when the programmer specifies the variable type directly (e.g., int x = 5;).
            var number = 10;        // int
            var name = "Mina";      // string
            var price = 9.99;       // double

            //Implicit variable declaration uses the 'var' keyword, allowing the compiler to infer the type based on the assigned value (e.g., var x = 5;).
            var data = new Dictionary<string, List<int>>();

            #endregion

            #region Question 3: Constants
            // ══════════════════════════════════════════════════════════════════════
            // QUESTION 4: CONSTANTS
            // ══════════════════════════════════════════════════════════════════════
            //
            // Q: Write the syntax for declaring a constant in C#. Why would you use 
            //    a constant instead of a regular variable?
            //
            // ══════════════════════════════════════════════════════════════════════

            //constant is used when the value should never change during program execution.
            //It improves code safety, readability, and prevents accidental modification compared to a regular variable.

            // Constant examples
            const int MaxValue = 100;

            #endregion

            #region Question 4: Class-level vs Method-level Scope
            // ══════════════════════════════════════════════════════════════════════
            // QUESTION 4: CLASS-LEVEL VS METHOD-LEVEL SCOPE
            // ══════════════════════════════════════════════════════════════════════
            //
            // Q: Explain the difference between class-level scope and method-level 
            //    scope with examples.
            //
            // ══════════════════════════════════════════════════════════════════════
            //Class - level scope refers to variables declared inside a class but outside methods; they are accessible to all methods of the class and live as long as the object exists.
            class Person
            {
                int age = 25; // Class-level variable

                public void PrintAge()
                {
                    Console.WriteLine(age);
                }
            }

            //Method-level scope refers to variables declared inside a method; they are accessible only within that method and exist only during its execution.
            class Persontwo
            {
                    public void PrintAge()
                    {
                        int age = 25; // Method-level variable
                        Console.WriteLine(age);
                    }
        }

        #endregion

        #region Question 5: Block-level Scope
        // ══════════════════════════════════════════════════════════════════════
        // QUESTION 5: BLOCK-LEVEL SCOPE
        // ══════════════════════════════════════════════════════════════════════
        //
        // Q: What is block-level scope? Give an example showing a variable that 
        //    is only accessible within a specific block.
        //
        // ══════════════════════════════════════════════════════════════════════
        //Block-level scope means that a variable declared inside a code block { } is accessible only within that block and not outside it.
        
        //Example:
        //if (true)
        //{
        //    int x = 10;
        //        Console.WriteLine(x); 
        //}

        // Console.WriteLine(x); // invalid

        #endregion

    #region Question 6: Variable Lifetime - Local vs Static
    // ══════════════════════════════════════════════════════════════════════
    // QUESTION 6: VARIABLE LIFETIME - LOCAL VS STATIC
    // ══════════════════════════════════════════════════════════════════════
    //
    // Q: What is variable lifetime? Explain the lifetime of local variables 
    //    vs static variables.
    //
    // ══════════════════════════════════════════════════════════════════════


    #endregion

    #region Question 7: Garbage Collector
    // ══════════════════════════════════════════════════════════════════════
    // QUESTION 7: GARBAGE COLLECTOR
    // ══════════════════════════════════════════════════════════════════════
    //
    // Q: What is the Garbage Collector in C#? How does it affect the 
    //    lifetime of objects?
    //
    // ══════════════════════════════════════════════════════════════════════


    #endregion

    #region Question 8: Variable Shadowing
    // ══════════════════════════════════════════════════════════════════════
    // QUESTION 8: VARIABLE SHADOWING
    // ══════════════════════════════════════════════════════════════════════
    //
    // Q: What is variable shadowing in C#? Does C# allow shadowing in 
    //    nested blocks within the same method?
    //
    // ══════════════════════════════════════════════════════════════════════

    #endregion

    #region Question 9: C# Naming Rules
    // ══════════════════════════════════════════════════════════════════════
    // QUESTION 9: C# NAMING RULES
    // ══════════════════════════════════════════════════════════════════════
    //
    // Q: List five rules that must be followed when naming variables in C#.
    //
    // ══════════════════════════════════════════════════════════════════════

    #endregion

    #region Question 10: Naming Conventions
    // ══════════════════════════════════════════════════════════════════════
    // QUESTION 10: NAMING CONVENTIONS
    // ══════════════════════════════════════════════════════════════════════
    //
    // Q: What naming conventions are recommended for: (a) local variables, 
    //    (b) class names, (c) constants?
    //
    // ══════════════════════════════════════════════════════════════════════
    #endregion

    #region Question 11: Error Types
    // ══════════════════════════════════════════════════════════════════════
    // QUESTION 11: ERROR TYPES
    // ══════════════════════════════════════════════════════════════════════
    //
    // Q: Compare and contrast syntax errors, runtime errors, and logical 
    //    errors. Provide an example of each.
    //
    // ══════════════════════════════════════════════════════════════════════

    #endregion

    #region Question 12: Exception Handling Importance
    // ══════════════════════════════════════════════════════════════════════
    // QUESTION 12: EXCEPTION HANDLING IMPORTANCE
    // ══════════════════════════════════════════════════════════════════════
    //
    // Q: Why is exception handling important in C#? What would happen if 
    //    you don't handle exceptions?
    //
    // ══════════════════════════════════════════════════════════════════════


    #endregion

    #region Question 13: try-catch-finally
    // ══════════════════════════════════════════════════════════════════════
    // QUESTION 13: TRY-CATCH-FINALLY
    // ══════════════════════════════════════════════════════════════════════
    //
    // Q: Write a code example demonstrating try-catch-finally. Explain when 
    //    the finally block executes.
    //
    // ══════════════════════════════════════════════════════════════════════

    #endregion

    #region Question 14: Common Built-in Exceptions
    // ══════════════════════════════════════════════════════════════════════
    // QUESTION 14: COMMON BUILT-IN EXCEPTIONS
    // ══════════════════════════════════════════════════════════════════════
    //
    // Q: List and explain five common built-in exceptions in C# with 
    //    scenarios when each would occur.
    //
    // ══════════════════════════════════════════════════════════════════════
    #endregion

    #region Question 15: Multiple catch Blocks
    // ══════════════════════════════════════════════════════════════════════
    // QUESTION 15: MULTIPLE CATCH BLOCKS
    // ══════════════════════════════════════════════════════════════════════
    //
    // Q: Why is the order of catch blocks important when handling multiple 
    //    exceptions? Write code showing correct ordering.
    //
    // ══════════════════════════════════════════════════════════════════════

    #endregion

    #region Question 16: throw Keyword
    // ══════════════════════════════════════════════════════════════════════
    // QUESTION 16: THROW KEYWORD
    // ══════════════════════════════════════════════════════════════════════
    //
    // Q: What is the difference between 'throw' and 'throw ex' when 
    //    re-throwing an exception? Which one preserves the stack trace?
    //
    // ══════════════════════════════════════════════════════════════════════
    #endregion

    #region Question 17: Stack and Heap Memory
    // ══════════════════════════════════════════════════════════════════════
    // QUESTION 17: STACK AND HEAP MEMORY
    // ══════════════════════════════════════════════════════════════════════
    //
    // Q: Explain the differences between Stack and Heap memory in C#. 
    //    What types of data are stored in each?
    //
    // ══════════════════════════════════════════════════════════════════════


    #endregion

    #region Question 18: Value Types vs Reference Types
    // ══════════════════════════════════════════════════════════════════════
    // QUESTION 18: VALUE TYPES VS REFERENCE TYPES
    // ══════════════════════════════════════════════════════════════════════
    //
    // Q: Write a code example showing how value types and reference types 
    //    behave differently when assigned to another variable.
    //
    // ══════════════════════════════════════════════════════════════════════

    #endregion

    #region Question 19: Object in C#
    // ══════════════════════════════════════════════════════════════════════
    // QUESTION 19: OBJECT IN C#
    // ══════════════════════════════════════════════════════════════════════
    //
    // Q: Why is 'object' considered the base type of all types in C#? 
    //    What methods does every type inherit from System.Object?
    //
    // ══════════════════════════════════════════════════════════════════════

    #endregion
}
}
}
