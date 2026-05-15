
using UnityEngine;
using UnityEngine.InputSystem;
[DefaultExecutionOrder(-1)]
public class Initilizer : MonoBehaviour
{
    private void Awake()
    {
         Initilize();
    }

    private void Initilize()
    {
         new Locator();
        InputActionAsset actions = Resources.Load<InputActionAsset>("InputSystem_Actions");
        Locator.Instance.Register(actions);
        Locator.Instance.Register(gameObject.AddComponent<GridGenerator>());
        Utility.CreateInputModel(gameObject);
    }
}
