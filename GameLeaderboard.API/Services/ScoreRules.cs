namespace GameLeaderboard.API.Services
{
    /// <summary>
    /// Authoritative scoring and sanity-check rules. The client is never trusted to
    /// report a score, so the formula here is the only one that reaches the database.
    /// It mirrors the display-only formula in the Unity client's GameManager.
    /// </summary>
    public static class ScoreRules
    {
        public const int BaseScore = 10000;
        public const int TimePenaltyPerSecond = 10;
        public const int DeathPenalty = 500;

        /// <summary>Nothing legitimate takes longer than this; guards against overflow junk.</summary>
        public const float MaxTimeSeconds = 3600f;

        /// <summary>A real run that dies this many times would have been restarted.</summary>
        public const int MaxDeaths = 1000;

        public static int Calculate(float timeSeconds, int deaths)
        {
            var timePenalty = (int)Math.Round(timeSeconds * TimePenaltyPerSecond, MidpointRounding.AwayFromZero);
            return Math.Max(0, BaseScore - timePenalty - deaths * DeathPenalty);
        }

        /// <summary>
        /// Returns null when the run is plausible, otherwise a message describing the rejection.
        /// </summary>
        public static string? Validate(float timeSeconds, int deaths, float minPlausibleTimeSeconds)
        {
            if (float.IsNaN(timeSeconds) || float.IsInfinity(timeSeconds))
                return "Time is not a valid number.";

            if (timeSeconds < minPlausibleTimeSeconds)
                return $"Time is below the fastest possible run for this level ({minPlausibleTimeSeconds:0.###}s).";

            if (timeSeconds > MaxTimeSeconds)
                return $"Time exceeds the maximum accepted run length ({MaxTimeSeconds:0}s).";

            if (deaths < 0)
                return "Deaths cannot be negative.";

            if (deaths > MaxDeaths)
                return $"Deaths exceeds the maximum accepted value ({MaxDeaths}).";

            return null;
        }
    }
}
