using System.Collections;
using System.IO;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Networking;

public class ARUploaderUI : MonoBehaviour
{
    public InputField nameInput;
    public InputField descriptionInput;
    public RawImage previewImage;
    public Button sendButton;
    public Button loadImageButton;
    public Button load3DModelButton;
    public Text statusText;

    public string uploadUrl = "https://backendarimage.onrender.com/api/targets/";

    private Texture2D selectedImage;
    private string selected3DModelPath;
    private string selectedImagePath;

    void Start()
    {
        sendButton.onClick.AddListener(OnSendClicked);
        loadImageButton.onClick.AddListener(OnLoadImageClicked);
        load3DModelButton.onClick.AddListener(OnLoad3DModelClicked);
        
        // Initialiser le texte de statut
        if (statusText != null)
            statusText.text = "Prêt à sélectionner des fichiers";
    }

    void OnLoadImageClicked()
    {
        // Ouvrir le file picker pour sélectionner une image
        StartCoroutine(OpenImageFilePicker());
    }

    void OnLoad3DModelClicked()
    {
        // Ouvrir le file picker pour sélectionner un modèle 3D
        StartCoroutine(Open3DModelFilePicker());
    }

    IEnumerator OpenImageFilePicker()
    {
        // Utiliser le file picker natif du système
        string path = "";
        
        #if UNITY_EDITOR
            path = UnityEditor.EditorUtility.OpenFilePanel("Sélectionner une image", "", "jpg,jpeg,png,bmp");
        #elif UNITY_STANDALONE_WIN
            path = NativeFilePicker.OpenImageDialog();
        #elif UNITY_STANDALONE_OSX
            path = OpenFileDialog("Sélectionner une image", "Images|*.jpg;*.jpeg;*.png;*.bmp");
        #else
            Debug.LogWarning("File picker non supporté sur cette plateforme");
            yield break;
        #endif

        if (!string.IsNullOrEmpty(path))
        {
            yield return StartCoroutine(LoadImageFromPath(path));
        }
    }

    IEnumerator Open3DModelFilePicker()
    {
        string path = "";
        
        #if UNITY_EDITOR
            path = UnityEditor.EditorUtility.OpenFilePanel("Sélectionner un modèle 3D", "", "glb,gltf,obj,fbx");
        #elif UNITY_STANDALONE_WIN
            path = NativeFilePicker.Open3DModelDialog();
        #elif UNITY_STANDALONE_OSX
            path = OpenFileDialog("Sélectionner un modèle 3D", "Modèles 3D|*.glb;*.gltf;*.obj;*.fbx");
        #else
            Debug.LogWarning("File picker non supporté sur cette plateforme");
            yield break;
        #endif

        if (!string.IsNullOrEmpty(path))
        {
            selected3DModelPath = path;
            UpdateStatusText($"Modèle 3D sélectionné: {Path.GetFileName(path)}");
        }
        
        yield break;
    }

    IEnumerator LoadImageFromPath(string imagePath)
    {
        // Charger l'image depuis le chemin du fichier
        string fileUrl = "file://" + imagePath;
        UnityWebRequest www = UnityWebRequestTexture.GetTexture(fileUrl);
        
        yield return www.SendWebRequest();

        if (www.result == UnityWebRequest.Result.Success)
        {
            selectedImage = DownloadHandlerTexture.GetContent(www);
            selectedImagePath = imagePath;
            previewImage.texture = selectedImage;
            UpdateStatusText($"Image sélectionnée: {Path.GetFileName(imagePath)}");
        }
        else
        {
            Debug.LogError("Erreur lors du chargement de l'image: " + www.error);
            UpdateStatusText("Erreur lors du chargement de l'image");
        }
    }

    void OnSendClicked()
    {
        if (selectedImage == null)
        {
            Debug.LogWarning("Aucune image sélectionnée !");
            UpdateStatusText("Veuillez sélectionner une image");
            return;
        }

        string name = nameInput.text;
        string desc = descriptionInput.text;
        
        if (string.IsNullOrEmpty(name))
        {
            UpdateStatusText("Veuillez entrer un nom");
            return;
        }

        StartCoroutine(UploadImage(name, desc));
    }

    IEnumerator UploadImage(string name, string description)
    {
        UpdateStatusText("Envoi en cours...");
        
        byte[] imageBytes = selectedImage.EncodeToJPG();

        WWWForm form = new WWWForm();
        form.AddField("name", name);
        form.AddField("description", description);
        form.AddBinaryData("image", imageBytes, "unityimage.jpg", "image/jpeg");
        
        // Ajouter le modèle 3D s'il est sélectionné
        if (!string.IsNullOrEmpty(selected3DModelPath))
        {
            byte[] modelBytes = File.ReadAllBytes(selected3DModelPath);
            string fileName = Path.GetFileName(selected3DModelPath);
            string mimeType = GetMimeType(fileName);
            form.AddBinaryData("model_3d", modelBytes, fileName, mimeType);
        }

        UnityWebRequest www = UnityWebRequest.Post(uploadUrl, form);
        www.SetRequestHeader("Accept", "application/json");

        yield return www.SendWebRequest();

        if (www.result == UnityWebRequest.Result.Success)
        {
            Debug.Log("Fichiers envoyés avec succès !");
            Debug.Log("Réponse : " + www.downloadHandler.text);
            UpdateStatusText("Envoi réussi !");
            
            // Réinitialiser les sélections
            selectedImage = null;
            selected3DModelPath = null;
            previewImage.texture = null;
            nameInput.text = "";
            descriptionInput.text = "";
        }
        else
        {
            Debug.LogError("Envoi échoué : " + www.error);
            Debug.LogError("Réponse serveur : " + www.downloadHandler.text);
            UpdateStatusText("Erreur lors de l'envoi");
        }
    }

    void UpdateStatusText(string message)
    {
        if (statusText != null)
        {
            statusText.text = message;
        }
        Debug.Log(message);
    }

    string GetMimeType(string fileName)
    {
        string extension = Path.GetExtension(fileName).ToLower();
        switch (extension)
        {
            case ".glb":
                return "model/gltf-binary";
            case ".gltf":
                return "model/gltf+json";
            case ".obj":
                return "model/obj";
            case ".fbx":
                return "application/octet-stream";
            default:
                return "application/octet-stream";
        }
    }

    // Méthode pour ouvrir le file picker natif (Windows) - Fallback
    string OpenFileDialog(string title, string filter)
    {
        // Fallback pour les plateformes non supportées
        Debug.LogWarning("File picker natif non supporté sur cette plateforme. Utilisez l'éditeur Unity pour tester.");
        return "";
    }
}
