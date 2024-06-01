namespace HybirdFrameworkCore.AutoTask;

public interface ITask
{
    public string Name();
    public int Interval();
    public void Handle();

    public void Start()
    {
        Stop();
        Thread.Sleep(Interval());
        ResetStop();
        Thread thread = new Thread(Process)
        {
            Name = Name(),
            IsBackground = true
        };

        thread.Start();
    }

    void Process()
    {
        while (!Stoped())
        {
            Thread.Sleep(Interval());
            Handle();
        }
    }

    public bool Stoped();

    public void Stop();
    public void ResetStop();
}
