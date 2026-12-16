class Lasagna
{
    public int ExpectedMinutesInOven() => 40; 

    public int RemainingMinutesInOven(int minutes)
    {
        return ExpectedMinutesInOven() - minutes;
    }

    public int PreparationTimeInMinutes(int amount)
    {
        return amount * 2;
    }

    public int ElapsedTimeInMinutes(int amount, int minutes)
    {
        return amount * 2 + minutes;
    }

}
