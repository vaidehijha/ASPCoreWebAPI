using System;
using System.Threading.Tasks;

namespace ASPCoreWebAPI.Repositories
{
    public interface IUnitOfWork : IDisposable
    {
        IStudentRepository Students { get; }

        Task<int> CompleteAsync();
    }
}
