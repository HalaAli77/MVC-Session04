using GymSystem.ViewModels;

namespace GymSystem.Services
{
    public interface ITrainerService
    {
        IEnumerable<TrainerViewModel> GetAll();
        TrainerViewModel GetById(int id);
        TrainerDetailsViewModel GetDetails(int id);
        UpdateTrainerViewModel GetForEdit(int id);
        bool Create(CreateTrainerViewModel model);
        bool Update(int id, UpdateTrainerViewModel model);
        bool Delete(int id);
    }
}
