public class CheckListGoal : Goal
{
    public int _amountCompleted;
    public int _target;
    public int _bonus;

    public CheckListGoal(string shortName, string description, string points, int target, int bonus)
        : base ( shortName, description, points)
    {
        _amountCompleted = 0;
        _target = target;
        _bonus = bonus;
    }

    public override void RecordEvent()
    {
        if (_amountCompleted < _target)
        {
            _amountCompleted++;
        }
    }

    public override bool IsComplete()
    {
        return _amountCompleted >= _target;
    }

    public override string GetDetailsString()
    {
        return $"{base.GetDetailsString()} -- Completed {_amountCompleted} / {_target} times";
    }

    public override string GetStringRepresentation()
    {
        return $"CheckListGoal:{GetDetailsString()}, {_amountCompleted}, {_target}, {_bonus}";
    }
}