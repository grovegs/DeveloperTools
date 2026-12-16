using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace GroveGames.DeveloperTools.Unity.Editor.Tests
{
    public sealed class DeveloperToolsSettingsAssetTests
    {
        [Test]
        public void AssignLogo_CustomLogo_KeepsIt()
        {
            var settings = ScriptableObject.CreateInstance<UnityDeveloperToolsSettings>();
            var logo = new Texture2D(1, 1);
            var serialized = new SerializedObject(settings);
            serialized.FindProperty("_logo").objectReferenceValue = logo;
            serialized.ApplyModifiedPropertiesWithoutUndo();

            DeveloperToolsSettingsAsset.AssignLogo(settings);

            Assert.AreSame(logo, settings.Logo);
            Object.DestroyImmediate(settings);
            Object.DestroyImmediate(logo);
        }
    }
}
