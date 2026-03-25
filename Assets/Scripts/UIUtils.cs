using UnityEngine;

public static class UIUtils
{
    private static string[] scoreCache;

    static UIUtils()
    {
        // Precompute score strings for values 0 to 100
        scoreCache = new string[101];
        for (int i = 0; i <= 100; i++)
        {
            scoreCache[i] = i.ToString();
        }
    }

    public static string GetScoreString(int score)
    {
        if (score >= 0 && score < scoreCache.Length)
        {
            return scoreCache[score];
        }
        else //out of range
        {
            return score.ToString(); 
        }
    }
}
