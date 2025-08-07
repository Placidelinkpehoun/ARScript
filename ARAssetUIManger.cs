using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.IO;

public class ARAssetUIManager : MonoBehaviour
{
    [Header("UI Elements")]
    public Button selectImageButton;
    public Button selectModelButton;
    public Button saveButton;
    public Transform assetListContainer;
    public GameObject assetListItemPrefab;

    [Header("Preview")]
    public RawImage imagePreview;
    public TextMeshProUGUI modelNameText;

    private Texture2D selectedImage;
    private GameObject selectedModelPrefab;

    private List<ARAssetData> assetDatabase = new();

    private string savePath => Path.Combine(Application.persistentDataPath, "assets.json");

    void Start()
    {
        selectImageButton.onClick.AddListener(OnSelectImage);
        selectModelButton.onClick.AddListener(OnSelectModel);
        saveButton.onClick.AddListener(SaveAsset);

        LoadDatabase();
        RefreshList();
    }

    void OnSelectImage()
    {
        Debug.Log("Sélection d'image simulée.");
        // Simulation : charger un fichier depuis Resources
        selectedImage = Resources.Load<Texture2D>("sample_image");
        imagePreview.texture = selectedImage;
    }

    void OnSelectModel()
    {
        Debug.Log("Sélection de modèle simulée.");
        selectedModelPrefab = Resources.Load<GameObject>("sample_model");
        modelNameText.text = selectedModelPrefab != null ? selectedModelPrefab.name : "Aucun";
    }

    void SaveAsset()
    {
        if (selectedImage == null || selectedModelPrefab == null)
        {
            Debug.LogWarning("Image ou modèle manquant !");
            return;
        }

        ARAssetData asset = new()
        {
            imageName = selectedImage.name,
            modelName = selectedModelPrefab.name
        };

        assetDatabase.Add(asset);
        SaveDatabase();
        RefreshList();
    }

    void SaveDatabase()
    {
        string json = JsonUtility.ToJson(new ARAssetDatabase(assetDatabase), true);
        File.WriteAllText(savePath, json);
        Debug.Log("Base enregistrée : " + savePath);
    }

    void LoadDatabase()
    {
        if (File.Exists(savePath))
        {
            string json = File.ReadAllText(savePath);
            ARAssetDatabase db = JsonUtility.FromJson<ARAssetDatabase>(json);
            assetDatabase = db.assets;
        }
    }

    void RefreshList()
    {
        foreach (Transform child in assetListContainer)
            Destroy(child.gameObject);

        foreach (var asset in assetDatabase)
        {
            GameObject go = Instantiate(assetListItemPrefab, assetListContainer);
            go.GetComponentInChildren<TextMeshProUGUI>().text = $"📘 {asset.imageName} → 📦 {asset.modelName}";
        }
    }
}
