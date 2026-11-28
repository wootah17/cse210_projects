public class BreathingActivity : Activity
{
    public BreathingActivity() :
    base("BreathingActivity",
    "This activity will help you relax by walking you through breathing slowly. Clean your mind and focus on your breathing.")
    {

    }

public void Run()
{
    DisplayStartingMessage();
    DateTime endTime = DateTime.Now.AddSeconds(GetDuration());

    while(DateTime.Now < endTime)
        {
            Console.WriteLine("Breathe in...");
            ShowCountDown(4);

            Console.WriteLine("Breathe out..");
            ShowCountDown(4);
        }

    DisplayEndingMessage();
    }

}