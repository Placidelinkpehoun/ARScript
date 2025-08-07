using System.Collections;
using System.IO;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;
using Vuforia;
using GLTFast;

public class TargetRecognitionHandler : MonoBehaviour
{
    private ObserverBehaviour observerBehaviour;

    void Start()
    {
        observerBehaviour = GetComponent<ObserverBehaviour>();
        if (observerBehaviour != null)
        {
            observerBehaviour.OnTargetStatusChanged += OnTargetStatusChanged;
        }
        else
        {
            Debug.LogError("ObserverBehaviour non trouv� !");
        }
    }

    private void OnTargetStatusChanged(ObserverBehaviour behaviour, TargetStatus status)
    {
        if (status.Status == Status.TRACKED && status.StatusInfo == StatusInfo.NORMAL)
        {
            string imageName = behaviour.TargetName;
            StartCoroutine(FetchAndDisplay3DModel(imageName));
        }
    }

    IEnumerator FetchAndDisplay3DModel(string imageName)
    {
        string apiUrl = $"https://backendarimage.onrender.com/api/targets/by-name/{imageName}/";
        UnityWebRequest www = UnityWebRequest.Get(apiUrl);
        yield return www.SendWebRequest();

        if (www.result == UnityWebRequest.Result.Success)
        {
            string json = www.downloadHandler.text;
            string modelUrl = ParseModelUrlFromJson(json);
            _ = DownloadAndInstantiateModel(modelUrl); // Lancer t�che async
        }
        else
        {
            Debug.LogError("Erreur de r�cup�ration du mod�le 3D : " + www.error);
        }
    }

    async Task DownloadAndInstantiateModel(string modelUrl)
    {
        UnityWebRequest www = UnityWebRequest.Get(modelUrl);
        var asyncOp = www.SendWebRequest();

        while (!asyncOp.isDone)
            await Task.Yield();

        if (www.result == UnityWebRequest.Result.Success)
        {
            byte[] modelData = www.downloadHandler.data;

            string filePath = Path.Combine(Application.persistentDataPath, "model.glb");
            File.WriteAllBytes(filePath, modelData);

            var gltf = new GltfImport();
            bool success = await gltf.Load(filePath);

            if (success)
            {
               await gltf.InstantiateMainSceneAsync(transform); // Sur le GameObject de la cible
            }
            else
            {
                Debug.LogError("�chec du chargement du mod�le GLB.");
            }
        }
        else
        {
            Debug.LogError("Erreur de t�l�chargement du mod�le 3D : " + www.error);
        }
    }

    string ParseModelUrlFromJson(string json)
    {
        return JsonUtility.FromJson<TargetData>(json).model_3d;
    }

    [System.Serializable]
    class TargetData
    {
        public string model_3d;
    }
}
