using System;

public abstract class Activity
{
    private DateTime _date;
    private double _minutes;

    public Activity(DateTime date, double minutes)
    {
        if (minutes <= 0)
        {
            throw new ArgumentException("Duration must be greater than zero.");
        }

        _date = date;
        _minutes = minutes;
    }

    public double GetMinutes()
    {
        return _minutes;
    }

    public abstract double GetDistance();

    public abstract double GetSpeed();

    public abstract double GetPace();

    public string GetSummary()
    {
        return $"{_date:dd MMM yyyy} {GetType().Name} ({_minutes:0.##} min)"
            + $" - Distance: {GetDistance():F2} km,"
            + $" Speed: {GetSpeed():F2} kph,"
            + $" Pace: {GetPace():F2} min per km";
    }
}