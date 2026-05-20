using System.Collections;
using UnityEngine;

public class Projectile : MonoBehaviour
{
    public float speed = 20f;
    public float lifeTime = 3f;

    private bool isFlying = false;
    private Vector3 startPosition;
    private Rigidbody rb;
    private Vector3 targetCoordinates; // цель (центр тайла)
    private bool homingActive = false;  // режим постоянного наведения после стены
    private Vector3 explosionStartPosition;
    private bool isExplosionActive = false;

    

    private void Start()
    {
        startPosition = transform.parent.position;
        rb = GetComponent<Rigidbody>();
        transform.localRotation = Quaternion.identity;

        var cannonScript = GetComponentInParent<Cannon>();
        if (cannonScript != null)
        {
            explosionStartPosition = cannonScript.explosionEffect.gameObject.transform.localPosition;
        }

        if (rb != null)
        {
            rb.isKinematic = true;
            rb.useGravity = false;
        }
    }

    public void Fire(Vector3 TargetCoordinates)
    {
        targetCoordinates = TargetCoordinates + new Vector3(-0.1f,0,0);
        homingActive = false;        // сначала летим прямо (до стены)
        isFlying = true;
        StartCoroutine(DelayReturnOfProjectile(lifeTime));
    }

    private IEnumerator DelayReturnOfProjectile(float returnAfterSeconds)
    {
        yield return new WaitForSeconds(returnAfterSeconds);
        ReturnToStart();
    }

    // Метод вызывается при столкновении со стеной
    private void ActivateHoming()
    {
        homingActive = true;
        // Можно сразу сделать первый поворот (необязательно)
        RedirectToTarget();
    }

    // Мгновенный поворот в сторону цели
    private void RedirectToTarget()
    {
        Vector3 direction = (targetCoordinates - transform.position).normalized;
        if (direction != Vector3.zero)
        {
            transform.rotation = Quaternion.LookRotation(direction);
        }
    }

    private void ReturnToStart()
    {
        var currentParentPosition = transform.parent.position;
        isFlying = false;
        homingActive = false;
        transform.position = currentParentPosition;
        transform.localRotation = Quaternion.identity;
    }

    void Update()
    {
        if (!isFlying) return;

        // --- Режим постоянного наведения (после стены) ---
        if (homingActive)
        {
            // Каждый кадр пересчитываем направление к цели
            Vector3 direction = (targetCoordinates - transform.position).normalized;
            if (direction != Vector3.zero)
            {
                transform.rotation = Quaternion.LookRotation(direction);
            }
        }

        // Движение вперёд
        transform.Translate(transform.forward * speed * Time.deltaTime, Space.World);


    }

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log($"Trigger with: {other.name}, Tag: {other.tag}");

        if (other.CompareTag("DestroyWall"))
        {
            if (!homingActive)   // если ещё не активирован гоминг
            {
                ActivateHoming();   // включаем постоянное наведение
            }
            // Если уже в режиме гоминга — ничего не делаем, снаряд продолжает корректироваться
        }
        else if (other.CompareTag("Tile"))
        {
            isFlying = false;
            var cannonScript = GetComponentInParent<Cannon>();
            if (cannonScript != null && cannonScript.explosionEffect != null)
            {
                cannonScript.explosionEffect.gameObject.transform.position = transform.position;
                cannonScript.explosionEffect.gameObject.SetActive(true);
                isExplosionActive = true;
                StartCoroutine(ExplosionReturn());
            }
        }
    }

    private IEnumerator ExplosionReturn()
    {
        yield return new WaitForSeconds(2f);



        var cannonScript = GetComponentInParent<Cannon>();
        if (cannonScript != null && cannonScript.explosionEffect != null)
        {
            cannonScript.explosionEffect.gameObject.SetActive(false);
            cannonScript.explosionEffect.gameObject.transform.localPosition = explosionStartPosition;
        }

        isExplosionActive = false;
    }


}