using GroupOneProject.Domain;

namespace GroupOneProject.Contracts;

/// <summary>
/// Displays student dashboard information
/// </summary>
interface IStudentDashboardService
{
    /// <summary>
    /// Builds and displays the dashboard for a student.
    /// </summary>
    /// <param name="studentId">
    /// The student identifier. Must not be null, empty, or whitespace.
    /// </param>
    /// <remarks>
    /// Preconditions:
    /// - studentId must not be null, empty, or whitespace.
    ///
    /// Postconditions:
    /// - The student dashboard is displayed correctly
    /// - This operation does not modify activity records.
    ///
    /// Expected failures:
    /// - ArgumentException when studentId is null, empty, or whitespace.
    /// - StudentNotFoundException when the student does not exist.
    /// </remarks>
    /// <exception cref="ArgumentException">
    /// Thrown when studentId is null, empty, or whitespace.
    /// </exception>
    /// <exception cref="KeyNotFoundException">
    /// Thrown when the requested student cannot be found.
    /// </exception>
    void DisplayDashboard(int studentId);
}