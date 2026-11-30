
using GroupOneProject.Contracts;
using GroupOneProject.Domain;

namespace GroupOneProject.Service;

/// <summary>
/// Stores participation records in memory and calculates totals from managed records.
/// </summary>
public class ParticipationRecordService : IParticipationService, IStudentDashboardService
{
    private readonly List<ParticipationRecord> _records = new();

    /// <inheritdoc />
    public void Add(ParticipationRecord record)
    {
        ArgumentNullException.ThrowIfNull(record);

        if (_records.Any(existing => existing.Id == record.Id))
        {
            throw new InvalidOperationException($"Participation record {record.Id} is already managed.");
        }

        _records.Add(record);
    }

    /// <inheritdoc />
    public ParticipationRecord GetById(Guid id)
    {
        return _records.Find(record => record.Id == id)
               ?? throw new KeyNotFoundException($"Participation record {id} was not found.");
    }

    /// <inheritdoc />
    public IReadOnlyList<ParticipationRecord> GetAll()
    {
        return _records.AsReadOnly();
    }

    /// <inheritdoc />
    public IReadOnlyList<ParticipationRecord> GetAllStudentRecords(int studentId)
    {
        List<ParticipationRecord> records = new List<ParticipationRecord>();

        foreach (ParticipationRecord record in _records)
        {
            if (record.Student.StudentId == studentId)
            {
                records.Add(record);
            }
        }

        if (records.Count == 0)
        {
            throw new KeyNotFoundException($"No records with student id {studentId} found.");
        }

        return records.AsReadOnly();
    }

    /// <inheritdoc />
    public int GetTotalPointsForStudent(int studentId)
    {
        if (studentId <= 0)
        {
            throw new ArgumentException("A student identifier is required.", nameof(studentId));
        }

        int total = 0;

        foreach (ParticipationRecord record in _records)
        {
            if (record.Student.StudentId == studentId)
            {
                total += record.AwardedPoints;
            }
        }

        return total;
    }

    /// <inheritdoc />
    public void Delete(Guid id)
    {
        ParticipationRecord record = GetById(id);
        _records.Remove(record);
    }

    // NEW: Counts the total number of completed activities for a student.
    /// <summary>
    /// Returns the total number of activity participation records for a student.
    /// </summary>
    /// <param name="studentId">The ID of the student.</param>
    /// <returns>The total number of completed activities.</returns>
    public int GetTotalActivitiesCompletedForStudent(int studentId)
    {
        if (studentId <= 0)
        {
            throw new ArgumentException(
                "A student identifier must be positive.",
                nameof(studentId));
        }

        int total = 0;

        foreach (ParticipationRecord record in _records)
        {
            if (record.Student.StudentId == studentId)
            {
                total++;
            }
        }

        return total;
    }

    // NEW: Counts the number of unique events a student participated in.
    /// <summary>
    /// Returns the total number of distinct events a student participated in.
    /// </summary>
    /// <param name="studentId">The ID of the student.</param>
    /// <returns>The total number of events participated in.</returns>
    public int GetTotalEventsParticipatedForStudent(int studentId)
    {
        if (studentId <= 0)
        {
            throw new ArgumentException(
                "A student identifier must be positive.",
                nameof(studentId));
        }

        HashSet<Guid> eventIds = new();

        foreach (ParticipationRecord record in _records)
        {
            if (record.Student.StudentId == studentId &&
                record.EventId.HasValue)
            {
                eventIds.Add(record.EventId.Value);
            }
        }

        return eventIds.Count;
    }

    /// <inheritdoc />
    public void DisplayDashboard(int studentId)
    {
        if (studentId <= 0)
        {
            throw new ArgumentException(
                "A student identifier must be positive.",
                nameof(studentId));
        }

        Console.WriteLine(" Student Dashboard:");

        Console.WriteLine(
            " Total points accumulated: " +
            GetTotalPointsForStudent(studentId));

        // NEW: Display the total number of completed activities.
        Console.WriteLine(
            " Total activities completed: " +
            GetTotalActivitiesCompletedForStudent(studentId));

        // NEW: Display the total number of events participated in.
        Console.WriteLine(
            " Total events participated in: " +
            GetTotalEventsParticipatedForStudent(studentId));

        Console.WriteLine(" Activity History: ");

        //Must display something regardless of present activity history
        try
        {
            foreach (ParticipationRecord record in GetAllStudentRecords(studentId))
            {
                Console.WriteLine(record.ToString());
            }
        }
        catch (KeyNotFoundException)
        {
            Console.WriteLine("Student has no activity history.");
        }
    }
}
