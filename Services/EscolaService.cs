using ApiEscola.Models;
using ApiEscola.Repositories.Interfaces;

namespace ApiEscola.Services
{
    public class EscolaService
    {

        public readonly IEscolaRepository _repository;

        public EscolaService(IEscolaRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<Models.Escola>> GetAll()
            => await _repository.GetAll();

        public async Task<Models.Escola> GetById(int id)
            => await _repository.GetById(id);

        public async Task Add(Escola sala)
            => await _repository.Add(sala);

        public async Task Update(Escola sala)
            => await _repository.Update(sala);
        public async Task Delete(int id)
            => await _repository.Delete(id);

    }
}
