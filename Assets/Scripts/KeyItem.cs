using UnityEngine;

public class KeyItem : Interactable
{
    [Header("Ajustes del Objeto")]
    public string nombreDelObjeto = "LlavePuerta";
    public Sprite imagenParaInventario;

    public override void Interact()
    {
        if (InventoryManager.instance != null)
        {
            InventoryManager.instance.AddItem(imagenParaInventario, nombreDelObjeto);

            if (UIManager.Instance != null)
                UIManager.Instance.ShowMessage("Has recogido: " + nombreDelObjeto);

            Destroy(gameObject);
        }
        else
        {
            Debug.LogError("No se encontró el InventoryManager en la escena.");
        }
    }

}