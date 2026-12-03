using UnityEngine;
using TMPro;

public class OfficePlayerVitals : MonoBehaviour
{
    [Min(1)] public int maxHealth = 5;
    public float invulnerabilityTime = 0.85f;
    public OfficeGauntletDirector director;
    public TMP_Text healthText;
    public int Health { get; private set; }
    private float vulnerableAt;
    private PlayerController player;
    private void Awake()
    {
        player = GetComponent<PlayerController>();
        maxHealth = Mathf.Max(1, maxHealth);
        Health = maxHealth;
        RefreshHealthText();
    }
    public void Restore()
    {
        Health = maxHealth;
        vulnerableAt = Time.time + 1f;
        RefreshHealthText();
    }
    private void RefreshHealthText()
    {
        if (healthText) healthText.text = "Health: " + Health + "/" + maxHealth;
    }
    public bool TakeDamage(int amount)
    {
        if (amount <= 0 || Health <= 0 || Time.timeScale <= 0f || Time.time < vulnerableAt ||
            !player || !player.IsControlEnabled) return false;
        Health = Mathf.Max(0, Health - amount);
        vulnerableAt = Time.time + invulnerabilityTime;
        if (Health == 0 && director) director.RetryEncounter();
        RefreshHealthText();
        if (director) director.RefreshHUD();
        return true;
    }
}
