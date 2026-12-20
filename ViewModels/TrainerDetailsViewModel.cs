namespace GymSystem.ViewModels
{
    public class TrainerDetailsViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Gender { get; set; }
        public string DateOfBirth { get; set; }
        public string Specialty { get; set; }
        public string HireDate { get; set; }
        public string Address { get; set; }

        public string Initials
        {
            get
            {
                var letters = Name.Split(' ', StringSplitOptions.RemoveEmptyEntries)
                                  .Take(2)
                                  .Select(word => word[0]);
                return string.Concat(letters).ToUpper();
            }
        }
    }
}
