namespace GymSystem.Models
{
    public class Trainer
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public DateOnly DateOfBirth { get; set; }
        public Gender Gender { get; set; }
        public Specialty Specialty { get; set; }
        public DateTime HireDate { get; set; }
        public Address Address { get; set; }
        public ICollection<TrainerSession> Sessions { get; set; } = new List<TrainerSession>();
    }
}
