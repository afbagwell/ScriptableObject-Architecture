using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace ScriptableObjectArchitecture.Editor
{
    public static class SO_CodeGenerator
    {
        public const int TYPE_COUNT = 6;

        public struct Data
        {
            public bool[] Types;
            public string TypeName;
            public string MenuName;
            public string Namespace;
            public int Order;
        }

        private static string[] _templateNames = new string[TYPE_COUNT]
        {
            "GameEventListenerTemplate",
            "GameEventTemplate",
            "ReferenceTemplate",
            "CollectionTemplate",
            "UnityEventTemplate",
            "VariableTemplate",
        };

        private static string[] _targetFileNames = new string[TYPE_COUNT]
        {
            "{0}GameEventListener.cs",
            "{0}GameEvent.cs",
            "{0}Reference.cs",
            "{0}Collection.cs",
            "{0}UnityEvent.cs",
            "{0}Variable.cs",
        };

        private static string[] _targetSubdirectories = new string[TYPE_COUNT]
        {
            "/Events/Listeners",
            "/Events/Game Events",
            "/References",
            "/Collections",
            "/Events/Responses",
            "/Variables",
        };

        private static string[,] _replacementStrings = null;

        private static string TypeName { get { return _replacementStrings[1, 1]; } }

        public static void Generate(Data data)
        {
            _replacementStrings = new string[5, 2]
            {
            { "$TYPE$", data.TypeName },
            { "$TYPE_NAME$", CapitalizeFirstLetter(data.TypeName) },
            { "$MENU_NAME$", data.MenuName },
            { "$ORDER$", data.Order.ToString() },
            { "$NAMESPACE$", data.Namespace}
            };

            for (int i = 0; i < TYPE_COUNT; i++)
            {
                if (data.Types[i])
                {
                    GenerateScript(i);
                }
            }
        }
        private static void GenerateScript(int index)
        {
            string templatePath = FindTemplatePath(_templateNames[index]);
            if (templatePath == null)
            {
                Debug.LogError("Couldn't find code generation template " + _templateNames[index]);
                return;
            }

            string targetFilePath = GetTargetFilePath(index);
            string contents = GetScriptContents(templatePath);

            if (File.Exists(targetFilePath) && !SOArchitecture_Settings.Instance.CodeGenerationAllowOverwrite)
            {
                Debug.Log("Cannot create file at " + targetFilePath + " because a file already exists, and overwrites are disabled");
                return;
            }

            Debug.Log("Creating " + targetFilePath);

            Directory.CreateDirectory(Path.GetDirectoryName(targetFilePath));
            File.WriteAllText(targetFilePath, contents);
        }
        private static string FindTemplatePath(string templateName)
        {
            // FindAssets matches names by substring ("GameEventTemplate" also finds
            // "GameEventListenerTemplate"), so keep only the exact file name.
            foreach (string guid in AssetDatabase.FindAssets(templateName))
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                if (Path.GetFileName(path) == templateName)
                    return path;
            }

            return null;
        }
        private static string GetScriptContents(string templatePath)
        {
            // GetFullPath also resolves "Packages/..." paths when the library is installed as a package.
            string templateContent = File.ReadAllText(Path.GetFullPath(templatePath));

            string output = templateContent;

            for (int i = 0; i < _replacementStrings.GetLength(0); i++)
            {
                output = output.Replace(_replacementStrings[i, 0], _replacementStrings[i, 1]);
            }

            return output;
        }
        private static string GetTargetFilePath(int index)
        {
            // Read the setting on every call, so a changed output folder applies right away.
            return Application.dataPath + "/" + SOArchitecture_Settings.Instance.CodeGenerationTargetDirectory
                + _targetSubdirectories[index] + "/" + string.Format(_targetFileNames[index], TypeName);
        }
        private static string CapitalizeFirstLetter(string input)
        {
            return input.First().ToString().ToUpper() + input.Substring(1);
        }
    }
}