using UnityEngine;
using TMPro;

public class OfficeGauntletDirector : MonoBehaviour
{
    public OfficeEncounter[] encounters;
    public PlayerController player;
    public OfficePlayerVitals vitals;
    public Transform rewardAnchor;
    public TMP_Text objectiveText;
    public TMP_Text statusText;
    public TMP_Text healthText;
    public CanvasGroup objectivePanel;
    public GameObject[] originalTutorialPanels;
    public OfficeEncounter CurrentEncounter { get; private set; }
    public int ClearedCount { get; private set; }
    public bool ReachedItemRoom { get; private set; }
    private bool switchedHUD;
    private bool playerWasControlled = true;

    private void Start()
    {
        for(int i=0;i<encounters.Length;i++)
        {
            encounters[i].entrance.SetOpen(i==0);
            encounters[i].exit.SetOpen(false);
        }
        RefreshHUD();
    }
    private void Update()
    {
        if (!player) return;
        if (!switchedHUD && player.transform.position.x > 85f)
        {
            switchedHUD = true;
            foreach(GameObject panel in originalTutorialPanels) if(panel) panel.SetActive(false);
        }
        if(objectivePanel) objectivePanel.alpha = switchedHUD && Time.timeScale > 0f ? 1f : 0f;
        if (CurrentEncounter && playerWasControlled && !player.IsControlEnabled && !CurrentEncounter.IsCleared)
            CurrentEncounter.ResetEncounter();
        playerWasControlled = player.IsControlEnabled;
        RefreshHUD();
    }
    public bool CanStart(int index)
    {
        return index >= 0 && index < encounters.Length && (index == 0 || encounters[index - 1].IsCleared);
    }
    public void OnEncounterStarted(OfficeEncounter encounter)
    {
        CurrentEncounter = encounter;
        player.SetSpawnPoint(encounter.checkpoint);
        vitals.Restore();
        RefreshHUD();
    }
    public void OnEncounterCleared(OfficeEncounter encounter)
    {
        ClearedCount = 0;
        foreach(OfficeEncounter room in encounters) if(room.IsCleared) ClearedCount++;
        int next=encounter.encounterIndex+1;
        if(next<encounters.Length) encounters[next].entrance.SetOpen(true);
        vitals.Restore();
        RefreshHUD();
    }
    public void RetryEncounter()
    {
        if(!CurrentEncounter) return;
        CurrentEncounter.ResetEncounter();
        Rigidbody body=player.GetComponent<Rigidbody>();
        body.linearVelocity=Vector3.zero;
        body.angularVelocity=Vector3.zero;
        body.position=CurrentEncounter.checkpoint.position;
        player.transform.position=CurrentEncounter.checkpoint.position;
        vitals.Restore();
        IsometricFollowCamera follow=FindFirstObjectByType<IsometricFollowCamera>();
        if(follow) follow.ApplyPose(true);
        RefreshHUD();
    }
    public void ArriveAtItemRoom()
    {
        if(ClearedCount!=encounters.Length) return;
        ReachedItemRoom=true;
        RefreshHUD();
    }
    public void RefreshHUD()
    {
        if(objectiveText)
        {
            string value="";
            for(int i=0;i<encounters.Length;i++)
            {
                string mark=encounters[i].IsCleared ? "[x]" : encounters[i].IsActive ? ">" : "[ ]";
                value += mark+" "+(i+1).ToString("00")+"  "+encounters[i].displayName+"\n";
            }
            objectiveText.text=value+(ReachedItemRoom ? "[x]" : "[ ]")+"  Item room";
        }
        if(statusText)
        {
            if(ReachedItemRoom) statusText.text="Floor cleared!\nYou reached the item room.";
            else if(ClearedCount==encounters.Length) statusText.text="All four areas cleared.\nHead to the item room.";
            else if(CurrentEncounter && CurrentEncounter.IsActive)
                statusText.text="Wave "+CurrentEncounter.CurrentWave+"/"+CurrentEncounter.waves.Length+" | "+CurrentEncounter.RemainingEnemies+" enemies\nClear this room to continue.";
            else statusText.text="Follow the green door lights.\nHealth refills between rooms.";
        }
        if(healthText && vitals) healthText.text="Health: "+vitals.Health+"/"+vitals.maxHealth;
    }
}

