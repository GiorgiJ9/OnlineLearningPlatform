namespace Domain.Enums;

public enum UserRole
{
    Admin,
    Teacher,
    Student
}

public enum CourseStatus
{
    Draft,
    Published,
    Archived
}

public enum SubmissionStatus
{
    Pending,
    Submitted,
    Late,
    Graded
}
