using UnityEngine;
using UnityEngine.UI;
[CreateAssetMenu(menuName = "Scriptable Objects/Grid Generator")]
public class GridGenerator : MonoBehaviour
{
    [SerializeField] private int _rows = 4;
    [SerializeField] private int _cols = 4;
    [SerializeField] private float _cellSize = 1.2f;
    [SerializeField] private Vector2 _spacing = new Vector2(0.1f, 0.1f);

    private GameObject[,] _cells;

    public  void Awake()
    {
        GameObject gridParent = new GameObject("Grid");
        Utility.CreateGrid(gridParent, new GridOption(new Vector2(_cellSize, _cellSize), _spacing, TextAnchor.MiddleCenter, GridLayoutGroup.Constraint.FixedColumnCount, _cols));
        _cells = new GameObject[_rows, _cols];

        for (int row = 0; row < _rows; row++)
        {
            for (int col = 0; col < _cols; col++)
            {
                _cells[row, col] = GameObject.CreatePrimitive(PrimitiveType.Cube);
                _cells[row, col].transform.position = new Vector3(col * _cellSize, row * _cellSize, 0f);
                _cells[row, col].transform.SetParent(gridParent.transform, false);
            }
        }
    }
}