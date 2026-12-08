using UnityEngine;

public static class OfflineSave
{
    const string PosX = "xerath_pos_x";
    const string PosY = "xerath_pos_y";
    const string PosZ = "xerath_pos_z";
    const string CoinsKey = "xerath_coins";

    public static int Coins => PlayerPrefs.GetInt(CoinsKey, 0);

    public static void AddCoins(int amount)
    {
        PlayerPrefs.SetInt(CoinsKey, Mathf.Max(0, Coins + amount));
        PlayerPrefs.Save();
    }

    public static void SavePlayer(Transform player)
    {
        if (!player) return;
        PlayerPrefs.SetFloat(PosX, player.position.x);
        PlayerPrefs.SetFloat(PosY, player.position.y);
        PlayerPrefs.SetFloat(PosZ, player.position.z);
        PlayerPrefs.Save();
    }

    public static bool LoadPlayer(Transform player)
    {
        if (!player || !PlayerPrefs.HasKey(PosX)) return false;
        player.position = new Vector3(
            PlayerPrefs.GetFloat(PosX),
            PlayerPrefs.GetFloat(PosY),
            PlayerPrefs.GetFloat(PosZ));
        return true;
    }
}
