using UnityEngine;

public class Inventory : MonoBehaviour
{
    public static Inventory Instance;

    public bool hasKey = false;

    private void Awake()
    {
        Instance = this;
    }

    public void AddKey()
    {
        hasKey = true;
        Debug.Log("Llave recogida");
    }
}