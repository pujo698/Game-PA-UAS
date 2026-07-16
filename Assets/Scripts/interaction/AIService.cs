using System.Collections;
using UnityEngine;
using UnityEngine.Networking;

public class AIService : MonoBehaviour
{
    public static AIService Instance;

    private const string API_URL = "http://127.0.0.1:8000/plant";

    private void Awake()
    {
        Instance = this;
    }

    [System.Serializable]
    public class PlantRequest
    {
        public string plant;
    }

    [System.Serializable]
    public class PlantResponse
    {
        public string answer;
    }

    public void AskPlant(string plant)
    {
        StartCoroutine(RequestPlant(plant));
    }

    IEnumerator RequestPlant(string plant)
    {
        PlantRequest req = new PlantRequest();
        req.plant = plant;

        string json = JsonUtility.ToJson(req);

        Debug.Log("Request : " + json);

        UnityWebRequest request = new UnityWebRequest(API_URL, "POST");

        request.uploadHandler = new UploadHandlerRaw(
            System.Text.Encoding.UTF8.GetBytes(json));

        request.downloadHandler = new DownloadHandlerBuffer();

        request.SetRequestHeader(
            "Content-Type",
            "application/json");

        yield return request.SendWebRequest();

        if (request.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError(request.error);

            if (DialogueUI.Instance != null)
            {
                DialogueUI.Instance.Show(
                    "Mas Bro",
                    "AI sedang tidak dapat dihubungi."
                );
            }

            yield break;
        }

        Debug.Log("Response : " + request.downloadHandler.text);

        PlantResponse res =
            JsonUtility.FromJson<PlantResponse>(
                request.downloadHandler.text);

        if (DialogueUI.Instance != null)
        {
            DialogueUI.Instance.Show(
                "Mas Bro",
                res.answer);
        }
    }
}