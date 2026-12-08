using UnityEngine;

public class WorldActionTarget : MonoBehaviour
{
    public enum ActionType { StartMission, FinishMission, EnterInterior, ExitInterior, Shop, VisitAirport, StartRiverDelivery, FinishRiverDelivery }
    public ActionType actionType;
    public string displayName = "Interact";
    public Transform destination;
    public int shopReward = 0;

    public void Activate(Transform player)
    {
        if (!player) return;
        switch (actionType)
        {
            case ActionType.StartMission:
                PlayerPrefs.SetInt("xerath_mission_active", 1);
                PlayerPrefs.SetInt("xerath_mission_done", 0);
                PlayerPrefs.SetInt("xerath_guide_met", 0);
                PlayerPrefs.SetInt("xerath_mission_stage", 1);
                PlayerPrefs.Save();
                break;
            case ActionType.FinishMission:
                if (PlayerPrefs.GetInt("xerath_mission_active", 0) == 1 &&
                    PlayerPrefs.GetInt("xerath_guide_met", 0) == 1 &&
                    PlayerPrefs.GetInt("xerath_mission_stage", 1) == 1)
                {
                    PlayerPrefs.SetInt("xerath_mission_stage", 2);
                    PlayerPrefs.SetInt("xerath_guide_met", 0);
                    OfflineSave.AddCoins(100);
                    PlayerPrefs.Save();
                }
                break;
            case ActionType.VisitAirport:
                if (PlayerPrefs.GetInt("xerath_mission_active", 0) == 1 &&
                    PlayerPrefs.GetInt("xerath_mission_stage", 0) == 2)
                {
                    PlayerPrefs.SetInt("xerath_mission_active", 0);
                    PlayerPrefs.SetInt("xerath_mission_done", 1);
                    PlayerPrefs.SetInt("xerath_mission_stage", 3);
                    OfflineSave.AddCoins(150);
                    PlayerPrefs.Save();
                }
                break;
            case ActionType.EnterInterior:
            case ActionType.ExitInterior:
                if (destination)
                {
                    player.position = destination.position;
                    Rigidbody body = player.GetComponent<Rigidbody>();
                    if (body) body.velocity = Vector3.zero;
                }
                break;
            case ActionType.StartRiverDelivery:
                if (PlayerPrefs.GetInt("xerath_delivery_done", 0) == 0)
                {
                    PlayerPrefs.SetInt("xerath_delivery_active", 1);
                    PlayerPrefs.Save();
                }
                break;
            case ActionType.FinishRiverDelivery:
                if (PlayerPrefs.GetInt("xerath_delivery_active", 0) == 1)
                {
                    PlayerPrefs.SetInt("xerath_delivery_active", 0);
                    PlayerPrefs.SetInt("xerath_delivery_done", 1);
                    OfflineSave.AddCoins(75);
                    PlayerPrefs.Save();
                }
                break;
            case ActionType.Shop:
                if (shopReward > 0 && PlayerPrefs.GetInt("xerath_shop_claimed", 0) == 0)
                {
                    OfflineSave.AddCoins(shopReward);
                    PlayerPrefs.SetInt("xerath_shop_claimed", 1);
                    PlayerPrefs.Save();
                }
                break;
        }
    }
}