namespace GymSystem.Models
{
    public class TrainerSession
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public DateTime StartTime { get; set; }
        public int TrainerId { get; set; }
        public Trainer Trainer { get; set; }
    }
}
