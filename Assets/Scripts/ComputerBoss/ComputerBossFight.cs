using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

[DefaultExecutionOrder(-100)]
public class ComputerBossFight : MonoBehaviour
{
    public PlayerController player;
    public OfficePlayerVitals vitals;
    public ComputerMeleeBoss boss;
    public ComputerMeleeBoss bossPrefab;
    public Transform playerSpawn;
    public Transform bossSpawn;
    public TMP_Text statusText;
    public string victoryScene = "WinScreen";
    public bool loadVictoryScene = true;
    public bool HasWon { get; private set; }
    public bool IsCombatActive => started && !HasWon && Time.time >= activeAt && Time.timeScale > 0f;
    private bool started;
    private bool playerWasControlled = true;
    private float activeAt;
    private void Start()
    {
        player.GetComponent<IsometricMouseCombat>().EnableTripleShot();
        player.SetSpawnPoint(playerSpawn); vitals.director = null; vitals.Restore();
        if (!boss) boss = Instantiate(bossPrefab, bossSpawn.position, bossSpawn.rotation);
        boss.fight = this; boss.ResetAt(bossSpawn.position);
        activeAt = Time.time + 1f; started = true; RefreshStatus();
    }
    private void Update()
    {
        if (!started || HasWon || Time.timeScale <= 0f) return;
        if (!boss) { StartCoroutine(Victory()); return; }
        if (vitals.Health <= 0 || player.transform.position.y < playerSpawn.position.y - 5f ||
            (playerWasControlled && !player.IsControlEnabled)) RetryFight();
        playerWasControlled = player.IsControlEnabled;
        RefreshStatus();
    }
    public void RetryFight()
    {
        if (HasWon) return;
        var body = player.GetComponent<Rigidbody>();
        if (!body.isKinematic) { body.linearVelocity = Vector3.zero; body.angularVelocity = Vector3.zero; }
        body.position = playerSpawn.position; player.transform.position = playerSpawn.position;
        vitals.Restore();
        if (!boss) boss = Instantiate(bossPrefab, bossSpawn.position, bossSpawn.rotation);
        boss.fight = this; boss.ResetAt(bossSpawn.position); activeAt = Time.time + 1f;
        var camera = FindFirstObjectByType<IsometricFollowCamera>(); if (camera) camera.ApplyPose(true);
        RefreshStatus();
    }
    private IEnumerator Victory()
    {
        HasWon = true; RefreshStatus();
        yield return new WaitForSeconds(1.5f);
        if (loadVictoryScene && !string.IsNullOrEmpty(victoryScene)) SceneManager.LoadScene(victoryScene);
    }
    public void RefreshStatus()
    {
        if (!statusText) return;
        statusText.text = HasWon ? "Computer Boss defeated!" :
            "Boss: " + (boss ? Mathf.Max(0, boss.GetComponent<EnemyHealth>().health) : 0) + "/" + (boss ? boss.maxHealth : 60) +
            "\nYou: " + vitals.Health + "/" + vitals.maxHealth;
    }
}


