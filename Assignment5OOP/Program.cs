namespace Assignment5OOP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //a) What is a static field, and how is it different from an instance field ?
            //b) What is a static method? Can a static method directly access instance members?
            //c) What is a static constructor, and when is it executed ?
            //d) What is a static class? Can you create an object from a static class?

            // Part 1
            // Q1 - A => both variable refer to the same object in memory.
            // Q1 - B => No, copies an exiting object reference.
            // Q1 - c => Copying an object creates a new object in memory, while copying reference means both variables refer to the same object in memory.

            // Q2 - A => shallow copy creates a new object in memory and copies the values of the value type fields.
            // Q2 - B => deep copy creates a new object and recursively copies all nested object.
            // Q2 - C => Shallow copy copies the reference of the reference-type members both objects refer to the same instance.
            // Q2 - D => Deep copy creates a new instance of each reference-type member and copies their values.
            // Q2 - E => we have a nested object and we want to change it without affecting the original object.

            // Q3 - A => 

        }
    }
}
