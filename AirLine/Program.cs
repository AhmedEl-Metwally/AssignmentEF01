using AirLine.Data;
using AirLine.Models;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

var _Context = new ApplicationDbContext();


//2.Apply CRUD Operations(Insert, Select, Update, Delete) to your database.
#region a.Insert a new airline named "EgyptAir" with contact person "Ahmed Ali", phone "0123456789" and “0113654789”, and address "Cairo".

var airLine = new Airline
{
   Name = "EgyptAir",
   ContPerson = "Ahmed Ali",
   Address = "Cairo",
   AirlinePhones = new List<AirlinePhone>
    {
        new AirlinePhone { Phone = 0123456789 } ,
        new AirlinePhone { Phone = 0113654789 }
    }
};

_Context.Airlines.Add(airLine);
_Context.SaveChanges();

Console.WriteLine(" Airline EgyptAir has been inserted successfully.");

#endregion

#region b.Add a new aircraft with model "Model01", capacity 180, and airline = "EgyptAir".

var egyptAir = _Context.Airlines.FirstOrDefault(a => a.Name == "EgyptAir");

if (egyptAir != null)
{
    var aircraft2 = new Aircraft
    {
        Model = "Model01",
        Capacity = 180,
        AirlineId = egyptAir.AirlineId
    };

    _Context.Aircraft.Add(aircraft2);
    _Context.SaveChanges();
    Console.WriteLine(" Aircraft Model01 has been added to EgyptAir successfully.");
}
else
    Console.WriteLine("Airline EgyptAir not found!");

#endregion


#region c.Record a new transaction of amount 50000 with description "Tickets" for "EgyptAir".

var egyptAir2 = _Context.Airlines.FirstOrDefault(a => a.Name == "EgyptAir");

if (egyptAir2 != null)
{
    var transaction = new Transaction
    {
        Amount = 50000,
        Description = "Tickets",
        AirlineId = egyptAir2.AirlineId
    };

    _Context.Transactions.Add(transaction);
    _Context.SaveChanges();
    Console.WriteLine(" Transaction of amount 50000 for Tickets has been recorded for EgyptAir");
}
else
    Console.WriteLine("Airline EgyptAir not found!");

#endregion


#region d.Select all employees who work in "EgyptAir".

string jsonFile = "employees.json";

if (!File.Exists(jsonFile))
{
    Console.WriteLine("The file employees.json does not exist.");
    return;
}

string jsonContent = File.ReadAllText(jsonFile);

var jsonEmployees = JsonSerializer.Deserialize<List<JsonEmployee>>(jsonContent);

var employees = jsonEmployees.Select(e => new Employee
{
    Name = e.EmpName,
    Address = $"{e.EmpAddress.Street}, {e.EmpAddress.City}, {e.EmpAddress.Country}"
}).ToList();

var egyptAirEmployees = jsonEmployees
    .Where(e => e.DepartmentId == 10)
    .Select(e => new Employee
    {
        Name = e.EmpName,
        Address = $"{e.EmpAddress.Street}, {e.EmpAddress.City}, {e.EmpAddress.Country}"
    })
    .ToList();

if (egyptAirEmployees.Count > 0)
{
    Console.WriteLine("Employees who work in EgyptAir:");
    foreach (var emp in egyptAirEmployees)
        Console.WriteLine($"Name: {emp.Name}, Address: {emp.Address}");
}
else
    Console.WriteLine("No employees found for EgyptAir.");

#endregion


#region Show all transactions (id, description, amount) recorded by "EgyptAir"

var egyptAirTransactions = _Context.Transactions
    .Where(t => t.Airline.Name == "EgyptAir")
    .Select(t => new
    {
        t.TransactionId,
        t.Description,
        t.Amount
    }).ToList();

if (egyptAirTransactions.Count > 0)
{
    Console.WriteLine("Transactions recorded by EgyptAir:");
    foreach (var item in egyptAirTransactions)
        Console.WriteLine($"ID: {item.TransactionId}, Description: {item.Description}, Amount: {item.Amount}");
}
else
    Console.WriteLine("No transactions found for EgyptAir.");


#endregion

#region f.Get the total number of employees working in each airline.

var employeeCountPerAirline = _Context.Employees
    .Include(e => e.Airline)
    .GroupBy(e => e.Airline.Name)
    .Select(g => new
    {
        AirlineName = g.Key,
        EmployeeCount = g.Count()
    }).ToList();

foreach (var item in employeeCountPerAirline)
    Console.WriteLine($"Airline: {item.AirlineName}, Total Employees: {item.EmployeeCount}");


#endregion


#region g.Change the capacity of the “Model01”  aircraft to 200.

var aircraft = _Context.Aircraft.FirstOrDefault(a => a.Model == "Model01");

if (aircraft != null)
{
    aircraft.Capacity = 200;
    _Context.SaveChanges();
    Console.WriteLine(" Aircraft Model01 capacity has been updated to 200.");
}
else
    Console.WriteLine("Aircraft Model01 not found!");

#endregion


#region h.Delete all transactions older than 2020.

var oldTransactions = _Context.Transactions.Where(t => t.Date < 2000).ToList();
if (oldTransactions.Count > 0)
{
    _Context.Transactions.RemoveRange(oldTransactions);
    _Context.SaveChanges();
    Console.WriteLine(" All transactions older than 2020 have been deleted.");
}
else
    Console.WriteLine("No transactions older than 2020 found!");

#endregion


#region i.Insert a new route from "Cairo" to "Dubai", classification "International", distance 2400 km.

var newRoute = new Route
{
    Origin = "Cairo",
    Destination = "Dubai",
    Classification = "International",
    Distance = 2400
};
_Context.Routes.Add(newRoute);
_Context.SaveChanges();
Console.WriteLine(" New route from Cairo to Dubai has been inserted successfully.");

#endregion


#region Assign  “Model01”  aircraft to Route From  "Cairo" to "Dubai". With duration 4 hours, price 3000 LE

var aircraft3 = _Context.Aircraft.FirstOrDefault(a => a.Model == "Model01");
var route = _Context.Routes.FirstOrDefault(r => r.Origin == "Cairo" && r.Destination == "Dubai");

if (aircraft3 != null && route != null)
{
    DateTime departure = DateTime.Now;
    DateTime arrival = departure.AddHours(4);

    var aircraftRoute = new AircraftRoute
    {
        AircraftId = aircraft3.AircraftId,
        RouteId = route.RouteId,
        Departure = departure,
        Arrival = arrival,
        NumOfPass = 0,
        Price = 3000
    };
    _Context.AircraftRoutes.Add(aircraftRoute);
    _Context.SaveChanges();
    Console.WriteLine($"Aircraft '{aircraft3.Model}' assigned to route Cairo → Dubai with duration 4h and price 3000 LE.");
}
else
    Console.WriteLine("Aircraft or Route not found.");



#endregion
