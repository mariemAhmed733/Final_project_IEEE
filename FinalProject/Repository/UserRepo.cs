using FinalProject.Interfaces;
using FinalProject.Model;
namespace FinalProject.Repository
{
    public class UserRepo: ImplememtationRepo<User>, IUserRepo
    {
        private readonly SystemContext context;
        public UserRepo(SystemContext context) : base(context)
        {
            this.context = context;
        }
        public User GetByEmail(string email)
        {
            return context.Users.FirstOrDefault(u => u.Email == email);
        }

    }
}
