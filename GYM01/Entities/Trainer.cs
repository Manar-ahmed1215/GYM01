using GYM01.Entities.Enums;

namespace GYM01.Entities
{
    public class Trainer : GymUser
    {
        public DateTime HireDate { get; set; }
        public Specialties Specialty { get; set; }
        public ICollection<Session> Session { get; set; } = null!;
    }
}
