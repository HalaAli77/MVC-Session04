using GymSystem.Models;

namespace GymSystem.Data
{
    public static class DataSeeder
    {
        public static void Seed(GymDbContext db)
        {
            if (db.Trainers.Any())
            {
                return;
            }

            db.Trainers.AddRange(
                new Trainer
                {
                    Name = "Mohamed Ahmed",
                    Email = "Mohamed@gmail.com",
                    Phone = "01512345677",
                    DateOfBirth = new DateOnly(1995, 10, 11),
                    Gender = Gender.Male,
                    Specialty = Specialty.Yoga,
                    HireDate = DateTime.Now,
                    Address = new Address { BuildingNumber = "15", Street = "El Thahrir", City = "Giza" }
                },
                new Trainer
                {
                    Name = "Mona Ahmed",
                    Email = "MonaAhmed@gmail.com",
                    Phone = "01512345671",
                    DateOfBirth = new DateOnly(1997, 3, 5),
                    Gender = Gender.Female,
                    Specialty = Specialty.Boxing,
                    HireDate = DateTime.Now,
                    Address = new Address { BuildingNumber = "15", Street = "El Thahrir", City = "Giza" }
                },
                new Trainer
                {
                    Name = "Omar Khaled",
                    Email = "Omar@gmail.com",
                    Phone = "01012345678",
                    DateOfBirth = new DateOnly(1993, 7, 21),
                    Gender = Gender.Male,
                    Specialty = Specialty.Strength,
                    HireDate = DateTime.Now,
                    Address = new Address { BuildingNumber = "8", Street = "Abbas El Akkad", City = "Cairo" },
                    Sessions = new List<TrainerSession>
                    {
                        new TrainerSession { Title = "Morning Strength", StartTime = DateTime.Now.AddDays(2) }
                    }
                });

            db.SaveChanges();
        }
    }
}
