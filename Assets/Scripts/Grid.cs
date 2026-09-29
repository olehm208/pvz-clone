using UnityEditor.U2D.Aseprite;
using UnityEngine;

public class Grid : MonoBehaviour
{
    [Header("Grid settings")]
    public int rows = 5;
    public int columns = 7;
    public float cellSize = 1.2f;

    [Header("Prefabs")]
    public GameObject cellPrefab;
    public GameObject plantPrefab;

    private Cell[,] _grid;

    void Start()
    {
        GenerateGrid();
    }
    void Update()
    {
        if(Input.GetMouseButtonDown(0))
        {
            HandleClick();
        }
    }
    void GenerateGrid()
    {
        _grid = new Cell[rows, columns];

        float gridWidth = (columns - 1) * cellSize;
        float gridHeight = (rows - 1) * cellSize;

        Vector2 offset = new Vector2((-gridWidth / 2f) + gameObject.transform.localPosition.x, -gridHeight / 2f);
        
        for (int r = 0; r < rows; r++)
        {
            for (int c = 0; c < columns; c++)
            {
                Vector2 position = new Vector2(c * cellSize, r * cellSize) + offset;
                GameObject newCellObj = Instantiate(cellPrefab, position, Quaternion.identity, transform);
                Cell cellComp = newCellObj.GetComponent<Cell>();
                cellComp.Setup(r, c);
                _grid[r, c] = cellComp;
            }
        }
    }
    void HandleClick()
    {
        Vector2 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        RaycastHit2D hit = Physics2D.Raycast(mousePos, Vector2.zero);
        if(hit.collider != null)
        {
            Cell clicked = hit.collider.GetComponent<Cell>();
            if(clicked != null)
            {
                clicked.PlaceObject(plantPrefab);
            }
        }
    }
}
