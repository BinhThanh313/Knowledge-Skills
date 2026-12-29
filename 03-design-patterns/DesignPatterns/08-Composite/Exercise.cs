namespace DesignPatterns.Composite;

public class Practice : IContent
{
    private readonly int rounds;
    private readonly int minutesPerRound;

    public Practice(int rounds, int minutesPerRound)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(rounds);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(minutesPerRound);
        this.rounds = rounds;
        this.minutesPerRound = minutesPerRound;
    }

    public int Minutes() => rounds * minutesPerRound;
}
