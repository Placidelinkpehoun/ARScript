using System.Collections.Generic;

[System.Serializable]
public class ARAssetDatabase
{
    public List<ARAssetData> assets = new();

    public ARAssetDatabase(List<ARAssetData> list)
    {
        assets = list;
    }
}
