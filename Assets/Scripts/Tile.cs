using UnityEngine;
using TMPro; // Если используешь TextMeshPro

public class Tile : MonoBehaviour
{

    public int value = 2;
    public Vector2Int gridPosition; // (x, z)

    public TextMeshPro textMesh;           // текст с числом
    public MeshRenderer meshRenderer;  // для смены цвета

    public TextMeshPro ReloadCountText;

    public GameObject CannonMainGameObject;
    public float currentCannonMaxHp;
    public float currentCannonHp;




    public float currentCannonDamage;

    //Цвета для разных значений(можно расширять)
    private Color[] tileColors = new Color[]
    {
        new Color(0.93f, 0.89f, 0.85f), // 2
        new Color(0.93f, 0.88f, 0.78f), // 4
        new Color(0.95f, 0.69f, 0.47f), // 8
        new Color(0.96f, 0.58f, 0.39f), // 16
        new Color(0.96f, 0.48f, 0.37f), // 32
        new Color(0.93f, 0.33f, 0.24f), // 64
        new Color(0.89f, 0.22f, 0.20f), // 128
        new Color(0.93f, 0.79f, 0.38f), // 256
        new Color(0.93f, 0.71f, 0.24f), // 512
        new Color(0.93f, 0.62f, 0.11f), // 1024
        new Color(0.93f, 0.53f, 0.00f)  // 2048+
    };

    public void Initialize(int startValue, int x, int z, float xyOffset)
    {

        value = startValue;
        gridPosition = new Vector2Int(x, z);
        currentCannonMaxHp = value * 10;
        currentCannonHp = currentCannonMaxHp;
        UpdateVisuals();

        // Если нет MeshRenderer — пытаемся найти
        if (meshRenderer == null)
            meshRenderer = GetComponent<MeshRenderer>();
    }

    public void UpdateVisuals()
    {
        // Обновляем текст
        if (textMesh != null)
        {
            textMesh.text = value.ToString();

            // Делаем текст жирнее для больших чисел
            //if (value >= 1000)
            //    textMesh.fontSize = 5f;
            //else if (value >= 100)
            //    textMesh.fontSize = 6f;
            //else
            //    textMesh.fontSize = 7f;
           
        }

        // Меняем цвет кубика
        if (meshRenderer != null && meshRenderer.material != null)
        {
            int colorIndex = Mathf.Clamp(Mathf.FloorToInt(Mathf.Log(value, 2)) - 1, 0, tileColors.Length - 1);
            meshRenderer.material.color = tileColors[colorIndex];
        }
        //ReloadCountText.text = cannonGameObject.GetComponent<Cannon>().currentCooldown.ToString();
        try {
            ReloadCountText.text = (CannonMainGameObject.GetComponent<CannonManager>().GetCurrentCooldown()).ToString();

        }
        catch {
            ReloadCountText.text = "-";
        }
    }


    public void ApplyDamage(float damageAmount, GridManager gridManager)
    {
        currentCannonHp -= damageAmount;

        if(currentCannonHp <= 0)
        {
            gridManager.DestroyTile(gridPosition.x, gridPosition.y);
        }
        else
        {
            UpdateVisuals(); 
        }
    }


    //// Плавное перемещение тайла на новую позицию
    //public void MoveToPosition(Vector3 targetPosition, float duration = 0.1f)
    //{
    //    StartCoroutine(MoveCoroutine(targetPosition, duration));
    //}

    //private System.Collections.IEnumerator MoveCoroutine(Vector3 target, float duration)
    //{
    //    Vector3 start = transform.position;
    //    float elapsed = 0f;

    //    while (elapsed < duration)
    //    {
    //        elapsed += Time.deltaTime;
    //        transform.position = Vector3.Lerp(start, target, elapsed / duration);
    //        yield return null;
    //    }

    //    transform.position = target;
    //}

    //// Для слияния (можно потом улучшить с анимацией)
    //public void Merge(int newValue)
    //{
    //    value = newValue;
    //    UpdateVisuals();

    //    // Простая анимация увеличения
    //    transform.localScale = Vector3.one * 1.3f;
    //    //LeanTween.scale(gameObject, Vector3.one, 0.15f); // если есть LeanTween
    //    // или используй DOTween
    //}
}