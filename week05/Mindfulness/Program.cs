using System;
using System.Collections.Generic;
using System.Threading;

class Program
{
    static void Main(string[] args)
    {
        Dictionary<string, int> log = new Dictionary<string, int>();

        while (true)
        {
            Console.Clear();
            Console.WriteLine("Menu Options:");
            Console.WriteLine("  1. Start breathing activity");
            Console.WriteLine("  2. Start reflecting activity");
            Console.WriteLine("  3. Start listing activity");
            Console.WriteLine("  4. Start gratitude activity");
            Console.WriteLine("  5. Show log");
            Console.WriteLine("  6. Quit");
            Console.Write("Select a choice: ");
            string choice = Console.ReadLine();

            Activity activity = null;
            if (choice == "1") activity = new BreathingActivity();
            else if (choice == "2") activity = new ReflectingActivity();
            else if (choice == "3") activity = new ListingActivity();
            else if (choice == "4") activity = new GratitudeActivity();
            else if (choice == "5")
            {
                Console.WriteLine("\n--- Activity Log ---");
                foreach (var item in log) Console.WriteLine($"{item.Key}: {item.Value} times");
                Console.WriteLine("\nPress enter to continue...");
                Console.ReadLine();
                continue;
            }
            else if (choice == "6") break;

            if (activity != null)
            {
                if (activity is BreathingActivity b) b.Run();
                else if (activity is ReflectingActivity r) r.Run();
                else if (activity is ListingActivity l) l.Run();
                else if (activity is GratitudeActivity g) g.Run();

                if (!log.ContainsKey(activity.GetName())) log[activity.GetName()] = 0;
                log[activity.GetName()]++;
            }
        }
    }
}

public class Activity
{
    private string _name;
    private string _description;
    private int _duration;

    public Activity(string name, string description)
    {
        _name = name;
        _description = description;
    }

    public string GetName() { return _name; }

    public void DisplayStartingMessage()
    {
        Console.Clear();
        Console.WriteLine($"Welcome to the {_name} Activity.\n");
        Console.WriteLine(_description);
        Console.Write("\nHow long, in seconds, would you like for your session? ");
        _duration = int.Parse(Console.ReadLine());
        Console.Clear();
        Console.WriteLine("Get ready...");
        ShowSpinner(3);
    }

    public void DisplayEndingMessage()
    {
        Console.WriteLine("\nWell done!!");
        ShowSpinner(3);
        Console.WriteLine($"\nYou have completed another {_duration} seconds of the {_name} Activity.");
        ShowSpinner(3);
    }

    public void ShowSpinner(int seconds)
    {
        List<string> animation = new List<string> { "|", "/", "-", "\\" };
        DateTime end = DateTime.Now.AddSeconds(seconds);
        int i = 0;
        while (DateTime.Now < end)
        {
            Console.Write(animation[i]);
            Thread.Sleep(250);
            Console.Write("\b \b");
            i = (i + 1) % animation.Count;
        }
    }

    public void ShowCountDown(int seconds)
    {
        for (int i = seconds; i > 0; i--)
        {
            Console.Write(i);
            Thread.Sleep(1000);
            Console.Write("\b \b");
        }
    }

    public int GetDuration() { return _duration; }
}

public class BreathingActivity : Activity
{
    public BreathingActivity() : base("Breathing",
        "This activity will help you relax by walking you through breathing in and out slowly. Clear your mind and focus on your breathing.") { }

    public void Run()
    {
        DisplayStartingMessage();
        DateTime end = DateTime.Now.AddSeconds(GetDuration());
        while (DateTime.Now < end)
        {
            Console.Write("\nBreathe in...");
            ShowCountDown(4);
            Console.Write("\nNow breathe out...");
            ShowCountDown(6);
            Console.WriteLine();
        }
        DisplayEndingMessage();
    }
}

public class ReflectingActivity : Activity
{
    private List<string> _prompts = new List<string>
    {
        "Think of a time when you stood up for someone else.",
        "Think of a time when you did something really difficult.",
        "Think of a time when you helped someone in need.",
        "Think of a time when you did something truly selfless."
    };
    private List<string> _questions = new List<string>
    {
        "Why was this experience meaningful to you?",
        "Have you ever done anything like this before?",
        "How did you get started?",
        "How did you feel when it was complete?",
        "What did you learn about yourself?",
        "How can you keep this experience in mind in the future?"
    };
    private List<string> _usedQuestions = new List<string>();
    private Random _rand = new Random();

    public ReflectingActivity() : base("Reflecting",
        "This activity will help you reflect on times in your life when you have shown strength and resilience.") { }

    public void Run()
    {
        DisplayStartingMessage();
        Console.WriteLine("Consider the following prompt:\n");
        Console.WriteLine($"--- {_prompts[_rand.Next(_prompts.Count)]} ---\n");
        Console.WriteLine("When you have something in mind, press enter to continue.");
        Console.ReadLine();
        Console.WriteLine("Now ponder on each question.");
        Console.Write("You may begin in: ");
        ShowCountDown(5);
        Console.Clear();

        DateTime end = DateTime.Now.AddSeconds(GetDuration());
        while (DateTime.Now < end)
        {
            Console.WriteLine($"> {GetUniqueQuestion()}");
            ShowSpinner(5);
        }
        DisplayEndingMessage();
    }

    private string GetUniqueQuestion()
    {
        if (_usedQuestions.Count == _questions.Count) _usedQuestions.Clear();
        string q;
        do { q = _questions[_rand.Next(_questions.Count)]; } while (_usedQuestions.Contains(q));
        _usedQuestions.Add(q);
        return q;
    }
}

public class ListingActivity : Activity
{
    private List<string> _prompts = new List<string>
    {
        "Who are people that you appreciate?",
        "What are personal strengths of yours?",
        "Who are people that you have helped this week?",
        "When have you felt the Holy Ghost this month?",
        "Who are some of your personal heroes?"
    };
    private Random _rand = new Random();

    public ListingActivity() : base("Listing",
        "This activity will help you reflect on the good things in your life by having you list as many things as you can in a certain area.") { }

    public void Run()
    {
        DisplayStartingMessage();
        Console.WriteLine("List as many responses as you can:");
        Console.WriteLine($"--- {_prompts[_rand.Next(_prompts.Count)]} ---\n");
        Console.Write("You may begin in: ");
        ShowCountDown(5);

        int count = 0;
        DateTime end = DateTime.Now.AddSeconds(GetDuration());
        while (DateTime.Now < end)
        {
            Console.Write("> ");
            Console.ReadLine();
            count++;
        }
        Console.WriteLine($"You listed {count} items!");
        DisplayEndingMessage();
    }
}

public class GratitudeActivity : Activity
{
    public GratitudeActivity() : base("Gratitude",
        "This activity will help you focus on gratitude by thinking of 3 things you are
