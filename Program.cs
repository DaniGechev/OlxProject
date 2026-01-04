using olx.Core;
using olx.Data;
using olx.Data.Models;
using System.Linq;
using System.Text;

Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;

using (var db = new OlxDbContext())
{
    db.Database.EnsureCreated();

    if (!db.Categories.Any())
    {
        db.Categories.AddRange(new[]
        {
            new Category { Name = "Електроника" },
            new Category { Name = "Автомобили" },
            new Category { Name = "Имоти" },
            new Category { Name = "Дом и градина" },
            new Category { Name = "Мода" }
        });
        db.SaveChanges();
    }
}

Engine engine = new Engine();
engine.Run();