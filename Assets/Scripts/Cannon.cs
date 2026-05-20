using System.Collections;
using UnityEngine;

public class Cannon : MonoBehaviour
{
    public int value;              // 2, 4, 8...
    public GameObject projectileStartPosition; //начальная точка и родительский обьект снаряда
    public float damage;     // урон по врагу (можно привязать к value)
    public float hp;         // прочность пушки (можно value * 10)
    public AudioClip fireSound;
    public AudioClip projectileCellHit;
    public AudioClip projectileCannonHit;
    public ParticleSystem explosionEffect;
    public ParticleSystem smokeEffect;

    public Animator animator;

    public int maxCooldown = 4;
    public int currentCooldown = 4;


    private Vector3 projectileSpawnPosition;

    private void Start()
    {
    }

    public void reduceCooldown()
    {
        if (currentCooldown > 0) currentCooldown--;
    }

    //public void Shoot(EnemyGridManager enemyGridManager)
    //{

    //    // Проверка 1: существует ли projectileStartPosition
    //    if (projectileStartPosition == null)
    //    {
    //        Debug.LogError("projectileStartPosition is null! Assign it in Inspector.");
    //        return;
    //    }

    //    // Проверка 2: есть ли дочерние объекты
    //    if (projectileStartPosition.transform.childCount == 0)
    //    {
    //        Debug.LogError($"No children found on {projectileStartPosition.name}!");
    //        return;
    //    }

    //    // Проверка 3: есть ли компонент Projectile
    //    Transform childTransform = projectileStartPosition.transform.GetChild(0);
    //    Projectile projectile = childTransform.GetComponent<Projectile>();
    //    if (projectile == null)
    //    {
    //        Debug.LogError($"No Projectile component on {childTransform.name}!");
    //        return;
    //    }

    //    // Проверка 4: существует ли enemyGridManager
    //    if (enemyGridManager == null)
    //    {
    //        Debug.LogError("enemyGridManager is null!");
    //        return;
    //    }

    //    // Проверка 5: есть ли родительский объект и компонент Tile
    //    Transform parentTransform = transform.parent;
    //    if (parentTransform == null)
    //    {
    //        Debug.LogError("Cannon has no parent object!");
    //        return;
    //    }

    //    GameObject parentGameObject = parentTransform.gameObject;
    //    Tile tile = parentGameObject.GetComponentInParent<Tile>();
    //    if (tile == null)
    //    {
    //        Debug.LogError($"No Tile component on parent object {parentGameObject.name}!");
    //        return;
    //    }

    //    // Получение позиции
    //    Vector3 targetPosition = enemyGridManager.GetWorldPosition(
    //        tile.gridPosition.x,
    //        tile.gridPosition.y,
    //        0.5f
    //    );

    //    // Выстрел
    //    projectile.Fire(targetPosition);
    //}

    public void Shoot(EnemyGridManager enemyGridManager)
    {
        //projectileGameObject.SetActive(true);
        smokeEffect.gameObject.SetActive(true);
        animator.enabled = true;

        //projectileGameObject.GetComponent<Projectile>().Fire();
        animator.Play("Scene", 0, 0);
        smokeEffect.Play();
        projectileStartPosition.transform.GetChild(0).GetComponent<Projectile>().Fire(enemyGridManager.GetWorldPosition((transform.parent.gameObject.GetComponentInParent<Tile>().gridPosition.x), (transform.parent.gameObject.GetComponentInParent<Tile>().gridPosition.y), 0.5f));

        StartCoroutine(VisualEffectsDeactivateTimer(2f));

        //smokeEffect.Play();
        //projectileGameObject.SetActive(true);
        //projectileGameObject.GetComponent<Projectile>().Fire();
        //animator.Play("Scene",0,0);
        //explosionEffect.gameObject.SetActive(true);
        //  smokeEffect.gameObject.SetActive(true);


    }

    public IEnumerator VisualEffectsDeactivateTimer(float timeBeforeDeactivateSeconds)
    {
        yield return new WaitForSeconds(timeBeforeDeactivateSeconds);
        smokeEffect.gameObject.SetActive(false);
        //projectileGameObject.SetActive(false);
        animator.enabled = false;
    }
}


