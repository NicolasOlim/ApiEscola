using ApiEscola.Models;
namespace ApiEscola.Repositories.Interfaces
{
    public interface IEscolaRepository
    {
        Task<List<Escola>> GetAll();
        Task<Escola> GetById(int id);
        Task Add(Escola sala);
        Task Update(Escola sala);
        Task Delete(int id);
    }
    
}
