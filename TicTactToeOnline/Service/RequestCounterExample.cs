namespace TicTactToeOnline.Service;

public class RequestCounterExample
{
    private int _count = 0;

    public void Increment()
    {
        Interlocked.Increment(ref _count);
    }

    public int Count => _count;
}