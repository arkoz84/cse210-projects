using System;
// Exceeds requirements with 13 ranks inspired by GunBound.
// Players start as Little Chick and advance every 500 points,
// reaching Silver Dragon at 6000 points.
// The program displays rank progress.
class Program
{
    static void Main(string[] args)
    {

        GoalManager manager = new GoalManager();
        manager.Start();
    }
}