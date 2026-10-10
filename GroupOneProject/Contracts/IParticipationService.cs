using GroupOneProject.Domain;

namespace GroupOneProject.Contracts;

/// <summary>
/// Defines in-memory CRUD operations for participation records.
/// </summary>
public interface IParticipationRecordService
{
    /// <summary>
    /// Adds one participation record while preserving id uniqueness.
    /// </summary>
    /// <param name="record">The valid record to add.</param>
    /// <exception cref="ArgumentNullException">Thrown when the record is null.</exception>
    /// <exception cref="InvalidOperationException">
    /// Thrown when the id already exist within the repository.</exception>
    void Add(ParticipationRecord record);

    /// <summary>
    /// Retrieves one record by the id.
    /// </summary>
    /// <param name="id">The id to locate.</param>
    /// <returns>The matching participation record.</returns>
    /// <exception cref="KeyNotFoundException">
    /// Thrown when the given id doesn't exist.
    /// </exception>
    ParticipationRecord GetById(Guid id);

    /// <summary>
    /// Gets a copy of all managed participation records.
    /// </summary>
    /// <returns>A new list containing the managed records.</returns>
    IReadOnlyList<ParticipationRecord> GetAll();
    
    /// <summary>
    /// Gets a copy of the managed participation records that match the given student id.
    /// </summary>
    /// <returns>A new list containing the records of the given student.</returns>
    /// <exception cref="KeyNotFoundException">
    /// Thrown when the given student id is not in a stored record.
    /// </exception>
    IReadOnlyList<ParticipationRecord> GetAllStudentRecords(int studentId);

    /// <summary>
    /// Calculates the current total represented by a student's managed records.
    /// </summary>
    /// <param name="studentId">The student id used to select records.</param>
    /// <returns>The sum of the point values currently reported by matching records.</returns>
    /// <exception cref="ArgumentException">
    /// Thrown when the student id is empty.
    /// </exception>
    int GetTotalPointsForStudent(int studentId);

    /// <summary>
    /// Removes one managed participation record.
    /// </summary>
    /// <param name="id">The id of the record to remove.</param>
    /// <exception cref="KeyNotFoundException">
    /// Thrown when the id is not managed.
    /// </exception>
    void Delete(Guid id);
}