using UnityEngine;

public class OfficeSecurityDoor : MonoBehaviour
{
    public GameObject blocker;
    public Renderer indicator;
    public Material lockedMaterial;
    public Material openMaterial;
    public bool IsOpen { get; private set; }
    public void SetOpen(bool open)
    {
        IsOpen = open;
        if (blocker) blocker.SetActive(!open);
        if (indicator) indicator.sharedMaterial = open ? openMaterial : lockedMaterial;
    }
}
