using System;
using System.Collections.Generic;
using System.IO;

public class GoalManager
{
    private List<Goal> _goals = new List<Goal>();
    private int _score = 0;
    private readonly string[] _rankNames =
    {
        "Little Chick",
        "Wooden Hammer",
        "Stone Hammer",
        "Metal Axe",
        "Silver Axe",
        "Golden Axe",
        "Battle Axe",
        "Sapphire Wand",
        "Ruby Wand",
        "Diamond Wand",
        "Blue Dragon",
        "Red Dragon",
        "Silver Dragon"
    };
    public void AddGoal(Goal goal)
    {
        _goals.Add(goal);
    }

    public void DisplayScore()
    {
        Console.WriteLine($"Points: {_score}");
        Console.WriteLine($"Level: {GetLevel()}");
        Console.WriteLine($"Rank: {GetRankName()}");

        if (GetLevel() < _rankNames.Length)
        {
            int pointsToNextRank = 500 - (_score % 500);
            Console.WriteLine($"Points to next rank: {pointsToNextRank}");
        }
        else
        {
            Console.WriteLine("You have reached the highest rank!");
        }
    }

    public void ListGoals()
    {
        for (int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_goals[i].GetDetailsString()}");
        }
    }

    public void RecordEvent(int goalNumber)
    {
        if (goalNumber < 1 || goalNumber > _goals.Count)
        {
            Console.WriteLine("Please select a valid goal number.");
            return;
        }

        Goal goal = _goals[goalNumber - 1];

        if (goal.IsComplete())
        {
            Console.WriteLine("This goal is already complete.");
            return;
        }

        int previousLevel = GetLevel();

        int earnedPoints = goal.RecordEvent();
        _score += earnedPoints;

        Console.WriteLine($"You earned {earnedPoints} points!");

        if (GetLevel() > previousLevel)
        {
            Console.WriteLine($"Rank up! You reached {GetRankName()}!");
        }

        // DisplayScore();
    }

    public void Start()
{
    while (true)
    {
        Console.WriteLine();
        DisplayScore();
        Console.WriteLine();
        Console.WriteLine("Menu Options:");
        Console.WriteLine("1. Create a goal");
        Console.WriteLine("2. List goals");
        Console.WriteLine("3. Record an event");
        Console.WriteLine("4. Save goals");
        Console.WriteLine("5. Load goals");
        Console.WriteLine("6. Quit");
        Console.Write("Select an option: ");

        string choice = Console.ReadLine();

        if (choice == null || choice == "6")
        {
            return;
        }

        if (choice == null || choice == "5")
        {
            LoadGoals();
        }

        if (choice == "1")
        {
            CreateGoal();
        }
        else if (choice == "2")
        {
            ListGoals();
        }
        else if (choice == "3")
        {
            if (_goals.Count == 0)
            {
                Console.WriteLine("Create a goal first.");
                continue;
            }

            ListGoals();
            int goalNumber = ReadNumber("Which goal did you accomplish? ", 1);

            if (goalNumber == -1)
            {
                return;
            }

            RecordEvent(goalNumber);
        }
        else if (choice == "4")
        {
            SaveGoals();
        }
        else
        {
            Console.WriteLine("Please select an option from 1 to 4.");
        }
    }
}

private void CreateGoal()
{
    Console.WriteLine();
    Console.WriteLine("1. Simple goal");
    Console.WriteLine("2. Eternal goal");
    Console.WriteLine("3. Checklist goal");
    Console.Write("Choose a goal type: ");

    string type = Console.ReadLine();

    if (type != "1" && type != "2" && type != "3")
    {
        Console.WriteLine("Please choose a goal type from 1 to 3.");
        return;
    }

    Console.Write("What is the name of your goal? ");
    string name = Console.ReadLine();

    Console.Write("What is a short description of it? ");
    string description = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(name)
        || string.IsNullOrWhiteSpace(description))
    {
        Console.WriteLine("Please provide a name and description.");
        return;
    }

    if (name.Contains('|') || description.Contains('|'))
    {
        Console.WriteLine("Please enter a name and description without '|'.");
        return;
    }

    int points = ReadNumber("How many points is it worth? ", 0);

    if (points == -1)
    {
        return;
    }

    if (type == "1")
    {
        AddGoal(new SimpleGoal(name, description, points));
    }
    else if (type == "2")
    {
        AddGoal(new EternalGoal(name, description, points));
    }
    else
    {
        int target = ReadNumber("How many times must it be completed? ", 1);

        if (target == -1)
        {
            return;
        }

        int bonus = ReadNumber("What is the completion bonus? ", 0);

        if (bonus == -1)
        {
            return;
        }

        AddGoal(new ChecklistGoal(name, description, points, target, bonus));
    }

    Console.WriteLine("Goal created!");
}

private int ReadNumber(string prompt, int minimum)
{
    while (true)
    {
        Console.Write(prompt);
        string input = Console.ReadLine();

        if (input == null)
        {
            return -1;
        }

        bool isNumber = int.TryParse(input, out int number);

        if (isNumber && number >= minimum)
        {
            return number;
        }

        Console.WriteLine($"Please enter a whole number of at least {minimum}.");
        }
    }
    public void SaveGoals()
    {
        Console.Write("Enter a filename, such as goals.txt: ");
        string filename = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(filename))
        {
            Console.WriteLine("Please enter a filename.");
            return;
        }

        try
        {
            using (StreamWriter outputFile = new StreamWriter(filename))
            {
                // Store the total score on the first line.
                outputFile.WriteLine(_score);

                // Store each goal and its current progress on a separate line.
                foreach (Goal goal in _goals)
                {
                    outputFile.WriteLine(goal.GetStringRepresentation());
                }
            }

            Console.WriteLine("Goals and score saved!");
        }
        catch (Exception error) when (
            error is IOException
            || error is UnauthorizedAccessException
            || error is ArgumentException
            || error is NotSupportedException)
        {
            Console.WriteLine($"Could not save the file: {error.Message}");
        }
    }

    public void LoadGoals()
{
    Console.Write("Enter the filename to load: ");
    string filename = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(filename))
    {
        Console.WriteLine("Please enter a filename.");
        return;
    }

    try
    {
        string[] lines = File.ReadAllLines(filename);

        if (lines.Length == 0
            || !int.TryParse(lines[0], out int loadedScore)
            || loadedScore < 0)
        {
            throw new FormatException("The saved score is invalid.");
        }

        List<Goal> loadedGoals = new List<Goal>();

        for (int i = 1; i < lines.Length; i++)
        {
            loadedGoals.Add(CreateGoalFromLine(lines[i]));
        }

        // Replace the current data after the entire file loads successfully.
        _score = loadedScore;
        _goals = loadedGoals;

        Console.WriteLine("Goals and score loaded!");
    }
    catch (Exception error) when (
        error is IOException
        || error is UnauthorizedAccessException
        || error is ArgumentException
        || error is NotSupportedException
        || error is FormatException)
    {
        Console.WriteLine($"Could not load the file: {error.Message}");
    }
}

private Goal CreateGoalFromLine(string line)
    {
        string[] goalParts = line.Split(':', 2);

        if (goalParts.Length != 2)
        {
            throw new FormatException("A goal is missing its type.");
        }

        string type = goalParts[0];
        string[] fields = goalParts[1].Split('|');

        if (fields.Length < 3
            || string.IsNullOrWhiteSpace(fields[0])
            || string.IsNullOrWhiteSpace(fields[1])
            || !int.TryParse(fields[2], out int points)
            || points < 0)
        {
            throw new FormatException("A goal contains invalid details.");
        }

        string name = fields[0];
        string description = fields[1];

        if (type == "SimpleGoal" && fields.Length == 4)
        {
            if (!bool.TryParse(fields[3], out bool isComplete))
            {
                throw new FormatException("Invalid simple goal completion status.");
            }

            return new SimpleGoal(name, description, points, isComplete);
        }

        if (type == "EternalGoal" && fields.Length == 3)
        {
            return new EternalGoal(name, description, points);
        }

        if (type == "ChecklistGoal" && fields.Length == 6)
        {
            if (!int.TryParse(fields[3], out int target) || target < 1
                || !int.TryParse(fields[4], out int bonus) || bonus < 0
                || !int.TryParse(fields[5], out int amountCompleted)
                || amountCompleted < 0 || amountCompleted > target)
            {
                throw new FormatException("Invalid checklist goal progress.");
            }

            return new ChecklistGoal(
                name, description, points, target, bonus, amountCompleted);
        }

        throw new FormatException("Unknown goal type or incorrect number of fields.");
    }
    private int GetLevel()
    {
        int level = (_score / 500) + 1;
        return Math.Min(level, _rankNames.Length);
    }
    private string GetRankName()
    {
        return _rankNames[GetLevel() - 1];
    }
}