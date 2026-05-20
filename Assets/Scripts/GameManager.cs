using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering;

public class GameManager : MonoBehaviour
{

    [System.Serializable]
    public struct CannonPrefabEntry
    {
        public int value;
        public GameObject cannonPrefab;   // это префаб с компонентом Cannon и моделью
    }

    [SerializeField] public ParticleSystem explosion1;
    [SerializeField] public ParticleSystem explosion2;
    [SerializeField] private GameObject explosion3;

    public List<CannonPrefabEntry> cannonPrefabs;

    public Dictionary<int, GameObject> cannonPrefabDict;

    [SerializeField] public EnemyGridManager enemyGridManager;


    [SerializeField] public float PlayerCityHp = 2000f
        ;
    [SerializeField] public TextMeshProUGUI cityHpTextMesh;

    [SerializeField] public float EnemyCityHp = 2000f;
    [SerializeField] public TextMeshProUGUI enemyHpText;

    [SerializeField] public GameObject winPanel;
    [SerializeField] public GameObject winText;
    [SerializeField] public GameObject looseText;


    [SerializeField] public GridManager gridManager;


    private void Awake()
    {
        cannonPrefabDict = new Dictionary<int, GameObject>();
        foreach (var entry in cannonPrefabs)
            cannonPrefabDict[entry.value] = entry.cannonPrefab;
    }

    private void Start()
    {
        PlayerCityHp = 2000f;
        UpdateCityHpUi();
    }

    //public void ApplyDamage(float damageAmount, int x, int y)
    //{
    //    if (gridManager.tiles[x,y]!=null)
    //    {
    //        Tile tile = gridManager.tiles[x,y];
    //        var explosion = Instantiate(explosion1, new Vector3(x + 0.5f, 1f, y + 0.5f), Quaternion.identity);
    //        explosion.gameObject.transform.localScale = new Vector3(0.3f, 0.3f, 0.3f);
    //        explosion.Play();
    //        tile.ApplyDamage(damageAmount, gridManager);
    //    }
    //    else
    //    {
    //        var explosion = Instantiate(explosion1, new Vector3(x+0.5f, 1f, y+0.5f), Quaternion.identity);
    //        explosion.gameObject.transform.localScale = new Vector3(0.3f, 0.3f, 0.3f);
    //        explosion.Play();
    //        PlayerCityHp -= damageAmount;
    //        UpdateCityHpUi();

    //        if(PlayerCityHp <= 0)
    //        {
    //            LooseGame();
    //        }

    //    }
    //}

    public void ApplyDamage(float damageAmount, int x, int y)
    {
        // Создаем родительский объект с Sorting Group
        GameObject explosionContainer = new GameObject("ExplosionContainer");

        // Добавляем Sorting Group и настраиваем его
        SortingGroup sortingGroup = explosionContainer.AddComponent<SortingGroup>();
        sortingGroup.sortingLayerName = "Default"; // или ваш слой
        sortingGroup.sortingOrder = 1000; // Большое число для отображения поверх всего

        // Устанавливаем позицию контейнера
        explosionContainer.transform.position = new Vector3(x + 0.5f, 0.3f, y + 0.5f);

        // Создаем взрыв как дочерний объект контейнера
        var explosion = Instantiate(explosion1, explosionContainer.transform);
        explosion.transform.localPosition = Vector3.zero; // локальная позиция внутри контейнера
        explosion.gameObject.transform.localScale = new Vector3(0.3f, 0.3f, 0.3f);

        explosion.Play();

        // Автоматическое удаление через время жизни частиц
        float lifetime = explosion.main.duration + explosion.main.startLifetime.constantMax;
        Destroy(explosionContainer, lifetime);

        // Остальная логика урона
        if (gridManager.tiles[x, y] != null)
        {
            Tile tile = gridManager.tiles[x, y];
            //tile.ApplyDamage(damageAmount, gridManager);
        }
        else
        {
            //PlayerCityHp -= damageAmount;
            //UpdateCityHpUi();

            //if (PlayerCityHp <= 0)
            //{
            //    LooseGame();
            //}
        }
    }

    public void ApplyDamageToEnemy(float damageAmount, int x, int y)
    {
        EnemyCityHp -= damageAmount;
        enemyHpText.text = EnemyCityHp.ToString("F0");
        if(EnemyCityHp <= 0)
        {
            WinGame();
        }
    }

    public void WinGame()
    {
        winPanel.SetActive(true);
        winText.SetActive(true);
    }

    public void LooseGame()
    {
        winPanel.SetActive(true);
        looseText.SetActive(true);
    }

    public void UpdateCityHpUi()
    {
        cityHpTextMesh.text = PlayerCityHp.ToString();
    }
}
