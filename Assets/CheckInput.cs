using UnityEditor;
using UnityEngine;

public static class CreateJoyAxes
{
    [MenuItem("Tools/Create Joystick Debug Axes")]
    static void Create()
    {
        var asset = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/InputManager.asset")[0];
        var so = new SerializedObject(asset);
        var axes = so.FindProperty("m_Axes");

        for (int i = 1; i <= 10; i++)
        {
            axes.arraySize++;
            var a = axes.GetArrayElementAtIndex(axes.arraySize - 1);
            a.FindPropertyRelative("m_Name").stringValue = "JoyAxis" + i;
            a.FindPropertyRelative("descriptiveName").stringValue = "";
            a.FindPropertyRelative("descriptiveNegativeName").stringValue = "";
            a.FindPropertyRelative("negativeButton").stringValue = "";
            a.FindPropertyRelative("positiveButton").stringValue = "";
            a.FindPropertyRelative("altNegativeButton").stringValue = "";
            a.FindPropertyRelative("altPositiveButton").stringValue = "";
            a.FindPropertyRelative("gravity").floatValue = 0f;
            a.FindPropertyRelative("dead").floatValue = 0.2f;
            a.FindPropertyRelative("sensitivity").floatValue = 1f;
            a.FindPropertyRelative("snap").boolValue = false;
            a.FindPropertyRelative("invert").boolValue = false;
            a.FindPropertyRelative("type").intValue = 2;        // Joystick Axis
            a.FindPropertyRelative("axis").intValue = i - 1;    // 0 = 1st axis
            a.FindPropertyRelative("joyNum").intValue = 0;      // all joysticks
        }
        so.ApplyModifiedProperties();
        Debug.Log("Created JoyAxis1..JoyAxis10");
    }
}