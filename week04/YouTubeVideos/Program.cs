using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        List<Video> videos = new List<Video>();

        // Video 1
        Video video1 = new Video("C# Classes and Objects Explained", "CodeMaster", 645);
        video1.AddComment(new Comment("Carlos Mendoza", "Very clear explanation, thanks for sharing!"));
        video1.AddComment(new Comment("Lucia Torres", "This helped me finish my university assignment."));
        video1.AddComment(new Comment("Diego Quispe", "Could you make a video on inheritance next?"));
        videos.Add(video1);

        // Video 2
        Video video2 = new Video("Top 5 Mechanical Keyboards for Programming", "TechGear Reviews", 820);
        video2.AddComment(new Comment("Ana Morales", "I bought the second one and love the tactile switches."));
        video2.AddComment(new Comment("Jorge Ramirez", "Great review, very honest about the battery life."));
        video2.AddComment(new Comment("Sofia Castro", "The sound test at minute 5 was super helpful."));
        videos.Add(video2);

        // Video 3
        Video video3 = new Video("How to Make Authentic Peruvian Ceviche", "Sabores del Peru", 510);
        video3.AddComment(new Comment("Mateo Vargas", "Tried this recipe today and it turned out delicious!"));
        video3.AddComment(new Comment("Valeria Rojas", "Fresh fish and key lime make all the difference."));
        video3.AddComment(new Comment("Luis Huaman", "Greetings from Lima! Best ceviche tutorial on YouTube."));
        videos.Add(video3);

        // Iterate and display all videos and their comments
        foreach (Video video in videos)
        {
            video.DisplayVideoInfo();
        }
    }
}