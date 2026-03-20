using UnityEngine;

public abstract class Interactable : MonoBehaviour
{
    public string interactionText = "Interactuar";

    public abstract void Interact();
}