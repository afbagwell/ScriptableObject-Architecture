using System.IO;
using NUnit.Framework;
using ScriptableObjectArchitecture.Editor;
using UnityEditor;
using UnityEngine;

namespace ScriptableObjectArchitecture.Tests
{
    // Fix 6: templates are found through the AssetDatabase, and the output folder setting is read
    // on every Generate call instead of once per script reload.
    public class CodeGeneratorTests
    {
        private const string TempFolderName = "SOA_CodeGenTestTemp";
        private const string TempFolder = "Assets/" + TempFolderName;

        private SOArchitecture_Settings _settings;
        private string _oldDirectory;
        private bool _oldAllowOverwrite;

        [SetUp]
        public void SetUp()
        {
            AssetDatabase.CreateFolder("Assets", TempFolderName);

            // Use the project's settings asset if it has one; otherwise make a temporary one, so the
            // test doesn't leave a new settings asset at the root of Assets.
            if (AssetDatabase.FindAssets("t:SOArchitecture_Settings").Length == 0)
                AssetDatabase.CreateAsset(ScriptableObject.CreateInstance<SOArchitecture_Settings>(), TempFolder + "/Settings.asset");

            _settings = SOArchitecture_Settings.Instance;
            _oldDirectory = _settings.CodeGenerationTargetDirectory;
            _oldAllowOverwrite = _settings.CodeGenerationAllowOverwrite;
            _settings.CodeGenerationAllowOverwrite = false;
        }

        [TearDown]
        public void TearDown()
        {
            if (_settings != null)
            {
                _settings.CodeGenerationTargetDirectory = _oldDirectory;
                _settings.CodeGenerationAllowOverwrite = _oldAllowOverwrite;
            }

            // Generated files were written with File IO and never imported, so remove them from disk too.
            AssetDatabase.DeleteAsset(TempFolder);
            string fullPath = Path.Combine(Application.dataPath, TempFolderName);
            if (Directory.Exists(fullPath))
                Directory.Delete(fullPath, true);
            File.Delete(fullPath + ".meta");
        }

        [Test]
        public void Generate_UsesTemplate_AndCurrentOutputFolder()
        {
            GenerateIntCollectionInto(TempFolderName + "/First");
            GenerateIntCollectionInto(TempFolderName + "/Second");
        }

        private static void GenerateIntCollectionInto(string targetDirectory)
        {
            SOArchitecture_Settings.Instance.CodeGenerationTargetDirectory = targetDirectory;

            var types = new bool[SO_CodeGenerator.TYPE_COUNT];
            types[3] = true; // Collection

            // "int" in its own namespace, so the file compiles even if Unity happens to import it.
            SO_CodeGenerator.Generate(new SO_CodeGenerator.Data
            {
                Types = types,
                TypeName = "int",
                MenuName = "SOA Code Gen Test",
                Namespace = "SOACodeGenTest",
                Order = 0,
            });

            string file = Path.Combine(Application.dataPath, targetDirectory, "Collections", "IntCollection.cs");
            Assert.IsTrue(File.Exists(file), "Expected generated file at " + file);
            StringAssert.Contains("public class IntCollection : Collection<int>", File.ReadAllText(file));
        }
    }
}
