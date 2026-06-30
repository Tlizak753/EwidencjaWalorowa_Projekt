using System;
using Projekt_APP.Models;

namespace Projekt_APP.Repositories
{
    public interface IUnitOfWork : IDisposable
    {
        IRepository<Waluta> Waluty { get; }
        IRepository<Gielda> Gieldy { get; }
        IRepository<Walor> Walory { get; }
        IRepository<Notowanie> Notowania { get; }
        IRepository<Portfel> Portfele { get; }
        IRepository<Pracownik> Pracownicy { get; }

        void Complete();
    }
}