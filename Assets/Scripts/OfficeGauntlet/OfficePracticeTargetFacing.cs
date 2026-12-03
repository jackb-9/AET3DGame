using UnityEngine;

// The training target stays in place, but keeps its door facing the player.
public class OfficePracticeTargetFacing : MonoBehaviour
{
    public Transform facingRoot;
    public float turnSpeed=360f;
    private void LateUpdate()
    {
        if(!facingRoot || !PlayerController.instance || Time.timeScale<=0)return;
        Vector3 direction=PlayerController.instance.transform.position-transform.position;direction.y=0;
        if(direction.sqrMagnitude>.01f)facingRoot.rotation=Quaternion.RotateTowards(facingRoot.rotation,Quaternion.LookRotation(direction),turnSpeed*Time.deltaTime);
    }
}
