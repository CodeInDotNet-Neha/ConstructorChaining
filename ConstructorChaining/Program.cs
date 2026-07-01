Console.WriteLine("Constructor Chaining");

//Constructor chaining is the process where multiple cconstructor will be in the call and they will overload using this keywords. 
//this is the techniques where constructor calls within the same class or by child class using base 
//centralized management and supports dry principle
//this - calls master constructor within same class
//base - calls the master constructor in derived class

#region object creation 
Employee employee = new Employee(12, "master", "Desk Engineer");
Employee employee1 = new Employee(13, "master");
Employee employee2 = new Employee(14);

FullTimeEmployee fullTimeEmployee = new FullTimeEmployee(15);


#endregion
//parent class
class Employee
{
    #region properties
    public int Id { get; set; }
    public string Name { get; set; }
    public string Role { get; set; }
    #endregion

    #region constructor
    //master constructor
    public Employee(int id, string name, string role)
    {
        Id = id;
        Name = name;
        Role = role;
        Console.WriteLine("Master constructor called");
    }

    //call master constructor with default value for role 
    //overload constructor
    public Employee(int id, string name) : this(id, name, "IT Engineer")
    {
        Console.WriteLine("\nTwo parameter constructor called");
    }

    //call master constructor with default value for role  and name
    //overload constructor // will calls 1st master constructor then this constructor
    public Employee(int id): this(id, "test", "Software engineer")
    {
        Console.WriteLine("\nOne parameter constructor called");
    }
    #endregion

}

//child class 
class FullTimeEmployee : Employee
{
    #region constructor
    public FullTimeEmployee(int id) : base(id)
    {
        Console.WriteLine("Child class - one parameter");
    }
    #endregion

}