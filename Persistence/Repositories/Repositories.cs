using Application.Interfaces.Repositories;
using Domain.Enums;
using Domain.Models;
using Microsoft.EntityFrameworkCore;
using Persistence.Data;

namespace Persistence.Repositories;

public class UserRepository : GenericRepository<User>, IUserRepository
{
    public UserRepository(AppDbContext db) : base(db) { }

    public async Task<User?> GetByEmailAsync(string email)
        => await _set.FirstOrDefaultAsync(u => u.Email == email);

    public async Task<bool> EmailExistsAsync(string email)
        => await _set.AnyAsync(u => u.Email == email);
}

public class CourseRepository : GenericRepository<Course>, ICourseRepository
{
    public CourseRepository(AppDbContext db) : base(db) { }

    public async Task<Course?> GetWithDetailsAsync(Guid id)
        => await _set
            .Include(c => c.Teacher)
            .Include(c => c.Lessons)
            .Include(c => c.Assignments)
            .Include(c => c.Enrollments)
            .FirstOrDefaultAsync(c => c.Id == id);

    public async Task<IEnumerable<Course>> GetPublishedAsync()
        => await _set
            .AsNoTracking()
            .Include(c => c.Teacher)
            .Include(c => c.Enrollments)
            .Where(c => c.Status == CourseStatus.Published)
            .ToListAsync();

    public async Task<IEnumerable<Course>> GetByTeacherAsync(Guid teacherId)
        => await _set
            .AsNoTracking()
            .Include(c => c.Teacher)
            .Include(c => c.Enrollments)
            .Where(c => c.TeacherId == teacherId)
            .ToListAsync();
}

public class LessonRepository : GenericRepository<Lesson>, ILessonRepository
{
    public LessonRepository(AppDbContext db) : base(db) { }

    public async Task<IEnumerable<Lesson>> GetByCourseAsync(Guid courseId)
        => await _set
            .AsNoTracking()
            .Where(l => l.CourseId == courseId)
            .OrderBy(l => l.OrderIndex)
            .ToListAsync();

    public async Task<int> GetNextOrderIndexAsync(Guid courseId)
    {
        var max = await _set
            .Where(l => l.CourseId == courseId)
            .MaxAsync(l => (int?)l.OrderIndex);
        return (max ?? 0) + 1;
    }
}

public class AssignmentRepository : GenericRepository<Assignment>, IAssignmentRepository
{
    public AssignmentRepository(AppDbContext db) : base(db) { }

    public async Task<IEnumerable<Assignment>> GetByCourseAsync(Guid courseId)
        => await _set
            .AsNoTracking()
            .Include(a => a.Submissions)
            .Where(a => a.CourseId == courseId)
            .ToListAsync();
}

public class SubmissionRepository : GenericRepository<Submission>, ISubmissionRepository
{
    public SubmissionRepository(AppDbContext db) : base(db) { }

    public async Task<Submission?> GetByStudentAndAssignmentAsync(Guid studentId, Guid assignmentId)
        => await _set.FirstOrDefaultAsync(s => s.StudentId == studentId && s.AssignmentId == assignmentId);

    public async Task<IEnumerable<Submission>> GetByAssignmentAsync(Guid assignmentId)
        => await _set
            .AsNoTracking()
            .Include(s => s.Student)
            .Where(s => s.AssignmentId == assignmentId)
            .ToListAsync();
}

public class EnrollmentRepository : GenericRepository<Enrollment>, IEnrollmentRepository
{
    public EnrollmentRepository(AppDbContext db) : base(db) { }

    public async Task<bool> IsEnrolledAsync(Guid studentId, Guid courseId)
        => await _set.AnyAsync(e => e.StudentId == studentId && e.CourseId == courseId);

    public async Task<IEnumerable<Enrollment>> GetByStudentAsync(Guid studentId)
        => await _set
            .AsNoTracking()
            .Include(e => e.Course)
            .Where(e => e.StudentId == studentId)
            .ToListAsync();

    public async Task<IEnumerable<Enrollment>> GetByCourseAsync(Guid courseId)
        => await _set
            .AsNoTracking()
            .Include(e => e.Student)
            .Where(e => e.CourseId == courseId)
            .ToListAsync();
}
