/*
 * EXTRA FEATURES ADDED:
 * 1. Leveling System: Level = (points / 200) + 1
 * 2. Bonus Points: Checklist goals give bonus when completed
 * 3. Achievement System: "Goal Champion" at 200+ points
 * 4. Progress Tracking: Shows total points, level, completed goals
 */

using System;
using System.Collections.Generic;
using System.IO;

// ---------- BASE CLASS ----------
abstract class Goal
{
    protected string _shortName;
    protected string _description;
    protected int _points;

    public Goal(string name, string description, int points)
    {
        _shortName = name;
        _description = description;
        _points = points;
    }

    public string GetName() { return _shortName; }
    public int GetPoints() { return _points; }

    public abstract int RecordEvent();
    public abstract bool IsComplete();
    public virtual string GetDetailsString()
    {
        string check = IsComplete() ? "[X]" : "[ ]";
        return $"{check} {_shortName} ({_description})";
    }
    public abstract string GetStringRepresentation();
}

// ---------- SIMPLE ----------
class SimpleGoal : Goal
{
    private bool _isComplete;
    public SimpleGoal(string name, string description, int points) : base(name, description, points)
    {
        _isComplete = false;
    }
    public override int RecordEvent()
    {
        if (!_isComplete) { _isComplete = true; return _points; }
        return 0;
    }
    public override bool IsComplete() { return _isComplete; }
    public override string GetStringRepresentation()
    {
        return $"SimpleGoal:{_shortName},{_description},{_points},{_isComplete}";
    }
}

// ---------- ETERNAL ----------
class EternalGoal : Goal
{
    public EternalGoal(string name, string description, int points) : base(name, description, points) { }
    public override int RecordEvent() { return _points; }
    public override bool IsComplete() { return false; }
    public override string GetStringRepresentation()
    {
        return $"EternalGoal:{_shortName},{_description},{_points}";
    }
}

// ---------- CHECKLIST ----------
class ChecklistGoal : Goal
{
    private int _amountCompleted;
    private int _target;
    private int _bonus;
    public ChecklistGoal(string name, string description, int points, int target, int bonus) : base(name, description, points)
    {
        _amountCompleted = 0;
        _target = target;
        _bonus = bonus;
    }
    public override int RecordEvent()
    {
        _amountCompleted++;
        if (_amountCompleted >= _target)
            return _points + _bonus; // bonus points
        return _points;
    }
    public override bool IsComplete() { return _amountCompleted >= _target; }
    public override string GetDetailsString()
    {
        string check = IsComplete() ? "[X]" : "[ ]";
        return $"{check} {_shortName} ({_description}) -- Currently completed: {_amountCompleted}/{_target}";
    }
    public override string GetStringRepresentation()
    {
        return $"ChecklistGoal:{_shortName},{_description},{_points},{_bonus},{_target},{_amountCompleted}";
    }
}

// ---------- MANAGER ----------
class GoalManager
{
    private List<Goal> _goals = new List<Goal>();
    private int _score = 0;

    public void Start()
    {
        string choice = "";
        while (choice != "6")
        {
            int level = (_score / 200) + 1;
            Console.WriteLine($"\nYou have {_score} points. Level: {level}");
            if (_score >= 200) Console.WriteLine("Achievement Unlocked: Goal Champion!");

            Console.WriteLine("Menu Options:");
            Console.WriteLine("  1. Create New Goal");
            Console.WriteLine("  2. List Goals");
            Console.WriteLine("  3. Save Goals");
            Console.WriteLine("  4. Load Goals");
            Console.WriteLine("  5. Record Event");
            Console.WriteLine("  6. Quit");
            Console.Write("Select a choice: ");
            choice = Console.ReadLine();

            if (choice == "1") CreateGoal();
            else if (choice == "2") ListGoals();
            else if (choice == "3") SaveGoals();
            else if (choice == "4") LoadGoals();
            else if (choice == "5") RecordEvent();
        }
    }

    void CreateGoal()
    {
        Console.WriteLine("The types of Goals are:");
        Console.WriteLine("  1. Simple Goal");
        Console.WriteLine("  2. Eternal Goal");
        Console.WriteLine("  3. Checklist Goal");
        Console.Write("Which type? ");
        string type = Console.ReadLine();

        Console.Write("What is the name? ");
        string name = Console.ReadLine();
        Console.Write("What is a short description? ");
        string desc = Console.ReadLine();
        Console.Write("What is the amount of points? ");
        int points = int.Parse(Console.ReadLine());

        if (type == "1") _goals.Add(new SimpleGoal(name, desc, points));
        else if (type == "2") _goals.Add(new EternalGoal(name, desc, points));
        else if (type == "3")
        {
            Console.Write("How many times does this goal need to be accomplished? ");
            int target = int.Parse(Console.ReadLine());
            Console.Write("What is the bonus for accomplishing it that many times? ");
            int bonus = int.Parse(Console.ReadLine());
            _goals.Add(new ChecklistGoal(name, desc, points, target, bonus));
        }
    }

    void ListGoals()
    {
        Console.WriteLine("The goals are:");
        for (int i = 0; i < _goals.Count; i++)
            Console.WriteLine($"{i + 1}. {_goals[i].GetDetailsString()}");
    }

    void RecordEvent()
    {
        ListGoals();
        Console.Write("Which goal did you accomplish? ");
        int index = int.Parse(Console.ReadLine()) - 1;
        int earned = _goals[index].RecordEvent();
        _score += earned;
        Console.WriteLine($"Congratulations! You have earned {earned} points!");
    }

    void SaveGoals()
    {
        Console.Write("What is the filename? ");
        string file = Console.ReadLine();
        using (StreamWriter w = new StreamWriter(file))
        {
            w.WriteLine(_score);
            foreach (Goal g in _goals) w.WriteLine(g.GetStringRepresentation());
        }
    }

    void LoadGoals()
    {
        Console.Write("What is the filename? ");
        string file
