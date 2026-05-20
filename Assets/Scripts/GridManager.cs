    using NUnit.Framework;
    using System.Collections.Generic;
    using System.Linq;
using Unity.VisualScripting;
using UnityEngine;

public class GridManager : MonoBehaviour
{
    public int gridSize = 4;
    public float cellSize = 1f;
    public float gap = 0.1f;

    [SerializeField] GameManager gameManager;

    [SerializeField] public EnemyGridManager EnemyGridManager;


    public GameObject tilePrefab;     // ← твой префаб кубика

    public Tile[,] tiles;            // двумерный массив всех тайлов

    private void Awake()
    {
        tiles = new Tile[gridSize, gridSize];
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.W))
        {
            MoveUp();
        }
        if (Input.GetKeyDown(KeyCode.S))
        {
            MoveDown();
        }
        if (Input.GetKeyDown(KeyCode.D))
        {
            MoveRight();
        }
        if (Input.GetKeyDown(KeyCode.A))
        {
            MoveLeft();
        }
    }


    public Vector3 GetWorldPosition(int x, int z, float xyOffset)
    {
        //// Общий размер сетки: ширина = gridSize * cellSize + (gridSize-1) * gap
        //float totalWidth = gridSize * cellSize + (gridSize - 1) * gap;
        //// Начало координат (левый нижний угол) — относительно позиции этого GameObject
        //Vector3 startPos = transform.position - new Vector3(totalWidth / 2f, 0, totalWidth / 2f);

        //// Позиция центра клетки
        //float worldX = startPos.x + x * (cellSize + gap) + cellSize / 2f;
        //float worldZ = startPos.z + z * (cellSize + gap) + cellSize / 2f;
        //return new Vector3(worldX, 0.6f, worldZ);
        return new Vector3(x + xyOffset, 0, z + xyOffset);
    }

    // Добавить новый тайл на поле
    public void SpawnTile(int x, int z, int value = 2, float xyOffset = 0)
    {
        if (tiles[x, z] != null) return;

        GameObject newTileObj = Instantiate(tilePrefab, GetWorldPosition(x, z, xyOffset), (Quaternion.identity));
        Tile tileScript = newTileObj.GetComponent<Tile>();


        GameObject cannonPrefab;
        gameManager.cannonPrefabDict.TryGetValue(value, out cannonPrefab);
        if (cannonPrefab != null)
        {
            GameObject cannonObj = Instantiate(cannonPrefab, GetWorldPosition(x, z, xyOffset), Quaternion.Euler(0, -90, 0));
            cannonObj.gameObject.transform.position += new Vector3(0, 0.1f, 0);
            cannonObj.transform.SetParent(newTileObj.transform); // Делаем пушку дочерней тайлу

            tileScript.CannonMainGameObject = cannonObj;
        }

        if (tileScript != null)
            {
                tileScript.Initialize(value, x, z, xyOffset);
                newTileObj.transform.localScale = Vector3.one * cellSize;
                tiles[x, z] = tileScript;
            }

        }

    // Для теста — спавним пару тайлов
    private void Start()
    {
        SpawnTile(0, 0, 4, 0.5f);
        SpawnTile(2, 0, 2, 0.5f);   // правый нижний угол
        //SpawnTile(0, 3, 2, 0.5f);   // левый верхний угол
        //SpawnTile(3, 3, 2, 0.5f);  // правый верхний угол
}


    // Получить текущее значение клетки (или 0, если нет тайла)
    private int GetCellValue(int x, int z)
    {
        if (tiles[x, z] == null) return 0;
        return tiles[x, z].value;
    }

    // Установить значение и обновить визуал (вызывается при слиянии)
    private void SetCellValue(int x, int z, int newValue)
    {
        if (tiles[x, z] != null)
        {
            tiles[x, z].value = newValue;
            tiles[x, z].UpdateVisuals();  // Раскомментируй UpdateVisuals в Tile.cs потом
        }
    }

    // Удалить тайл из массива и из сцены
    public void DestroyTile(int x, int z)
    {
        if (tiles[x, z] != null)
        {
            if (tiles[x, z].CannonMainGameObject != null)
                Destroy(tiles[x, z].CannonMainGameObject);
            Destroy(tiles[x, z].gameObject);
            tiles[x, z] = null;
        }
    }

    /// <summary>
    /// Обрабатывает линию из 4 тайлов (могут быть null).
    /// Выполняет сдвиг и слияние по правилам 2048.
    /// Возвращает true, если были изменения (движение или слияние).
    /// </summary>
    private bool ProcessLine(Tile[] line)
    {
        int len = line.Length;
        bool changed = false;

        // 1. Сдвигаем все ненулевые элементы в начало (к индексу 0)
        int writeIdx = 0;
        for (int i = 0; i < len; i++)
        {
            if (line[i] != null)
            {
                if (writeIdx != i)
                {
                    // Перемещаем ссылку на тайл в начало
                    line[writeIdx] = line[i];
                    line[i] = null;
                    changed = true;
                }
                writeIdx++;
            }
        }

        // 2. Слияние одинаковых соседей
        for (int i = 0; i < len - 1; i++)
        {
            if (line[i] != null && line[i + 1] != null && line[i].value == line[i + 1].value)
            {
                line[i].value *= 2;
                line[i].UpdateVisuals();
                UpdateCannonModel(line[i]);   // <-- обновляем модель пушки
                Destroy(line[i + 1].gameObject); // второй тайл уничтожается
                if (line[i + 1].CannonMainGameObject != null)
                    Destroy(line[i + 1].CannonMainGameObject);
                line[i + 1] = null;
                changed = true;
                i++;
            }
        }

        // 3. Снова сдвигаем после удаления
        writeIdx = 0;
        for (int i = 0; i < len; i++)
        {
            if (line[i] != null)
            {
                if (writeIdx != i)
                {
                    line[writeIdx] = line[i];
                    line[i] = null;
                    changed = true;
                }
                writeIdx++;
            }
        }

        return changed;
    }

    // Обновить мировую позицию тайла по его новым координатам (x, z)
    private void UpdateTilePosition(Tile tile, int x, int z)
    {
        // Вычисляем позицию так же, как при спавне (с тем же xyOffset, который использовался)
        // В твоём коде xyOffset жёстко зашит как 0.5f. Лучше передавать параметр, но для простоты возьмём 0.5f.
        float xyOffset = 0.5f;
        Vector3 newPos = GetWorldPosition(x, z, xyOffset);
        tile.transform.position = newPos;
        tile.gridPosition = new Vector2Int(x, z);
    }

    /// <summary>
    /// Движение итд
    /// </summary>
    public void MoveLeft()
    {
        bool anyChange = false;
        for (int z = 0; z < gridSize; z++)
        {
            Tile[] line = new Tile[gridSize];
            for (int x = 0; x < gridSize; x++)
                line[x] = tiles[x, z];

            if (ProcessLine(line))
                anyChange = true;

            for (int x = 0; x < gridSize; x++)
            {
                tiles[x, z] = line[x];
                if (tiles[x, z] != null)
                    UpdateTilePosition(tiles[x, z], x, z);
            }
        }
        if (anyChange) AfterMove();
    }

    public void MoveRight()
    {
        bool anyChange = false;
        for (int z = 0; z < gridSize; z++)
        {
            Tile[] reversed = new Tile[gridSize];
            for (int x = 0; x < gridSize; x++)
                reversed[x] = tiles[gridSize - 1 - x, z];

            if (ProcessLine(reversed))
                anyChange = true;

            for (int x = 0; x < gridSize; x++)
            {
                tiles[gridSize - 1 - x, z] = reversed[x];
                if (tiles[gridSize - 1 - x, z] != null)
                    UpdateTilePosition(tiles[gridSize - 1 - x, z], gridSize - 1 - x, z);
            }
        }
        if (anyChange) AfterMove();
    }

    public void MoveUp()
    {
        bool anyChange = false;
        for (int x = 0; x < gridSize; x++)
        {
            // Берём колонку снизу вверх (чтобы при движении вверх тайлы шли к верхнему краю)
            Tile[] column = new Tile[gridSize];
            for (int z = 0; z < gridSize; z++)
                column[z] = tiles[x, gridSize - 1 - z]; // переворот: последний элемент становится первым

            if (ProcessLine(column))
                anyChange = true;

            // Записываем обратно с переворотом
            for (int z = 0; z < gridSize; z++)
            {
                tiles[x, gridSize - 1 - z] = column[z];
                if (tiles[x, gridSize - 1 - z] != null)
                    UpdateTilePosition(tiles[x, gridSize - 1 - z], x, gridSize - 1 - z);
            }
        }
        if (anyChange) AfterMove();
    }

    public void MoveDown()
    {
        bool anyChange = false;
        for (int x = 0; x < gridSize; x++)
        {
            // Берём колонку как есть (сверху вниз)
            Tile[] column = new Tile[gridSize];
            for (int z = 0; z < gridSize; z++)
                column[z] = tiles[x, z];

            if (ProcessLine(column))
                anyChange = true;

            for (int z = 0; z < gridSize; z++)
            {
                tiles[x, z] = column[z];
                if (tiles[x, z] != null)
                    UpdateTilePosition(tiles[x, z], x, z);
            }
        }
        if (anyChange) AfterMove();
    }
    private void AfterMove()
    {
        // ВРЕМЕННО: потом заменишь на вражеские выстрелы
        gameManager.ApplyDamage(Random.Range(10, 50), Random.Range(0, gridSize), Random.Range(0, gridSize));

        // Спавним новую двойку
















        
        SpawnNewRandomTile();
















        // Проверка победы: если есть тайл со значением >= 2048
        for (int x = 0; x < gridSize; x++)
            for (int z = 0; z < gridSize; z++)
                if (tiles[x, z] != null && tiles[x, z].value >= 2048) { }
        ;
        //WinGame();

        for (int x = 0; x < gridSize; x++)
            for (int z = 0; z < gridSize; z++)
                if (tiles[x, z] != null)
                {
                    var damage = tiles[x, z].value;
                    gameManager.ApplyDamageToEnemy(damage, x, z);
                };
        if (gameManager.enemyGridManager != null)
        {
            gameManager.enemyGridManager.MakeRandomMove();
        }

        for (int x = 0; x < gridSize; x++)
        {
            for (int z = 0; z < gridSize; z++)
            {
                if (tiles[x, z] != null && tiles[x, z].CannonMainGameObject != null)
                {
                    tiles[x,z].UpdateVisuals();
                    CannonManager cannonManager = tiles[x, z].CannonMainGameObject.GetComponent<CannonManager>() ;
                    if (cannonManager != null)
                    {
                        cannonManager.ReduceCooldown();
                        if (cannonManager.GetCurrentCooldown() == 0)
                        {
                            cannonManager.PlayShotAnimation(EnemyGridManager);
                            cannonManager.ResetCooldown();
                        }
                    }
                    else
                    {
                        Debug.LogWarning("Не найден cannonManager!");
                    }
                }
            }

        }

    }



    private void SpawnNewRandomTile()
    {
        // Собираем все пустые позиции
        List<Vector2Int> emptyPositions = new List<Vector2Int>();
        for (int x = 0; x < gridSize; x++)
        {
            for (int z = 0; z < gridSize; z++)
            {
                if (tiles[x, z] == null)
                    emptyPositions.Add(new Vector2Int(x, z));
            }
        }

        if (emptyPositions.Count == 0)
        {
            Debug.Log("No empty cells — game over soon");
            return;
        }

        Vector2Int randomPos = emptyPositions[Random.Range(0, emptyPositions.Count)];
        SpawnTile(randomPos.x, randomPos.y, 2, 0.5f);
    }

    private void UpdateCannonModel(Tile tile)
    {
        // Удаляем старую пушку
        if (tile.CannonMainGameObject != null)
            Destroy(tile.CannonMainGameObject);

        // Создаём новую по новому значению
        GameObject cannonPrefab;
        gameManager.cannonPrefabDict.TryGetValue(tile.value, out cannonPrefab);
        if (cannonPrefab != null)
        {
            Vector3 pos = tile.transform.position; // позиция тайла
            GameObject cannonObj = null;

            switch (tile.value)
            {
                case 2: 
                    cannonObj = Instantiate(cannonPrefab, pos, Quaternion.Euler(0, -90, 0));
                    break;
                case 4:
                    cannonObj = Instantiate(cannonPrefab, pos, Quaternion.Euler(0, -90, 0));
                    break;
                case 8:
                    cannonObj = Instantiate(cannonPrefab, pos, Quaternion.Euler(0, -90, 0));
                    break;
                default:
                    cannonObj = Instantiate(cannonPrefab, pos, Quaternion.Euler(0, -90, 0));
                    break;


            }
            cannonObj.transform.SetParent(tile.transform);
            tile.CannonMainGameObject = cannonObj;
            //tile.currentCannonMaxHp = cannonObj.GetComponent<Cannon>().value;
            //tile.currentCannonHp = tile.currentCannonMaxHp;
        }
    }
}


//// Удаляем старую пушку
//if (tile.CannonMainGameObject != null)
//    Destroy(tile.CannonMainGameObject);

//// Создаём новую по новому значению
//GameObject cannonPrefab;
//gameManager.cannonPrefabDict.TryGetValue(tile.value, out cannonPrefab);
//if (cannonPrefab != null)
//{
//    Vector3 pos = tile.transform.position; // позиция тайла


//    GameObject cannonObj;
//    if (tile.value == 8)
//    {
//        cannonObj = Instantiate(cannonPrefab, pos, Quaternion.Euler(-90, -90, 0));

//    }
//    else
//    {
//        cannonObj = Instantiate(cannonPrefab, pos, Quaternion.Euler(0, -90, 0));
//    }
//    cannonObj.transform.SetParent(tile.transform);
//    tile.CannonMainGameObject = cannonObj;
//    //tile.currentCannonMaxHp = cannonObj.GetComponent<Cannon>().value;
//    //tile.currentCannonHp = tile.currentCannonMaxHp;
//}