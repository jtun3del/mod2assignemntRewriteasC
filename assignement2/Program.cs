using System;
namespace assignement2;

class Assignment2 {
    // Main Method
    public static void Main(){
        Employee employee = new Employee("Peter", "Piper", "333-33-3333");

        employee.DoFirstTimeOrientation("A101");
        employee.PrintReport();
    }
}