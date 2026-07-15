using SP2026.Business.Models;

namespace SP2026.Business.Services.Interfaces;

public interface IUserService
{
    Task<IEnumerable<UserModel>> GetAll();

    Task<UserModel> GetById(Guid id);

    Task Create(UserCreateModel model);

    Task Update(Guid id, UserCreateModel model);

    Task Delete(Guid id);
}
