namespace CompanyManagementPortal.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        IUserRepository Users { get; }
        IUserRepository Employees { get; }
        IUserRepository Departments { get; }
        IUserRepository Salaries { get; }
        IUserRepository LeaveRequests { get; }
        Task<int> CompleteAsync();
    }
}
