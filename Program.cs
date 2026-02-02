using System.Globalization;
using Microsoft.EntityFrameworkCore;
using Restoran_task.Models;
using Restoran_task.DAL;

using (var db = new RestaurantDbContext())
{
  if (!db.Menus.Any())
  {
    db.Menus.AddRange(
      new Menu
      {
        ProductName = "pizza",
        Price = 10m,
      },
      new Menu
      {
        ProductName = "Burgers",
        Price = 15m,
      },
      new Menu
      {
        ProductName = "Sezar Salad ",
        Price = 20m,
      },
      new Menu{ ProductName = "cola", Price = 4m},
      new Menu{ ProductName = "Chicken kebab",Price = 15m},
      new Menu{ ProductName = "Stake",Price = 20m},
      new Menu{ ProductName = "Salad",Price = 15m}
    );
    db.SaveChanges();
  }

  Console.WriteLine("Menu");
  var menu = db.Menus.ToList();
  foreach (var m in menu)
  {
    Console.WriteLine($"{m.Id}-{m.ProductName}-- {m.Price}AZN");
  }
  
  
  Console.WriteLine("Melumatlarinizi daxil edin:");
  string name = Console.ReadLine();
  string email = Console.ReadLine();
  string phone = Console.ReadLine();
  var customer = new Customer
  {
    Name = name,
    Email = email,
    Phone = phone
  };
  db.Customers.Add(customer);
  db.SaveChanges();

  Console.WriteLine("Sifarisinizi daxil edin:");
  if (int.TryParse(Console.ReadLine(), out int id))
  {
    var selectedProduct= db.Menus.FirstOrDefault(p => p.Id == id);
    if (selectedProduct != null)
    {
      var order = new Order
      {
        CustomerId = customer.ID,
        TotalAmount = selectedProduct.Price,
        IsPaid = false,
        IsCompleted = false
      };
      order.OrderItems.Add(new OrderItem
      {
        ProductName =  selectedProduct.ProductName,
        Price = selectedProduct.Price,
      });
      db.Orders.Add(order);
      db.SaveChanges();
      Console.WriteLine("Odenilecek mebleg"+" "+order.TotalAmount+" "+"AZN");
      Console.WriteLine("Odenisi etmek ucun enter'i basin");
      Console.ReadLine();
      order.IsPaid = true;
      db.SaveChanges();
    }
  }
}