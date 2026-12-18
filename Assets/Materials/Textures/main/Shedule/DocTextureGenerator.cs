using System.IO;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

public class DocTextureGenerator : MonoBehaviour
{
#if UNITY_EDITOR
    [MenuItem("Tools/Generate Absurd Docs")]
    public static void Generate()
    {
        string dir = "Assets/Textures/main";
        if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);

        // Создаем 3 заготовки нужного формата 512x724 с зерном старой бумаги
        CreatePaper(dir + "/Doc_Schedule.png", new Color(0.92f, 0.90f, 0.85f), new Color(0.15f, 0.15f, 0.15f));
        CreatePaper(dir + "/Doc_Debts.png", new Color(0.94f, 0.88f, 0.84f), new Color(0.65f, 0.10f, 0.10f));
        CreatePaper(dir + "/Doc_Session.png", new Color(0.89f, 0.91f, 0.93f), new Color(0.10f, 0.18f, 0.35f));

        AssetDatabase.Refresh();
        Debug.Log("Текстуры бланков созданы в " + dir);
    }

    static void CreatePaper(string path, Color paperColor, Color borderColor)
    {
        int w = 512, h = 724;
        Texture2D tex = new Texture2D(w, h);
        for (int y = 0; y < h; y++)
        {
            for (int x = 0; x < w; x++)
            {
                bool isBorder = (x > 20 && x < w - 20 && y > 20 && y < h - 20) &&
                                (x < 26 || x > w - 26 || y < 26 || y > h - 26 || (y > h - 115 && y < h - 111));
                float noise = Random.Range(-0.04f, 0.04f);
                Color c = isBorder ? borderColor : new Color(paperColor.r + noise, paperColor.g + noise, paperColor.b + noise);
                tex.SetPixel(x, y, c);
            }
        }
        tex.Apply();
        File.WriteAllBytes(path, tex.EncodeToPNG());
    }
#endif
}
