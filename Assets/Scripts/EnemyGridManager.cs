using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Rendering.DebugUI;

public class EnemyGridManager : MonoBehaviour
{
    public int gridSize = 4;
    public float cellSize = 1f;
    public float gap = 0.1f;
    public GameObject tilePrefab;
    public Vector3 boardOffset;  // задать в инспекторе, например (-7.5, 0, 1.5)
    public Tile[,] tiles;

    [SerializeField] private GameManager gameManager;

    private void Awake()
    {
        tiles = new Tile[gridSize, gridSize];
    }

    private void Start()
    {
        for (int i = 0; i < 2; i++)
            SpawnRandomTile(2);
    }

    public Vector3 GetWorldPosition(int x, int z, float xyOffset = 0.5f)
    {
        // Расчёт с учётом cellSize и gap (как в оригинале)
        float totalSize = gridSize * cellSize + (gridSize - 1) * gap;
        Vector3 leftBottom = boardOffset - new Vector3(totalSize / 2f, 0, totalSize / 2f);
        float worldX = leftBottom.x + x * (cellSize + gap) + cellSize / 2f;
        float worldZ = leftBottom.z + z * (cellSize + gap) + cellSize / 2f;
        return new Vector3(worldX, boardOffset.y, worldZ);
    }

    public void SpawnTile(int x, int z, int value = 2, float xyOffset = 0.5f)
    {
        if (tiles[x, z] != null) return;

        GameObject newTileObj = Instantiate(tilePrefab, GetWorldPosition(x, z, xyOffset), Quaternion.identity);
        Tile tileScript = newTileObj.GetComponent<Tile>();
        if (tileScript != null)
        {
            tileScript.Initialize(value, x, z, xyOffset);
            newTileObj.transform.localScale = Vector3.one * cellSize;
            tiles[x, z] = tileScript;
        }

        if (gameManager.cannonPrefabDict.TryGetValue(value, out GameObject cannonPrefab) && cannonPrefab != null)
        {
            GameObject cannonObj;
            if(value == 8)
            {
                Debug.Log("8");
                cannonObj = Instantiate(cannonPrefab, GetWorldPosition(x, z, xyOffset), Quaternion.Euler(-90, 90, 0));
            }
            else
            {
                cannonObj = Instantiate(cannonPrefab, GetWorldPosition(x, z, xyOffset), Quaternion.Euler(0, 90, 0));
            }
            cannonObj.gameObject.transform.position += new Vector3(0, 0.1f, 0);
            cannonObj.transform.SetParent(newTileObj.transform);
            tileScript.CannonMainGameObject = cannonObj;
        }
    }

    private void SpawnRandomTile(int value = 2)
    {
        List<Vector2Int> empty = new List<Vector2Int>();
        for (int x = 0; x < gridSize; x++)
            for (int z = 0; z < gridSize; z++)
                if (tiles[x, z] == null)
                    empty.Add(new Vector2Int(x, z));
        if (empty.Count > 0)
        {
            Vector2Int pos = empty[Random.Range(0, empty.Count)];
            SpawnTile(pos.x, pos.y, value);
        }
    }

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

    private bool ProcessLine(Tile[] line)
    {
        // Полностью скопируй свой ProcessLine из GridManager (он одинаковый)
        int len = line.Length;
        bool changed = false;
        int writeIdx = 0;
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
        for (int i = 0; i < len - 1; i++)
        {
            if (line[i] != null && line[i + 1] != null && line[i].value == line[i + 1].value)
            {
                line[i].value *= 2;
                line[i].UpdateVisuals();
                UpdateCannonModel(line[i]);
                Destroy(line[i + 1].gameObject);
                if (line[i + 1].CannonMainGameObject != null)
                    Destroy(line[i + 1].CannonMainGameObject);
                line[i + 1] = null;
                changed = true;
                i++;
            }
        }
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

    private void UpdateTilePosition(Tile tile, int x, int z)
    {
        float xyOffset = 0.5f;
        Vector3 newPos = GetWorldPosition(x, z, xyOffset);
        tile.transform.position = newPos;
        tile.gridPosition = new Vector2Int(x, z);
    }

    private void UpdateCannonModel(Tile tile)
    {
        if (tile.CannonMainGameObject != null)
            Destroy(tile.CannonMainGameObject);
        if (gameManager.cannonPrefabDict.TryGetValue(tile.value, out GameObject cannonPrefab) && cannonPrefab != null)
        {
            Vector3 pos = tile.transform.position;
            //GameObject cannonObj = Instantiate(cannonPrefab, pos, Quaternion.Euler(0, 90, 0));
            //cannonObj.gameObject.transform.position += new Vector3(0, 0.1f, 0);
            //cannonObj.transform.SetParent(tile.transform);
            //tile.cannonGameObject = cannonObj;
            //tile.currentCannonMaxHp = tile.value * 10;
            //tile.currentCannonHp = tile.currentCannonMaxHp;


            GameObject cannonObj;
            if (tile.value == 8)
            {
                cannonObj = Instantiate(cannonPrefab, pos, Quaternion.Euler(-90, 90, 0));
            }
            else
            {
                cannonObj = Instantiate(cannonPrefab, pos, Quaternion.Euler(0, 90, 0));
            }
            cannonObj.gameObject.transform.position += new Vector3(0, 0.1f, 0);
            cannonObj.transform.SetParent(tile.transform);
            tile.CannonMainGameObject = cannonObj;
            tile.currentCannonMaxHp = tile.value * 10;
            tile.currentCannonHp = tile.currentCannonMaxHp;
        }
    }

    private void MoveLeftInternal()
    {
        for (int z = 0; z < gridSize; z++)
        {
            Tile[] line = new Tile[gridSize];
            for (int x = 0; x < gridSize; x++)
                line[x] = tiles[x, z];
            if (ProcessLine(line))
            {
                for (int x = 0; x < gridSize; x++)
                {
                    tiles[x, z] = line[x];
                    if (tiles[x, z] != null)
                        UpdateTilePosition(tiles[x, z], x, z);
                }
            }
        }
    }

    private void MoveRightInternal()
    {
        for (int z = 0; z < gridSize; z++)
        {
            Tile[] reversed = new Tile[gridSize];
            for (int x = 0; x < gridSize; x++)
                reversed[x] = tiles[gridSize - 1 - x, z];
            if (ProcessLine(reversed))
            {
                for (int x = 0; x < gridSize; x++)
                {
                    tiles[gridSize - 1 - x, z] = reversed[x];
                    if (tiles[gridSize - 1 - x, z] != null)
                        UpdateTilePosition(tiles[gridSize - 1 - x, z], gridSize - 1 - x, z);
                }
            }
        }
    }

    private void MoveUpInternal()
    {
        for (int x = 0; x < gridSize; x++)
        {
            Tile[] column = new Tile[gridSize];
            for (int z = 0; z < gridSize; z++)
                column[z] = tiles[x, gridSize - 1 - z];
            if (ProcessLine(column))
            {
                for (int z = 0; z < gridSize; z++)
                {
                    tiles[x, gridSize - 1 - z] = column[z];
                    if (tiles[x, gridSize - 1 - z] != null)
                        UpdateTilePosition(tiles[x, gridSize - 1 - z], x, gridSize - 1 - z);
                }
            }
        }
    }

    private void MoveDownInternal()
    {
        for (int x = 0; x < gridSize; x++)
        {
            Tile[] column = new Tile[gridSize];
            for (int z = 0; z < gridSize; z++)
                column[z] = tiles[x, z];
            if (ProcessLine(column))
            {
                for (int z = 0; z < gridSize; z++)
                {
                    tiles[x, z] = column[z];
                    if (tiles[x, z] != null)
                        UpdateTilePosition(tiles[x, z], x, z);
                }
            }
        }
    }

    public void MakeRandomMove()
    {
        int dir = Random.Range(0, 4);
        switch (dir)
        {
            case 0: MoveLeftInternal(); break;
            case 1: MoveRightInternal(); break;
            case 2: MoveUpInternal(); break;
            case 3: MoveDownInternal(); break;
        }
        SpawnRandomTile(2);
    }
}