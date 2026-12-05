// "I added a level system to make the game more interesting. 
// The player's level increases automatically as they earn more points."
using System;
using System.Collections.Generic;
using System.IO;

public class GoalManager
{
    private List<Goal> _goals;
    public int _score;

    public GoalManager()
    {
        _goals = new List<Goal>();
        _score = 0;
    }

    public void Start()
    {
        int choice = 0;

        while (choice != 6)
        {
            DisplayPlayerInfo();

            Console.WriteLine("Menu options: ");
            Console.WriteLine("1. Create new goal");
            Console.WriteLine("2. List goals");
            Console.WriteLine("3. Save goals");
            Console.WriteLine("4. Load Goals");
            Console.WriteLine("5. Record Event");
            Console.WriteLine("6. Quit");

            Console.Write("Select a choice: ");
            choice = int.Parse(Console.ReadLine());

            if (choice ==1)
            {
                CreateGoal();
            }

            else if (choice ==2)
            {
                ListGoalDetails();
            }

            else if (choice == 3)
            {
                SaveGoals();
            }
        }
    }

    public void DisplayPlayerInfo()
    {
        int level = (_score / 100) + 1;
        Console.WriteLine($"Your score is {_score} points");
        Console.WriteLine("Your current level is: {level}");
    }

    public void ListGoalNames()
    {
        foreach (Goal goal in _goals)
        {
            Console.WriteLine(goal._shortName);
        }
    }
    public void ListGoalDetails()
    {
        foreach (Goal goal in _goals)
        {
            Console.WriteLine(goal.GetDetailsString());
        }
    }

    public void CreateGoal()
    {
        Console.WriteLine("The types of goals are: ");
        Console.WriteLine("1. Simple Goal");
        Console.WriteLine("2. Eternal Goal");
        Console.WriteLine("3. Cheklist Goal");

        Console.Write("Which type og goal would you like to create? ");
        string choice = Console.ReadLine();

        Console.Write("What is the name of your goal? ");
        string name = Console.ReadLine();

        Console.Write("What is a short description? ");
        string description = Console.ReadLine();

        Console.Write("What is the amount of points associated with this goal? ");
        string points = Console.ReadLine();
    }

    public void RecordEvent()
    {
        ListGoalNames();

        Console.Write("Which goal did you accomplish? ");
        int choice = int.Parse(Console.ReadLine());

        Goal goal = _goals[choice - 1];

        if (!goal.IsComplete())
        {
            goal.RecordEvent();
            _score += int.Parse(goal._points);

            Console.WriteLine("Congratulation, you earned points");
        }
    }

    public void SaveGoals()
    {
        Console.Write("What is the filename for the goal file? ");
        string filename = Console.ReadLine();

        using (StreamWriter outputfile = new StreamWriter(filename))
        {
            outputfile.WriteLine(_score);

            foreach (Goal goal in _goals)
            {
                outputfile.WriteLine(goal.GetStringRepresentation());
            }
        }
        Console.WriteLine("Goals saved succesfully");
    }

    public void LoadGoals()
    {
        Console.Write("What is the filename? ");
        string filename = Console.ReadLine();

        string[] lines = File.ReadAllLines(filename);

        _score = int.Parse(lines[0]);
        _goals.Clear();

        for (int i = 1; i < lines.Length; i++)
        {
            string[] parts = lines[i].Split(',');

            if (parts[0] == "SimpleGoal: ")
            {
                SimpleGoal goal = new SimpleGoal(parts[1], parts[2], parts[3]);

                if (bool.Parse(parts[4]))
                {
                    goal.RecordEvent();
                }
                _goals.Add(goal);
            }

            else if (parts[0] == "EternalGoals: ")
            {
                EternalGoal goal = new EternalGoal(parts[1], parts[2], parts[3]);
                _goals.Add(goal);
            }
            Console.WriteLine("Goals loaded succesfully");
        }
    }
    
}