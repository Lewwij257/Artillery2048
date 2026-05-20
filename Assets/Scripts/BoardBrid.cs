using UnityEngine;

[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class BoardGrid : MonoBehaviour
{
    public int gridSize = 4;
    public float cellSize = 1.1f;
    public float gap = 0.1f;

    public Color boardColor = new Color(0.18f, 0.18f, 0.22f);

    private void Start()
    {
        GenerateBoard();
    }

    private void GenerateBoard()
    {
        Mesh mesh = new Mesh();
        GetComponent<MeshFilter>().mesh = mesh;
        mesh.name = "2048 Board";

        int verticesCount = (gridSize + 1) * (gridSize + 1);
        Vector3[] vertices = new Vector3[verticesCount];
        int[] triangles = new int[gridSize * gridSize * 6];

        float totalSize = gridSize * cellSize + (gridSize - 1) * gap;
        Vector3 offset = new Vector3(-totalSize / 2f, 0, -totalSize / 2f);

        for (int z = 0, i = 0; z <= gridSize; z++)
        {
            for (int x = 0; x <= gridSize; x++, i++)
            {
                float posX = x * (cellSize + gap);
                float posZ = z * (cellSize + gap);
                vertices[i] = new Vector3(posX, 0, posZ) + offset;
            }
        }

        for (int ti = 0, vi = 0, z = 0; z < gridSize; z++, vi++)
        {
            for (int x = 0; x < gridSize; x++, ti += 6, vi++)
            {
                triangles[ti] = vi;
                triangles[ti + 3] = triangles[ti + 2] = vi + 1;
                triangles[ti + 4] = triangles[ti + 1] = vi + gridSize + 1;
                triangles[ti + 5] = vi + gridSize + 2;
            }
        }

        mesh.vertices = vertices;
        mesh.triangles = triangles;
        mesh.RecalculateNormals();

        MeshRenderer mr = GetComponent<MeshRenderer>();
        mr.material.color = boardColor;
    }
}