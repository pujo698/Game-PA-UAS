using TMPro;
using UnityEngine;

public class InteractionUI : MonoBehaviour
{
    public static InteractionUI Instance;

    public GameObject interactionText;

    private void Awake()
    {
        Instance = this;

        interactionText.SetActive(false);
    }

    public void Show()
    {
        interactionText.SetActive(true);
    }

    public void Hide()
    {
        interactionText.SetActive(false);
    }
}