using UnityEngine;
public class OfficeRewardRoom : MonoBehaviour
{
    public OfficeGauntletDirector director;
    private void OnTriggerEnter(Collider other)
    { if(other.GetComponentInParent<PlayerController>()) director.ArriveAtItemRoom(); }
}
