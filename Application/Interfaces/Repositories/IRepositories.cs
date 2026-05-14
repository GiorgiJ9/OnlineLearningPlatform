using System.Linq.Expressions;
using Domain.Base;
using Domain.Models;

namespace Application.Interfaces.Repositories;

// Generic Repository — ყველა entity-სთვის საბაზო
public interface IGenericRepository<T> where T : BaseEntity
{
    Task<T?> GetByIdAsync(Guid id);
    Task<IEnumerable<T>> GetAllAsync();
    Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate);
    Task<T?> FirstOrDefaultAsync(Expression<Func<T, bool>> predicate);
    Task<bool> AnyAsync(Expression<Func<T, bool>> predicate);
    Task<int> CountAsync(Expression<Func<T, bool>>? predicate = null);
    Task AddAsync(T entity);
    void Update(T entity);
    void Delete(T entity);
    Task SaveChangesAsync();
}

public interface IUserRepository : IGenericRepository<User>
{
    Task<User?> GetByEmailAsync(string email);
    Task<bool> EmailExistsAsync(string email);
}

public interface ICourseRepository : IGenericRepository<Course>
{
    Task<Course?> GetWithDetailsAsync(Guid id);
    Task<IEnumerable<Course>> GetPublishedAsync();
    Task<IEnumerable<Course>> GetByTeacherAsync(Guid teacherId);
}

public interface ILessonRepository : IGenericRepository<Lesson>
{
    Task<IEnumerable<Lesson>> GetByCourseAsync(Guid courseId);
    Task<int> GetNextOrderIndexAsync(Guid courseId);
}

public interface IAssignmentRepository : IGenericRepository<Assignment>
{
    Task<IEnumerable<Assignment>> GetByCourseAsync(Guid courseId);
}

public interface ISubmissionRepository : IGenericRepository<Submission>
{
    Task<Submission?> GetByStudentAndAssignmentAsync(Guid studentId, Guid assignmentId);
    Task<IEnumerable<Submission>> GetByAssignmentAsync(Guid assignmentId);
}

public interface IEnrollmentRepository : IGenericRepository<Enrollment>
{
    Task<bool> IsEnrolledAsync(Guid studentId, Guid courseId);
    Task<IEnumerable<Enrollment>> GetByStudentAsync(Guid studentId);
    Task<IEnumerable<Enrollment>> GetByCourseAsync(Guid courseId);
}
