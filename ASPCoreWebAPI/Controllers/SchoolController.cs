using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using ASPCoreWebAPI.Dto;
using ASPCoreWebAPI.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ASPCoreWebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SchoolController : ControllerBase
    {
        private readonly IUnitOfWork _uow;

        public SchoolController(IUnitOfWork uow)
        {
            _uow = uow;
        }

        // Helper: current userId claim se
        private int? GetCurrentUserId()
        {
            var idStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (int.TryParse(idStr, out var id))
                return id;
            return null;
        }

        // =============== STUDENT: sirf apna data (SYNC) ===============
        [HttpGet("GetMyStudent")]
        [Authorize(Roles = "Student")]
        public IActionResult GetMyStudent()
        {
            var currentUserId = GetCurrentUserId();
            if (currentUserId == null)
                return Unauthorized();

            var student = _uow.Students.GetById(currentUserId.Value);
            if (student == null)
                return NotFound();

            return Ok(student);
        }

        // =============== STUDENT: sirf apna data (ASYNC) ===============
        [HttpGet("GetMyStudentAsync")]
        [Authorize(Roles = "Student")]
        public async Task<IActionResult> GetMyStudentAsync()
        {
            var currentUserId = GetCurrentUserId();
            if (currentUserId == null)
                return Unauthorized();

            var student = await _uow.Students.GetByIdAsync(currentUserId.Value);
            if (student == null)
                return NotFound();

            return Ok(student);
        }

        // Extra: id parameter ke saath check (SYNC)
        [HttpGet("GetMyStudentById/{studentId}")]
        [Authorize(Roles = "Student")]
        public IActionResult GetMyStudentById(int studentId)
        {
            var currentUserId = GetCurrentUserId();
            if (currentUserId == null)
                return Unauthorized();

            if (currentUserId.Value != studentId)
                return BadRequest("You can only access your own data.");

            var student = _uow.Students.GetById(studentId);
            if (student == null)
                return NotFound();

            return Ok(student);
        }

        // =============== ADMIN: SYNC ===============
        // Admin sab students dekh sakta; studentId diya to sirf wahi milega
        [HttpGet("GetStudentsForAdmin")]
        [Authorize(Roles = "Admin")]
        public IActionResult GetStudentsForAdmin(int? studentId)
        {
            var adminId = GetCurrentUserId();
            if (adminId == null)
                return Unauthorized();

            var students = _uow.Students.GetForAdmin(adminId.Value, studentId);

            if (students == null || !students.Any())
                return NotFound();

            return Ok(students);
        }

        // =============== ADMIN: ASYNC ===============
        [HttpGet("GetStudentsForAdminAsync")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetStudentsForAdminAsync(int? studentId)
        {
            var adminId = GetCurrentUserId();
            if (adminId == null)
                return Unauthorized();

            var students = await _uow.Students.GetForAdminAsync(adminId.Value, studentId);

            if (students == null || !students.Any())
                return NotFound();

            return Ok(students);
        }

        // =============== SUPERADMIN: SYNC ===============
        // SuperAdmin bhi sab students dekh sakta; schoolId future use ke लिए, studentId se filter optional
        [HttpGet("GetStudentsForSuperAdmin")]
        [Authorize(Roles = "SuperAdmin")]
        public IActionResult GetStudentsForSuperAdmin(int? schoolId, int? studentId)
        {
            var students = _uow.Students.GetForSuperAdmin(schoolId, studentId);

            if (students == null || !students.Any())
                return NotFound();

            return Ok(students);
        }

        // =============== SUPERADMIN: ASYNC ===============
        [HttpGet("GetStudentsForSuperAdminAsync")]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> GetStudentsForSuperAdminAsync(int? schoolId, int? studentId)
        {
            var students = await _uow.Students.GetForSuperAdminAsync(schoolId, studentId);

            if (students == null || !students.Any())
                return NotFound();

            return Ok(students);
        }

        // =============== ADD (SYNC) ===============
        [HttpPost("AddStudent")]
        [Authorize]
        public IActionResult AddStudent([FromBody] StudentDto student)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var role = User.FindFirst(ClaimTypes.Role)?.Value;

            var result = _uow.Students.AddStudent(student, userIdStr, role);
            return Ok(result);
        }

        // =============== ADD (ASYNC) ===============
        [HttpPost("AddStudentAsync")]
        [Authorize]
        public async Task<IActionResult> AddStudentAsync([FromBody] StudentDto student)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var role = User.FindFirst(ClaimTypes.Role)?.Value;

            var result = await _uow.Students.AddStudentAsync(student, userIdStr, role);
            return Ok(result);
        }

        // =============== UPDATE (SYNC) ===============
        [HttpPut("UpdateStudent")]
        [Authorize]
        public IActionResult UpdateStudent([FromBody] StudentDtoUpdate student)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var role = User.FindFirst(ClaimTypes.Role)?.Value;

            var result = _uow.Students.UpdateStudent(student, userIdStr, role);
            return Ok(result);
        }

        // =============== UPDATE (ASYNC) ===============
        [HttpPut("UpdateStudentAsync")]
        [Authorize]
        public async Task<IActionResult> UpdateStudentAsync([FromBody] StudentDtoUpdate student)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var role = User.FindFirst(ClaimTypes.Role)?.Value;

            var result = await _uow.Students.UpdateStudentAsync(student, userIdStr, role);
            return Ok(result);
        }

        // =============== DELETE (SYNC) ===============
        [HttpDelete("DeleteStudent/{studentId}")]
        [Authorize]
        public IActionResult DeleteStudent(int studentId)
        {
            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var role = User.FindFirst(ClaimTypes.Role)?.Value;

            var result = _uow.Students.DeleteStudent(studentId, userIdStr, role);
            return Ok(result);
        }

        // =============== DELETE (ASYNC) ===============
        [HttpDelete("DeleteStudentAsync/{studentId}")]
        [Authorize]
        public async Task<IActionResult> DeleteStudentAsync(int studentId)
        {
            var userIdStr = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var role = User.FindFirst(ClaimTypes.Role)?.Value;

            var result = await _uow.Students.DeleteStudentAsync(studentId, userIdStr, role);
            return Ok(result);
        }
    }
}
