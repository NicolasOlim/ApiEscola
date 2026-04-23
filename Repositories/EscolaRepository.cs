using ApiEscola.Repositories.Interfaces;
using ApiEscola.Models;
using ApiEscola.Data;
using Microsoft.EntityFrameworkCore;

namespace ApiEscola.Repositories
{
    public class EscolaRepository: IEscolaRepository
    {
        private readonly AppDbContext _context;

        public EscolaRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Escola>>GetAll()
                => await _context.Salas.ToListAsync();

        public async Task<Escola> GetById(int id)
            => await _context.Salas.FindAsync(id);

        public async Task Add(Escola sala)
        {
            _context.Salas.Add(sala);
            await _context.SaveChangesAsync();
        }

        public async Task Update(Escola sala)
        {
           var existingSala = await _context.Salas.FindAsync(sala.Id);

            if(existingSala != null)
            { 
                _context.Entry(existingSala).CurrentValues.SetValues(sala);
                
                await _context.SaveChangesAsync();

            }else
            {
                throw new KeyNotFoundException($"Sala com ID {sala.Id} não encontrada.");
            }

        }

        public async Task Delete(int id)
        {
            var sala = await _context.Salas.FindAsync(id);
            if (sala == null)
            {
                
                throw new KeyNotFoundException($"Sala com ID {id} não encontrada.");
            }

            _context.Salas.Remove(sala);
            await _context.SaveChangesAsync();
        }

    }
}
