
using GroupOneProject.Contracts;

namespace GroupOneProject.Domain;

public class ActivityBuilder : IActivityBuilder
{
    private Guid _activityId;
    private string _name;
    private string _description;
    private int _pointValue = 10;
    private DateTime? _startTime;
    private DateTime? _endTime;
    private string? _locationInVenue;
    private readonly List<IParticipationRule> _rules = new();

    public ActivityBuilder(Guid activityId, string name, string description)
    {
        if (activityId == Guid.Empty)
            throw new ArgumentException("An activity identifier is required.", nameof(activityId));

        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Activity name is empty", nameof(name));

        if (string.IsNullOrWhiteSpace(description))
            throw new ArgumentException("Activity description is empty", nameof(description));

        _activityId = activityId;
        _name = name;
        _description = description;
    }

    public IActivityBuilder SetPointValue(int pointValue)
    {
        if (pointValue <= 0)
            throw new ArgumentOutOfRangeException(nameof(pointValue));

        _pointValue = pointValue;
        return this;
    }

    public IActivityBuilder SetActivityTimes(DateTime startTime, DateTime endTime)
    {
        if (endTime <= startTime)
            throw new ArgumentOutOfRangeException(nameof(endTime));

        _startTime = startTime;
        _endTime = endTime;
        return this;
    }

    public IActivityBuilder SetLocationInVenue(string location)
    {
        if (string.IsNullOrWhiteSpace(location))
            throw new ArgumentException("Location given is empty", nameof(location));

        _locationInVenue = location;
        return this;
    }

    public IActivityBuilder AddRule(IParticipationRule rule)
    {
        ArgumentNullException.ThrowIfNull(rule);

        if (_rules.Any(existing => existing.Name == rule.Name))
            throw new InvalidOperationException(
                $"A rule named '{rule.Name}' has already been added.");

        _rules.Add(rule);
        return this;
    }
    
    public IActivityBuilder SetRules(List<IParticipationRule> rules)
    {
        ArgumentNullException.ThrowIfNull(rules);

        _rules.Clear();

        foreach (var rule in rules)
            AddRule(rule);

        return this;
    }

    public Activity Build()
    {
        return new Activity(
            _activityId,
            _name,
            _description,
            _pointValue,
            _startTime,
            _endTime,
            _locationInVenue,
            _rules);
    }
}
