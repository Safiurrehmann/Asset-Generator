using UnityEditor;
using UnityEngine;

public class TextBoxWindow : EditorWindow
{
    private string userInput = "";

    [MenuItem("Window/My Textbox Window")]
    public static void ShowWindow()
    {
        GetWindow<TextBoxWindow>("My Textbox");
    }

    private void OnGUI()
    {
        GUILayout.Label("Enter something:", EditorStyles.boldLabel);
        userInput = EditorGUILayout.TextField("Text:", userInput);
    }
}
