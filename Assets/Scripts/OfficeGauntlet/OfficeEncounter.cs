using UnityEngine;
using System.Collections;
using System.Collections.Generic;

[System.Serializable]
public class OfficeWave
{
    [Min(0)] public int chasers;
    [Min(0)] public int sentries;
    [Min(0)] public int heavies;
}

public class OfficeEncounter : MonoBehaviour
{
    public int encounterIndex;
    public string displayName;
    public OfficeWave[] waves;
    public Transform[] spawnPoints;
    public Transform checkpoint;
    public OfficeSecurityDoor entrance;
    public OfficeSecurityDoor exit;
    public OfficeGauntletDirector director;
    public OfficeEnemy chaserPrefab;
    public OfficeEnemy sentryPrefab;
    public OfficeEnemy heavyPrefab;
    public Vector3 arenaCenter;
    public Vector2 arenaHalfSize = new Vector2(12f, 8f);
    public bool IsActive { get; private set; }
    public bool IsCleared { get; private set; }
    public int CurrentWave { get; private set; }
    public int RemainingEnemies { get { living.RemoveAll(e => !e); return living.Count; } }
    private readonly List<EnemyHealth> living = new List<EnemyHealth>();

    private void OnTriggerEnter(Collider other)
    {
        if (other.GetComponentInParent<PlayerController>()) TryBegin();
    }
    // Trigger stay allows entry after a previous room unlocks while the player is near the doorway.
    private void OnTriggerStay(Collider other)
    {
        if (!IsActive && !IsCleared && other.GetComponentInParent<PlayerController>()) TryBegin();
    }
    public bool TryBegin()
    {
        if (IsActive || IsCleared || !director || !director.CanStart(encounterIndex)) return false;
        IsActive = true;
        entrance.SetOpen(false);
        exit.SetOpen(false);
        director.OnEncounterStarted(this);
        StartCoroutine(RunWaves());
        return true;
    }
    private IEnumerator RunWaves()
    {
        for (int i = 0; i < waves.Length; i++)
        {
            CurrentWave = i + 1;
            yield return new WaitForSeconds(0.75f);
            int slot = 0;
            Spawn(chaserPrefab, waves[i].chasers, ref slot);
            Spawn(sentryPrefab, waves[i].sentries, ref slot);
            Spawn(heavyPrefab, waves[i].heavies, ref slot);
            while (RemainingEnemies > 0) yield return null;
            yield return new WaitForSeconds(0.5f);
        }
        IsActive = false;
        IsCleared = true;
        entrance.SetOpen(true);
        exit.SetOpen(true);
        director.OnEncounterCleared(this);
    }
    private void Spawn(OfficeEnemy prefab, int count, ref int slot)
    {
        for (int i = 0; i < count; i++)
        {
            Transform point = spawnPoints[(slot++) % spawnPoints.Length];
            OfficeEnemy enemy = Instantiate(prefab, point.position, point.rotation);
            enemy.name = displayName + " - " + prefab.name;
            enemy.transform.SetParent(transform, true);
            enemy.arena = this;
            living.Add(enemy.GetComponent<EnemyHealth>());
        }
    }
    public void ResetEncounter()
    {
        StopAllCoroutines();
        foreach (EnemyHealth enemy in living) if (enemy) Destroy(enemy.gameObject);
        living.Clear();
        foreach (OfficeEnemyProjectile bullet in FindObjectsByType<OfficeEnemyProjectile>(FindObjectsSortMode.None)) Destroy(bullet.gameObject);
        CurrentWave = 0;
        IsActive = false;
        IsCleared = false;
        entrance.SetOpen(director.CanStart(encounterIndex));
        exit.SetOpen(false);
    }
}
