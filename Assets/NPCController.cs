using UnityEngine;
using UnityEngine.InputSystem;

public class NPCController : MonoBehaviour
{
    private bool playerInRange;

    private void Update()
    {
        if (!playerInRange)
            return;

        if (Keyboard.current.eKey.wasPressedThisFrame)
        {
            Debug.Log("E ditekan");
            Talk();
        }
    }

    // private void Talk()
    // {
    //     Debug.Log("Talk dipanggil");

    //     DialogueUI.Instance.Show(
    //         "Mas Bro",
    //         "Halo petani! Selamat datang di kebun."
    //     );
    // }

    // private void Talk()
    // {
    //     ItemData item =
    //         InventoryManager.Instance.GetSelectedItem();

    //     if (item == null)
    //     {
    //         DialogueUI.Instance.Show(
    //             "Mas Bro",
    //             "Silakan pilih tanaman di hotbar.");
    //         return;
    //     }

    //     if (item.itemType != ItemType.Crop)
    //     {
    //         DialogueUI.Instance.Show(
    //             "Mas Bro",
    //             "Aku hanya bisa menjelaskan hasil panen.");
    //         return;
    //     }

    //     DialogueUI.Instance.Show(
    //         "Mas Bro",
    //         "Sebentar ya, aku sedang berpikir...");

    //     AIService.Instance.AskPlant(item.itemName);
    // }

    private void Talk()
    {
        ItemData item = InventoryManager.Instance.GetSelectedItem();

        if (item == null)
        {
            DialogueUI.Instance.Show(
                "Mas Bro",
                "Silakan pilih tanaman di hotbar.");
            return;
        }

        DialogueUI.Instance.Show(
            "Mas Bro",
            "Sebentar ya, aku sedang berpikir...");

        AIService.Instance.AskPlant(item.itemName);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log("Masuk Trigger : " + other.name);

        if (!other.CompareTag("Player"))
            return;

        Debug.Log("PLAYER TERDETEKSI");

        playerInRange = true;

        InteractionUI.Instance.Show();
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        Debug.Log("Keluar Trigger");

        if (!other.CompareTag("Player"))
            return;

        playerInRange = false;

        InteractionUI.Instance.Hide();
        DialogueUI.Instance.Hide();
    }
}