public abstract class Goal
{
    private string _shortName;
    private string _description;
    private int _points;

    public Goal(string shortName, string description, int points)
    {
        _shortName = shortName;
        _description = description;
        _points = points;
    }

    public string GetShortName()
    {
        return _shortName;
    }

    public int GetPoints()
    {
        return _points;
    }
    public string GetDescription()
    {
        return _description;
    }
    public virtual string GetDetailsString()
    {
        string status = IsComplete() ? "X" : " ";

        return $"[{status}] {_shortName} ({_description})";
    }

    public abstract bool IsComplete();

    public abstract string GetStringRepresentation();
    public abstract int RecordEvent();
}