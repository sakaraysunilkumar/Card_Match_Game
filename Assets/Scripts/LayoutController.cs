
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Dynamic layout controller class which will manage size and layout fit based on number of rows and columns
/// </summary>
[RequireComponent(typeof(GridLayoutGroup))]
public class LayoutController : MonoBehaviour
{
    private int rows = 2;
    private int columns;
    private float widthspacing = 25f;
    private float heightspacing = 25f;
    private float padding = 30f;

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
        _grid.constraint = GridLayoutGroup.Constraint.FixedRowCount;
        _grid.constraintCount = rows;

        _grid.spacing = new Vector2(widthspacing, heightspacing);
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
        if (_rect != null)
        {


            float containerWidth = _rect.rect.width;
            float containerHeight = _rect.rect.height;
            if (columns <= 0)
                return;
            float totalHorizontalSpacing = widthspacing * (columns - 1);
            float totalVerticalSpacing = heightspacing * (rows - 1);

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

    public void Setup(int totalCardCount)
    {
        rows = 2; // always fixed

        columns = Mathf.CeilToInt((float)totalCardCount / rows);

        _grid.constraint = GridLayoutGroup.Constraint.FixedRowCount;
        _grid.constraintCount = rows;

        RefreshLayout();
    }

    private void RefreshLayout()
    {
        if (rows <= 0 || columns <= 0)
            return;

        CalculateCellSize();
    }
}
