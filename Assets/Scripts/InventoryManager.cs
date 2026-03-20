using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class InventoryManager : MonoBehaviour
{
    public static InventoryManager instance;

    [Header("Configuración de Slots")]
    public List<Image> iconosDeSlots;

    private List<string> nombresDeObjetos = new List<string>();

    void Awake()
    {
        // Esto evita el NullReferenceException al crear la "Instancia"
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        // Limpiamos los slots al empezar
        foreach (Image img in iconosDeSlots)
        {
            if (img != null)
            {
                img.sprite = null;
                Color c = img.color;
                c.a = 0f; // Invisible al inicio
                img.color = c;
            }
        }
    }

    public void AddItem(Sprite nuevaImagen, string nombre)
    {
        for (int i = 0; i < iconosDeSlots.Count; i++)
        {
            // Buscamos el primer slot vacío
            if (iconosDeSlots[i].sprite == null || iconosDeSlots[i].color.a == 0)
            {
                iconosDeSlots[i].sprite = nuevaImagen;
                iconosDeSlots[i].color = Color.white; // Esto quita el cuadro blanco
                nombresDeObjetos.Add(nombre);
                return;
            }
        }
    }

    public bool HasItem(string nombre)
    {
        return nombresDeObjetos.Contains(nombre);
    }

    public void RemoveItem(string nombre)
    {
        if (HasItem(nombre))
        {
            nombresDeObjetos.Remove(nombre);
            // Limpiar el slot visualmente (Lógica simplificada)
            foreach (Image img in iconosDeSlots)
            {
                if (img.sprite != null)
                {
                    img.sprite = null;
                    Color c = img.color;
                    c.a = 0f;
                    img.color = c;
                    break;
                }
            }
        }
    }
}