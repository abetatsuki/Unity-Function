
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public static class Utility
{
    public static void CreateGrid(GameObject canvasObject, GridOption option)
    {
        GridLayoutGroup gridLayout = canvasObject.AddComponent<GridLayoutGroup>();
        gridLayout.cellSize = option.CellSize;
        gridLayout.spacing = option.Spacing;
        gridLayout.childAlignment = option.ChildAlignment;
        gridLayout.constraint = option.Constraint;
        gridLayout.constraintCount = option.ConstraintCount;
    }

    public static void CreateCanvas(GameObject canvasObject, CanvasOption option)
    {
        Canvas canvas = canvasObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        GridLayoutGroup gridLayout = canvasObject.AddComponent<GridLayoutGroup>();
        gridLayout.cellSize = option.CellSize;
        gridLayout.spacing = option.Spacing;
        gridLayout.childAlignment = option.ChildAlignment;
        gridLayout.constraint = option.Constraint;
        gridLayout.constraintCount = option.ConstraintCount;
    }

    public static void CreateInputModel(GameObject inputModel)
    {
        PlayerInput playinput = inputModel.AddComponent<PlayerInput>();
        playinput.actions = Locator.Instance.Resolve<InputActionAsset>();
        Locator.Instance.Register(playinput);
        
        InputBuffer inputBuffer = inputModel.AddComponent<InputBuffer>();
        Locator.Instance.Register(inputBuffer);
    }
}