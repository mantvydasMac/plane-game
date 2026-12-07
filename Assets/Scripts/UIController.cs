using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIController : MonoBehaviour
{
    public GameObject player;
    private PlayerPlane plane;
    private PlayerDamageable playerDamageable;

    private float maxHP;

    public TMP_Text speedDisplay;
    public TMP_Text altitudeDisplay;
    public TMP_Text damageDisplay;
    
    void Start()
    {
        plane = player.GetComponent<PlayerPlane>();
        playerDamageable = player.GetComponent<PlayerDamageable>();

        maxHP = playerDamageable.HP;
    }

    private float GetDamagePercentage()
    {
        return Mathf.Clamp(100 - Mathf.Floor(playerDamageable.HP/maxHP*100), 0, 100);
    }

    // Update is called once per frame
    void Update()
    {
        speedDisplay.SetText(Mathf.Floor(plane.currentSpeed).ToString());
        altitudeDisplay.SetText(Mathf.Floor(player.transform.position.y).ToString());

        damageDisplay.SetText(GetDamagePercentage().ToString());
    }
}
