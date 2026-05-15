using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
public struct CanvasOption
{
    public Vector2 CellSize { get; set; }
    public Vector2 Spacing { get; set; }
    public TextAnchor ChildAlignment { get; set; }
    public GridLayoutGroup.Constraint Constraint { get; set; }
    public int ConstraintCount { get; set; }

    public CanvasOption(Vector2 cellSize, Vector2 spacing, TextAnchor childAlignment, GridLayoutGroup.Constraint constraint, int constraintCount)
    {
        CellSize = cellSize;
        Spacing = spacing;
        ChildAlignment = childAlignment;
        Constraint = constraint;
        ConstraintCount = constraintCount;
    }
}

public struct GridOption
{
    public Vector2 CellSize { get; set; }
    public Vector2 Spacing { get; set; }
    public TextAnchor ChildAlignment { get; set; }
    public GridLayoutGroup.Constraint Constraint { get; set; }
    public int ConstraintCount { get; set; }

    public GridOption(Vector2 cellSize, Vector2 spacing, TextAnchor childAlignment, GridLayoutGroup.Constraint constraint, int constraintCount)
    {
        CellSize = cellSize;
        Spacing = spacing;
        ChildAlignment = childAlignment;
        Constraint = constraint;
        ConstraintCount = constraintCount;
    }
}

public class InputModelData
{
    public InputModelData(PlayerInput playerInput)
    {
        PlayerInput = playerInput;
        playerInput.actions = Locator.Instance.Resolve<InputActionAsset>();
    }

    public readonly PlayerInput PlayerInput;
}