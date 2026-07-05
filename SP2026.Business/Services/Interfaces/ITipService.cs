using SP2026.Business.Models;

namespace SP2026.Business.Services.Interfaces
{
    public interface ITipService
    {
        Task<IEnumerable<TipModel>> GetAll();

        Task<TipModel> GetById(Guid id);

        Task Create(TipModel model);

        Task Update(Guid id, TipModel model);

        Task Delete(Guid id);

    }
}
