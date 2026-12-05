using System;
using System.Runtime.InteropServices;
using System.Transactions;

class Program
{
    static void Main(string[] args)
    {
        Comment comment1vid1 = new Comment("Mr.Bean", "This video sucks man!");
        Comment comment2vid1 = new Comment("Jello Man", "Don't give up yet Elmo!");
        Comment comment3vid1 = new Comment("Big bird", "We forgive you.");
        List<Comment> _video1comments = [comment1vid1, comment2vid1, comment3vid1];
        Video video1 = new Video("I'm sorry youtube", "Elmo's World", 612, _video1comments);

        Comment comment1vid2 = new Comment("Ben", "Stop uploading please. You're taking up space in my for you page.");
        Comment comment2vid2 = new Comment("Evolution", "This video gave me nightmares baout dinosaurs.");
        Comment comment3vid2 = new Comment("Regression", "Respect to the guy that said This video gave me nightmares about dinosaurs.");
        List<Comment> _video2comments = [comment1vid2, comment2vid2, comment3vid2];
        Video video2 = new Video("The world 14,000 years ago", "Global Geos", 612, _video2comments);

        Comment comment1vid3 = new Comment("6", "7 is scary");
        Comment comment2vid3 = new Comment("7", "You're next 6");
        Comment comment3vid3 = new Comment("10", "Oh no, he eight 9!");
        List<Comment> _video3comments = [comment1vid3, comment2vid3, comment3vid3];
        Video video3 = new Video("How to count to 10", "Elementray 101", 612, _video3comments);

        List<Video> _videos = [video1, video2, video3];
        
        foreach (Video video in _videos)
        {
            video.Display();
        }
    }
}