using AutoMapper;
using GymSystem.Models;
using GymSystem.Repositories;
using GymSystem.ViewModels;

namespace GymSystem.Services
{
    public class TrainerService : ITrainerService
    {
        private readonly ITrainerRepository _repository;
        private readonly IMapper _mapper;

        public TrainerService(ITrainerRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public IEnumerable<TrainerViewModel> GetAll()
        {
            var trainers = _repository.GetAll();
            return _mapper.Map<IEnumerable<TrainerViewModel>>(trainers);
        }

        public TrainerViewModel GetById(int id)
        {
            var trainer = _repository.GetById(id);
            if (trainer is null) return null;
            return _mapper.Map<TrainerViewModel>(trainer);
        }

        public TrainerDetailsViewModel GetDetails(int id)
        {
            var trainer = _repository.GetById(id);
            if (trainer is null) return null;
            return _mapper.Map<TrainerDetailsViewModel>(trainer);
        }

        public UpdateTrainerViewModel GetForEdit(int id)
        {
            var trainer = _repository.GetById(id);
            if (trainer is null) return null;
            return _mapper.Map<UpdateTrainerViewModel>(trainer);
        }

        public bool Create(CreateTrainerViewModel model)
        {
            if (_repository.EmailExists(model.Email) || _repository.PhoneExists(model.Phone))
                return false;

            var trainer = _mapper.Map<Trainer>(model);
            _repository.Add(trainer);
            return true;
        }

        public bool Update(int id, UpdateTrainerViewModel model)
        {
            var trainer = _repository.GetById(id);
            if (trainer is null) return false;

            if (_repository.EmailExists(model.Email, id) || _repository.PhoneExists(model.Phone, id))
                return false;

            _mapper.Map(model, trainer);
            _repository.Update(trainer);
            return true;
        }

        public bool Delete(int id)
        {
            var trainer = _repository.GetById(id);
            if (trainer is null) return false;

            if (_repository.HasSessions(id)) return false;

            _repository.Delete(trainer);
            return true;
        }
    }
}
