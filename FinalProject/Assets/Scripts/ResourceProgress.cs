using UnityEngine;

public enum ResourceUpgrade { Starting, Capacity, Regeneration }

public static class ResourceProgress
{
    public const int MaxLevel = 5;
    public const int WinCoins = 100;
    public const int LossCoins = 30;
    private const string Wallet = "ResourceProgress.Coins";
    private static string Key(ResourceUpgrade type) => "ResourceProgress." + type;

    public static int Coins => PlayerPrefs.GetInt(Wallet, 100);
    public static int Level(ResourceUpgrade type) =>
        Mathf.Clamp(PlayerPrefs.GetInt(Key(type), 0), 0, MaxLevel);

    public static int Step(ResourceUpgrade type) => type switch
    {
        ResourceUpgrade.Starting => 10,
        ResourceUpgrade.Capacity => 20,
        ResourceUpgrade.Regeneration => 1,
        _ => throw new System.ArgumentOutOfRangeException(nameof(type))
    };

    public static int Bonus(ResourceUpgrade type) => Level(type) * Step(type);
    public static int Cost(ResourceUpgrade type) => 100 + 50 * Level(type);

    public static bool TryBuy(ResourceUpgrade type)
    {
        int level = Level(type);
        int cost = Cost(type);
        if (level >= MaxLevel || Coins < cost)
            return false;

        PlayerPrefs.SetInt(Wallet, Coins - cost);
        PlayerPrefs.SetInt(Key(type), level + 1);
        PlayerPrefs.Save();
        return true;
    }

    public static int AwardBattle(bool won)
    {
        int reward = won ? WinCoins : LossCoins;
        PlayerPrefs.SetInt(Wallet, Coins + reward);
        PlayerPrefs.Save();
        return reward;
    }
}
