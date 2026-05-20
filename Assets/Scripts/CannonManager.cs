using UnityEngine;

public class CannonManager : MonoBehaviour
{
    [SerializeField] public int value;
    [SerializeField] public Cannon Cannon;
    [SerializeField] public GameObject CannonPrefabGameObject;
    [SerializeField] public Animator CannonAnimator;
    

    public void PlayShotAnimation(EnemyGridManager enemyGridManager)
    {
        Cannon.Shoot(enemyGridManager);
    }

    public void ReduceCooldown()
    {
        Cannon.reduceCooldown();
    }

    public int GetCurrentCooldown()
    {
        return Cannon.currentCooldown;
    }
    public void ResetCooldown()
    {
        Cannon.currentCooldown = Cannon.maxCooldown; 
    }
}
