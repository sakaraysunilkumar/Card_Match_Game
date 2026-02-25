
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Dynamic layout controller class which will manage size and layout fit based on number of rows and columns
/// </summary>
[RequireComponent(typeof (GridLayoutGroup))]
public class LayoutController : MonoBehaviour
{
     private int rows = 3;
     private int columns = 4;
    [SerializeField] private float spacing = 10f;
    [SerializeField] private float padding = 20f;

    private GridLayoutGroup _grid;
    private RectTransform _rect;

    private const float WIDTH_HEIGHT_RATIO = 0.6f;
    private void Awake()
    {
        _grid = GetComponent<GridLayoutGroup>();
        _rect = GetComponent<RectTransform>();
    }

    private void Start()
    {
        Canvas.ForceUpdateCanvases();
        Configure();
    }

    private void Configure()
    {
        _grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
        _grid.constraintCount = columns;

        _grid.spacing = new Vector2(spacing, spacing);
        _grid.padding = new RectOffset(
            (int)padding,
            (int)padding,
            (int)padding,
            (int)padding
        );

        CalculateCellSize();
    }

    private void CalculateCellSize()
    {
        if(_rect != null)
        {

        
        float containerWidth = _rect.rect.width;
        float containerHeight = _rect.rect.height;

        float totalHorizontalSpacing = spacing * (columns - 1);
        float totalVerticalSpacing = spacing * (rows - 1);

        float totalHorizontalPadding = padding * 2;
        float totalVerticalPadding = padding * 2;

        // --- Height constrained ---
        float availableHeight =
            containerHeight - totalVerticalSpacing - totalVerticalPadding;

        float heightFromHeight = availableHeight / rows;
        float widthFromHeight = heightFromHeight * WIDTH_HEIGHT_RATIO;

        // --- Width constrained ---
        float availableWidth =
            containerWidth - totalHorizontalSpacing - totalHorizontalPadding;

        float widthFromWidth = availableWidth / columns;
        float heightFromWidth = widthFromWidth / WIDTH_HEIGHT_RATIO;

        // --- Choose limiting factor ---
        float finalHeight = Mathf.Min(heightFromHeight, heightFromWidth);
        float finalWidth = finalHeight * WIDTH_HEIGHT_RATIO;

        _grid.cellSize = new Vector2(finalWidth, finalHeight);
            }

    }

    /// <summary>
    /// Gets called if any changes happens in the screen 
    /// </summary>
    private void OnRectTransformDimensionsChange()
    {
        if (_grid != null)
        {
            RefreshLayout();
            
        }
    }

    public void Setup(int rows, int columns)
    {
        this.rows = rows;
        this.columns = columns;

        _grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
        _grid.constraintCount = columns;

        RefreshLayout();
    }

    private void RefreshLayout()
    {
        if (rows <= 0 || columns <= 0)
            return;

        CalculateCellSize();
    }
}
