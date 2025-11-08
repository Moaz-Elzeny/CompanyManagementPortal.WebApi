using CompanyManagementPortal.Interfaces;

namespace CompanyManagementPortal.Infrastructure
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly IAppDbContext _context;
        public IUserRepository Users { get; }

        public UnitOfWork(IAppDbContext context, IUserRepository users)
        {
            _context = context;
            Users = users;
        }

        public async Task<int> CompleteAsync() => await _context.SaveChangesAsync();

        public void Dispose()
        {
            // _context does not implement IDisposable, so do not call Dispose on it.
            GC.SuppressFinalize(this);
        }
    }
}
