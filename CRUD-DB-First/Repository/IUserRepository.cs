using CRUD_DB_First.Models;

namespace CRUD_DB_First.Repository {
    public interface IUserRepository {
        Users? GetUserById(int userId);
        Users AddUser(Users user);
    }
}
