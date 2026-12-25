using Cinema_Seat_Booking.Persistence;
internal abstract class CinemaPolicy
{
    public bool IsEnabled { get; private set; }

    protected CinemaPolicy(bool isEnabled)
    {
        IsEnabled = isEnabled;
    }

    public void SetEnabled(bool isEnabled)
    {
        IsEnabled = isEnabled;
    }
}

internal class RefundPolicy : CinemaPolicy
{
    public RefundPolicy(bool isEnabled) : base(isEnabled)
    {
    }

    public decimal GetRefundPercentage(TimeSpan remainingTime)
    {
        if (remainingTime >= TimeSpan.FromHours(24))
            return 100m;

        if (remainingTime >= TimeSpan.FromHours(6))
            return 50m;

        return 0m;
    }
}

internal class ExchangePolicy : CinemaPolicy
{
    public ExchangePolicy(bool isEnabled) : base(isEnabled)
    {
    }
}
