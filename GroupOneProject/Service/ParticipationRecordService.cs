using GroupOneProject.Contracts;
using GroupOneProject.Domain;

namespace GroupOneProject.Service;

/// <summary>
/// Stores participation records in memory and calculates totals from managed records.
/// </summary>
public class ParticipationRecordService : IParticipationRecordService, IStudentDashboardService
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

    /// <inheritdoc />
    public void DisplayDashboard(int studentId)
    {
        if (studentId <= 0)
        {
            throw new ArgumentException("A student identifier must be positive.", nameof(studentId));
        }
        
        Console.WriteLine(" Student Dashboard:");
        Console.WriteLine(" Total points accumulated: " + GetTotalPointsForStudent(studentId));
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