public enum GenerationStream
{
    Rooms,
    Furniture,
    Items
}

public static class RunState
{
    public static int Seed { get; private set; }
    public static bool IsSeededRun { get; private set; }

    static System.Random[] rngs;

    public static void Init(int seed, bool seededRun)
    {
        Seed = seed;
        IsSeededRun = seededRun;

        rngs = new System.Random[3];

        for (int i = 0; i < rngs.Length; i++)
        {
            int streamSeed = unchecked(seed * 486187739 + i * 16777619);
            rngs[i] = new System.Random(streamSeed);
        }
    }

    static System.Random GetRandom(GenerationStream stream)
    {
        if (rngs == null)
            Init(Seed, IsSeededRun);

        return rngs[(int)stream];
    }

    public static int Range(GenerationStream stream, int min, int max)
    {
        return GetRandom(stream).Next(min, max);
    }

    public static float Value(GenerationStream stream)
    {
        return (float)GetRandom(stream).NextDouble();
    }

    // Backwards-compatible defaults: general generation uses the room stream.
    public static int Range(int min, int max)
    {
        return Range(GenerationStream.Rooms, min, max);
    }

    public static float Value()
    {
        return Value(GenerationStream.Rooms);
    }
}
