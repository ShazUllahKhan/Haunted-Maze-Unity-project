using UnityEngine;

public class ThickMaze : MonoBehaviour
{
    public int width = 20;
    public int height = 20;

    public float cellSize = 4f;      // Width of each corridor
    public Vector3 wallScale = new Vector3(4f, 3f, 1f);

    public GameObject wallPrefab;

    bool[,] maze;

    void Start()
    {
        maze = new bool[width, height];
        Generate();
        Build();
    }

    void Generate()
    {
        // Simple random maze
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                maze[x, y] = Random.value > 0.7f; 
            }
        }
    }

    void Build()
    {
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                if (maze[x, y])
                {
                    GameObject wall = Instantiate(
                        wallPrefab,
                        new Vector3(x * cellSize, wallScale.y / 2f, y * cellSize),
                        Quaternion.identity
                    );

                    wall.transform.localScale = wallScale;
                }
            }
        }
    }
}
