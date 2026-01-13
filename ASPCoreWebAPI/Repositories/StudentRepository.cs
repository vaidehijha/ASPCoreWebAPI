using ASPCoreWebAPI.Dto;
using ASPCoreWebAPI.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ASPCoreWebAPI.Repositories
{
    public class StudentRepository : IStudentRepository
    {
        private readonly ApplicationDbContext _context;

        public StudentRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        // ============= COMMON: by Id (SYNC) =============
        public Students? GetById(int studentId)
        {
            return _context.Students
                .FirstOrDefault(s => s.Id == studentId && !s.IsDeleted);
        }

        // ============= STUDENT: by Owner (SYNC) =============
        public List<Students> GetByOwner(string ownerUserName)
        {
            return _context.Students
                .Where(s => !s.IsDeleted && s.OwnerUserName == ownerUserName)
                .ToList();
        }

        // ============= ADMIN: SYNC =============
        public List<Students> GetForAdmin(int adminId, int? studentId)
        {
            var query = _context.Students
                .Where(s => !s.IsDeleted)
                .AsQueryable();

            if (studentId.HasValue)
                query = query.Where(s => s.Id == studentId.Value);

            return query.ToList();
        }

        // ============= SUPERADMIN: SYNC =============
        public List<Students> GetForSuperAdmin(int? schoolId, int? studentId)
        {
            var query = _context.Students.AsQueryable();

            if (studentId.HasValue)
                query = query.Where(s => s.Id == studentId.Value);

            return query.ToList();
        }

        // ============= ADD (SYNC) =============
        public string AddStudent(StudentDto student, string? userId, string? role)
        {
            var createdBy = userId ?? "System";

            var entity = new Students
            {
                StudentName = student.StudentName,
                Class = student.Class,
                Age = student.Age,
                City = student.City,
                Email = student.Email,
                FatherName = student.FatherName,
                MotherName = student.MotherName,
                DOB = student.DOB,

                // login fields (NULL nahi rahenge)
                LoginUserName = student.Email,      // ya koi aur username logic
                LoginPassword = "password123",      // demo default password

                IsDeleted = false,
                CreatedOn = DateTime.UtcNow,
                CreatedBy = createdBy,
                UpdatedOn = null,
                UpdatedBy = null,
                OwnerUserName = createdBy
            };

            _context.Students.Add(entity);
            _context.SaveChanges();
            return "Student Added Successfully";
        }

        // ============= UPDATE (SYNC) =============
        public string UpdateStudent(StudentDtoUpdate student, string? userId, string? role)
        {
            var data = _context.Students.FirstOrDefault(x => x.Id == student.Id);

            if (data == null || data.IsDeleted)
            {
                return "Student not found";
            }

            data.StudentName = student.StudentName;
            data.Class = student.Class;
            data.Age = student.Age;
            data.City = student.City;
            data.Email = student.Email;
            data.FatherName = student.FatherName;
            data.MotherName = student.MotherName;
            data.DOB = student.DOB;

            data.UpdatedOn = DateTime.UtcNow;
            data.UpdatedBy = userId ?? "System";

            _context.Students.Update(data);
            _context.SaveChanges();
            return "Student Updated Successfully";
        }

        // ============= DELETE (SYNC) =============
        public string DeleteStudent(int studentId, string? userId, string? role)
        {
            var data = _context.Students.FirstOrDefault(x => x.Id == studentId);

            if (data == null || data.IsDeleted)
            {
                return "Student not found";
            }

            data.IsDeleted = true;
            data.UpdatedOn = DateTime.UtcNow;
            data.UpdatedBy = userId ?? "System";

            _context.Students.Update(data);
            _context.SaveChanges();
            return "Student Deleted Successfully";
        }

        // ============= ASYNC VERSIONS =============

        public async Task<Students?> GetByIdAsync(int studentId)
        {
            return await _context.Students
                .FirstOrDefaultAsync(s => s.Id == studentId && !s.IsDeleted);
        }

        public async Task<List<Students>> GetByOwnerAsync(string ownerUserName)
        {
            return await _context.Students
                .Where(s => !s.IsDeleted && s.OwnerUserName == ownerUserName)
                .ToListAsync();
        }

        public async Task<List<Students>> GetForAdminAsync(int adminId, int? studentId)
        {
            var query = _context.Students
                .Where(s => !s.IsDeleted)
                .AsQueryable();

            if (studentId.HasValue)
                query = query.Where(s => s.Id == studentId.Value);

            return await query.ToListAsync();
        }

        public async Task<List<Students>> GetForSuperAdminAsync(int? schoolId, int? studentId)
        {
            var query = _context.Students.AsQueryable();

            if (studentId.HasValue)
                query = query.Where(s => s.Id == studentId.Value);

            return await query.ToListAsync();
        }

        public async Task<string> AddStudentAsync(StudentDto student, string? userId, string? role)
        {
            var createdBy = userId ?? "System";

            var entity = new Students
            {
                StudentName = student.StudentName,
                Class = student.Class,
                Age = student.Age,
                City = student.City,
                Email = student.Email,
                FatherName = student.FatherName,
                MotherName = student.MotherName,
                DOB = student.DOB,

                LoginUserName = student.Email,
                LoginPassword = "password123",

                IsDeleted = false,
                CreatedOn = DateTime.UtcNow,
                CreatedBy = createdBy,
                UpdatedOn = null,
                UpdatedBy = null,
                OwnerUserName = createdBy
            };

            await _context.Students.AddAsync(entity);
            await _context.SaveChangesAsync();
            return "Student Added Successfully";
        }

        public async Task<string> UpdateStudentAsync(StudentDtoUpdate student, string? userId, string? role)
        {
            var data = await _context.Students.FirstOrDefaultAsync(x => x.Id == student.Id);

            if (data == null || data.IsDeleted)
            {
                return "Student not found";
            }

            data.StudentName = student.StudentName;
            data.Class = student.Class;
            data.Age = student.Age;
            data.City = student.City;
            data.Email = student.Email;
            data.FatherName = student.FatherName;
            data.MotherName = student.MotherName;
            data.DOB = student.DOB;

            data.UpdatedOn = DateTime.UtcNow;
            data.UpdatedBy = userId ?? "System";

            _context.Students.Update(data);
            await _context.SaveChangesAsync();
            return "Student Updated Successfully";
        }

        public async Task<string> DeleteStudentAsync(int studentId, string? userId, string? role)
        {
            var data = await _context.Students.FirstOrDefaultAsync(x => x.Id == studentId);

            if (data == null || data.IsDeleted)
            {
                return "Student not found";
            }

            data.IsDeleted = true;
            data.UpdatedOn = DateTime.UtcNow;
            data.UpdatedBy = userId ?? "System";

            _context.Students.Update(data);
            await _context.SaveChangesAsync();
            return "Student Deleted Successfully";
        }
    }
}
