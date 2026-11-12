using UnityEngine;

public class OfficePlayerVitals : MonoBehaviour
{
    [Min(1)] public int maxHealth = 5;
    public float invulnerabilityTime = 0.85f;
    public OfficeGauntletDirector director;
    public int Health { get; private set; }
    private float vulnerableAt;
    private PlayerController player;
    private void Awake() { player=GetComponent<PlayerController>(); Health=maxHealth; }
    public void Restore() { Health=maxHealth; vulnerableAt=Time.time+1f; }
    public bool TakeDamage(int amount)
    {
        if(amount<=0 || Time.timeScale<=0f || Time.time<vulnerableAt || !player.IsControlEnabled) return false;
        Health=Mathf.Max(0,Health-amount);
        vulnerableAt=Time.time+invulnerabilityTime;
        if(Health==0 && director) director.RetryEncounter();
        if(director) director.RefreshHUD();
        return true;
    }
}
