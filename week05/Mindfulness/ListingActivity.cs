using System;
using System.Collections.Generic;


public class ListingActivity : Activity
{
    private List<string> _prompts;
    public ListingActivity():
        base("Listing Activity",
            "This activity will help you reflect on good things in your life by having you list as many things as you in a certain area.")
    {
    
        _prompts = new List<string>()
    {
        "Who are people that you apreciate? ",
        "What are your personal strenghts? ",
        "Who have you helped this week?  ",
        "When have you felt the Holy Spirit this month?  ",
        "Who are your personal heroes? "
    };
    

}

public void Run()
{
    DisplayStartingMessage();

    Random random = new Random();
    int promptIndex = random.Next(_prompts.Count);
    Console.WriteLine(_prompts[promptIndex]);

    ShowCountDown(5);
    Console.WriteLine("Start listing");

    DateTime endTime = DateTime.Now.AddSeconds(GetDuration());

    int count = 0;

    while(DateTime.Now < endTime)
    {
        Console.ReadLine();
        count++;
    }

    Console.WriteLine($"You listed {count} items!");

    DisplayEndingMessage();
}


}