using System;
using System.Collections.Generic;

// Represents a single comment on a video
public class Comment
{
    private string _commenterName;
    private string _text;

    public Comment(string commenterName, string text)
    {
        _commenterName = commenterName;
        _text = text;
    }

    public string GetCommenterName() => _commenterName;
    public string GetText() => _text;
}

// Represents a YouTube video with its comments
public class Video
{
    private string _title;
    private string _author;
    private int _lengthInSeconds;
    private List<Comment> _comments = new List<Comment>();

    public Video(string title, string author, int lengthInSeconds)
    {
        _title = title;
        _author = author;
        _lengthInSeconds = lengthInSeconds;
    }

    public void AddComment(Comment comment)
    {
        _comments.Add(comment);
    }

    public int GetNumberOfComments()
    {
        return _comments.Count;
    }

    public void Display()
    {
        Console.WriteLine($"Title: {_title}");
        Console.WriteLine($"Author: {_author}");
        Console.WriteLine($"Length: {_lengthInSeconds} seconds ({_lengthInSeconds / 60} min {_lengthInSeconds % 60} sec)");
        Console.WriteLine($"Number of Comments: {GetNumberOfComments()}");
        Console.WriteLine("Comments:");

        foreach (Comment comment in _comments)
        {
            Console.WriteLine($"  - {comment.GetCommenterName()}: {comment.GetText()}");
        }
        Console.WriteLine();
    }
}

class Program
{
    static void Main(string[] args)
    {
        List<Video> videos = new List<Video>();

        // Video 1
        Video video1 = new Video("How to Learn C# in 30 Days", "Code Academy", 850);
        video1.AddComment(new Comment("John Smith", "This helped me so much, thank you!"));
        video1.AddComment(new Comment("Sarah Lee", "Best C# tutorial I have watched."));
        video1.AddComment(new Comment("Mike Brown", "Can you do one for Python next?"));
        videos.Add(video1);

        // Video 2
        Video video2 = new Video("Top 10 Football Goals of 2026", "Sports Central", 620);
        video2.AddComment(new Comment("David O.", "Goal number 3 was insane!"));
        video2.AddComment(new Comment("Emma W.", "I watched this 5 times already."));
        video2.AddComment(new Comment("Chris P.", "No way that last one was real."));
        videos.Add(video2);

        // Video 3
        Video video3 = new Video("How to Cook Jollof Rice Perfectly", "Naija Kitchen", 1240);
        video3.AddComment(new Comment("Adaeze N.", "Finally, a recipe that works!"));
        video3.AddComment(new Comment("Tunde A.", "My mum approved this one."));
        video3.AddComment(new Comment("Grace K.", "Tried it today, my family loved it."));
        video3.AddComment(new Comment("Peter J.", "Please do fried rice next."));
        videos.Add(video3);

        // Display all videos
        foreach (Video video in videos)
        {
            video.Display();
        }
    }
}
