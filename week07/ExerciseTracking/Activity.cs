public abstract class Activity
{
    private DateTime _time;
    private int _minutes;

    public Activity(DateTime time, int minutes)
    {
        _time = time;
        _minutes = minutes;
    }


public string GetDate()
{
    return _time.ToString("dd MMM yyyy");
}

public int GetMinutes()
{
    return _minutes;
}

public abstract double GetDistance();

public abstract double GetSpeed();

public abstract double GetPace();

public string GetSummary()
{
    string date = GetDate();
    int minutes = GetMinutes();
    double distance = GetDistance();
    double speed = GetSpeed();
    double pace = GetPace();

    string summary = $"{date} {GetType().Name} ({minutes} min) - ";
    summary += $"Distance: {distance:F2} km, ";
    summary += $"Speed: {speed:F2} km/h, ";
    summary += $"Pace: {pace:F2} min/km";

    return summary;
}

}