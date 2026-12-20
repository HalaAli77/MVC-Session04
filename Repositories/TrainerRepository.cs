using GymSystem.Data;
using GymSystem.Models;

namespace GymSystem.Repositories
{
    public class TrainerRepository : ITrainerRepository
    {
        private readonly GymDbContext _dbContext;

        public TrainerRepository(GymDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public IEnumerable<Trainer> GetAll()
        {
            return _dbContext.Trainers.ToList();
        }

        public Trainer GetById(int id)
        {
            return _dbContext.Trainers.Find(id);
        }

        public void Add(Trainer trainer)
        {
            _dbContext.Trainers.Add(trainer);
            _dbContext.SaveChanges();
        }

        public void Update(Trainer trainer)
        {
            _dbContext.Trainers.Update(trainer);
            _dbContext.SaveChanges();
        }

        public void Delete(Trainer trainer)
        {
            _dbContext.Trainers.Remove(trainer);
            _dbContext.SaveChanges();
        }

        public bool EmailExists(string email, int? excludeId = null)
        {
            return _dbContext.Trainers.Any(t => t.Email == email && t.Id != excludeId);
        }

        public bool PhoneExists(string phone, int? excludeId = null)
        {
            return _dbContext.Trainers.Any(t => t.Phone == phone && t.Id != excludeId);
        }

        public bool HasSessions(int id)
        {
            return _dbContext.TrainerSessions.Any(s => s.TrainerId == id);
        }
    }
}
