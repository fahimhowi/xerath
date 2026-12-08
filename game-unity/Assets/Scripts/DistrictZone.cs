using UnityEngine;

public class DistrictZone : MonoBehaviour
{
    public string districtName = "Downtown";
    public static string CurrentDistrict { get; private set; } = "Downtown";

    void OnTriggerEnter(Collider other)
    {
        if (other.GetComponent<HeroMotor>() == null) return;
        CurrentDistrict = districtName;
        PlayerPrefs.SetString("xerath_district", districtName);
        PlayerPrefs.Save();
    }
}
