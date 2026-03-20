using UnityEngine;
using TMPro;
using System.Collections;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;

    [Header("Message UI")]
    public TextMeshProUGUI messageText;
    public float messageDuration = 2f;

    [Header("Interaction UI")]
    public CanvasGroup interactGroup;
    public TextMeshProUGUI actionText;
    public float fadeSpeed = 5f;

    private Coroutine fadeRoutine;

    private void Awake()
    {
        Instance = this;

        if (interactGroup != null)
        {
            interactGroup.alpha = 0;
            interactGroup.gameObject.SetActive(false);
        }

        if (messageText != null)
            messageText.text = "";
    }

    // -----------------------
    // MENSAJES NORMALES
    // -----------------------

    public void ShowMessage(string message)
    {
        StopAllCoroutines();
        StartCoroutine(ShowMessageRoutine(message));
    }

    private IEnumerator ShowMessageRoutine(string message)
    {
        messageText.text = message;
        yield return new WaitForSeconds(messageDuration);
        messageText.text = "";
    }

    // -----------------------
    // INTERACTION UI
    // -----------------------

    public void ShowInteractUI(string text)
    {
        actionText.text = text;

        if (fadeRoutine != null)
            StopCoroutine(fadeRoutine);

        interactGroup.gameObject.SetActive(true);
        fadeRoutine = StartCoroutine(FadeCanvasGroup(1));
    }

    public void HideInteractUI()
    {
        if (fadeRoutine != null)
            StopCoroutine(fadeRoutine);

        fadeRoutine = StartCoroutine(FadeCanvasGroup(0));
    }

    private IEnumerator FadeCanvasGroup(float target)
    {
        while (!Mathf.Approximately(interactGroup.alpha, target))
        {
            interactGroup.alpha = Mathf.Lerp(
                interactGroup.alpha,
                target,
                Time.deltaTime * fadeSpeed
            );

            if (Mathf.Abs(interactGroup.alpha - target) < 0.01f)
                break;

            yield return null;
        }

        interactGroup.alpha = target;

        if (target == 0)
            interactGroup.gameObject.SetActive(false);
    }

}