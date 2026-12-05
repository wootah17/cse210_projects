public abstract class Goal
{
    public string _shortName;
    public string _description;
    public string _points;

    public Goal(string shortName, string description, string points)
    {
        _shortName = shortName;
        _description = description;
        _points = points;
    }

    public abstract void RecordEvent();

    public abstract bool IsComplete();

    public virtual string GetDetailsString()
    {
        string status = IsComplete() ? "[X]" : "[ ]";
        return $"{_shortName}: {_description} ({_points} points)";
    }

    public abstract string GetStringRepresentation();

    


}