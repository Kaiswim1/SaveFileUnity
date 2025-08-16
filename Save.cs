using UnityEngine;
using System.IO;

public class StringSaver : MonoBehaviour
{
    string savePath;

    void Start()
    {
        savePath = Path.Combine(Application.persistentDataPath, "SaveFile.txt");
        Debug.Log("SAVE FILE PATH => " + savePath);

        // Append "goodbye" to the file
        Append("goodbye");

        // Read and print the whole file
        Debug.Log("File content: " + Load());
    }

    public void Append(string text)
    {
        File.AppendAllText(savePath, text);
    }

    public string Load()
    {
        return File.Exists(savePath) ? File.ReadAllText(savePath) : "";
    }
}
