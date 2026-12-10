using System;

// To exceed the core requirements, I implemented a NegativeGoal class that inherits from Goal
// and overrides RecordEvent() to deduct points when a bad habit is recorded. I also added a
// leveling system in GoalManager that calculates the user's rank based on their total score.

class Program
{
    static void Main(string[] args)
    {
        GoalManager manager = new GoalManager();
        manager.Start();
    }
}