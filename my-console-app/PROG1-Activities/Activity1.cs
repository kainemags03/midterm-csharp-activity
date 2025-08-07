using System;

namespace MyConsoleApp

{
    public class Activity1
    {
        // Fix the error in the code. 
        // Check for red wiggly lines.
        // Check if the variable has an appropriate value based on its data type

        public string GetVariableDataTypes()
        {
            // Corrected variable declarations
            int age = 20; // Age as an integer
            string name = "Anna"; // Name as a string
            bool isStudent = true; // Student status as a boolean

            // Return a formatted string with the variable values
            return $"Age: {age}, Name: {name}, Is Student: {isStudent}";
        }
    }
}