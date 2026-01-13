using System.Collections.Generic;
using System.Threading.Tasks;
using ASPCoreWebAPI.Dto;
using ASPCoreWebAPI.Models;

namespace ASPCoreWebAPI.Repositories
{
    public interface IStudentRepository
    {
        // ===== SYNC methods (existing project) =====

        // COMMON
        Students? GetById(int studentId);

        // STUDENT (username se bhi chahiye to)
        List<Students> GetByOwner(string ownerUserName);

        // ADMIN
        List<Students> GetForAdmin(int adminId, int? studentId);

        // SUPERADMIN
        List<Students> GetForSuperAdmin(int? schoolId, int? studentId);

        // CRUD with caller info (Id + role)
        string AddStudent(StudentDto student, string? userId, string? role);
        string UpdateStudent(StudentDtoUpdate student, string? userId, string? role);
        string DeleteStudent(int studentId, string? userId, string? role);


        // ===== ASYNC versions =====

        Task<Students?> GetByIdAsync(int studentId);
        Task<List<Students>> GetByOwnerAsync(string ownerUserName);
        Task<List<Students>> GetForAdminAsync(int adminId, int? studentId);
        Task<List<Students>> GetForSuperAdminAsync(int? schoolId, int? studentId);

        Task<string> AddStudentAsync(StudentDto student, string? userId, string? role);
        Task<string> UpdateStudentAsync(StudentDtoUpdate student, string? userId, string? role);
        Task<string> DeleteStudentAsync(int studentId, string? userId, string? role);
    }
}
