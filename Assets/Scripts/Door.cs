using UnityEngine;

public class Door : Interactable
{
    [Header("Configuración de la Puerta")]
    public string nombreDeLlaveNecesaria = "LlavePuerta";
    public float openAngle = 90f;
    public float openSpeed = 3f;

    [Header("Sonidos")]
    public AudioClip sonidoAbrir;
    public AudioClip sonidoCerrar;

    [Tooltip("Arrastra aquí el Hinge (La Bisagra)")]
    public Transform visualDoor;

    private float currentAngle = 0f;
    private float targetAngle = 0f;
    private float initialAngle = 0f;

    private bool isOpen = false;
    private bool isUnlocked = false; // Permite abrir/cerrar sin pedir la llave otra vez
    private Collider[] physicalColliders;
    private AudioSource audioSource;

    void Start()
    {
        if (visualDoor == null)
        {
            Debug.LogError("No hay visualDoor asignado en " + gameObject.name);
            return;
        }

        // Configuración inicial de ángulos y componentes
        initialAngle = visualDoor.localEulerAngles.y;
        currentAngle = 0f;
        targetAngle = 0f;

        audioSource = GetComponent<AudioSource>();
        physicalColliders = visualDoor.GetComponentsInChildren<Collider>();
    }

    void Update()
    {
        if (visualDoor == null) return;

        // Suavizado del movimiento de rotación
        currentAngle = Mathf.Lerp(currentAngle, targetAngle, Time.deltaTime * openSpeed);
        visualDoor.localRotation = Quaternion.Euler(0f, initialAngle + currentAngle, 0f);
    }

    public override void Interact()
    {
        if (InventoryManager.instance == null) return;

        // Si ya se usó la llave antes, solo toggleamos
        if (isUnlocked)
        {
            ToggleDoor();
            return;
        }

        // Intento de desbloqueo con llave
        if (InventoryManager.instance.HasItem(nombreDeLlaveNecesaria))
        {
            InventoryManager.instance.RemoveItem(nombreDeLlaveNecesaria);
            isUnlocked = true;
            ToggleDoor();

            if (UIManager.Instance != null)
                UIManager.Instance.ShowMessage("Puerta desbloqueada.");
        }
        else
        {
            if (UIManager.Instance != null)
                UIManager.Instance.ShowMessage("Necesitas la " + nombreDeLlaveNecesaria);
        }
    }

    void ToggleDoor()
    {
        isOpen = !isOpen;
        targetAngle = isOpen ? openAngle : 0f;

        // Lógica de Sonido Dinámico
        if (audioSource != null)
        {
            // Cambia el clip según si está abriendo o cerrando
            audioSource.clip = isOpen ? sonidoAbrir : sonidoCerrar;
            audioSource.Play();
        }

        // Físicas: IsTrigger activo solo si la puerta está abierta
        if (physicalColliders != null)
        {
            foreach (Collider col in physicalColliders)
            {
                col.isTrigger = isOpen;
            }
        }
    }
}