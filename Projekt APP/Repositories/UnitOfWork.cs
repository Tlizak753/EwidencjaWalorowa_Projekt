using Projekt_APP.Data;
using Projekt_APP.Models;

namespace Projekt_APP.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _context;

        public UnitOfWork(AppDbContext context)
        {
            _context = context;
            Waluty = new GenericRepository<Waluta>(_context);
            Gieldy = new GenericRepository<Gielda>(_context);
            Walory = new GenericRepository<Walor>(_context);
            Notowania = new GenericRepository<Notowanie>(_context);
            Portfele = new GenericRepository<Portfel>(_context);
            Pracownicy = new GenericRepository<Pracownik>(_context);
        }

        public IRepository<Waluta> Waluty { get; private set; }
        public IRepository<Gielda> Gieldy { get; private set; }
        public IRepository<Walor> Walory { get; private set; }
        public IRepository<Notowanie> Notowania { get; private set; }
        public IRepository<Portfel> Portfele { get; private set; }
        public IRepository<Pracownik> Pracownicy { get; private set; }

        public void Complete() => _context.SaveChanges();

        public void Dispose() => _context.Dispose();
    }
}