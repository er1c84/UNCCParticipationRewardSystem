using GroupOneProject.Domain;

namespace GroupOneProject.Contracts;

/// <summary>
/// Displays student dashboard information
/// </summary>
public interface IStudentDashboardService
{
    /// <summary>
    /// Builds and displays the dashboard for a student.
    /// </summary>
    /// <param name="studentId">
    /// The student identifier. must be > 0.
    /// </param>
    /// <remarks>
    /// Preconditions:
    /// - studentId must be > 0.
    ///
    /// Postconditions:
    /// - The student dashboard is displayed correctly
    /// - This operation does not modify activity records.
    ///
    /// Expected failures:
    /// - ArgumentException when studentId is less than 0.
    /// - StudentNotFoundException when the student does not exist.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// Thrown when studentId is less than 0.
    /// </exception>
    void DisplayDashboard(int studentId);

    int GetTotalActivitiesCompletedForStudent(int studentId);
    int GetTotalEventsParticipatedForStudent(int studentId);
}
