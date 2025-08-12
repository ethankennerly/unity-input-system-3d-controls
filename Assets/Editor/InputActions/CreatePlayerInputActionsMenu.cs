using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;

namespace EthanKennerly.InputSystem3DControls
{

    public static class CreatePlayerInputActionsMenu
    {
        private const string _defaultMapName = "Player";
        private const string _menuRoot = "Assets/Create/Input Actions/";

        [MenuItem(_menuRoot + "Move Action", priority = 10)]
        public static void CreateMoveActionAsset()
        {
            string path = GetTargetPath("Player_Move.inputactions");
            if (string.IsNullOrEmpty(path))
            {
                return;
            }

            var asset = ScriptableObject.CreateInstance<InputActionAsset>();
            var map = new InputActionMap(_defaultMapName);

            var move = map.AddAction(name: "Move", type: InputActionType.Value);
            move.expectedControlType = "Vector2";

            move.AddCompositeBinding("2DVector")
                .With("Up", "<Keyboard>/w")
                .With("Down", "<Keyboard>/s")
                .With("Left", "<Keyboard>/q")
                .With("Right", "<Keyboard>/e");

            move.AddBinding("<Gamepad>/leftStick")
                .WithProcessor("stickDeadzone(min=0.15,max=0.95)");

            asset.AddActionMap(map);

            SaveInputActionsAsset(asset, path);
        }

        [MenuItem(_menuRoot + "Create Turn Action", priority = 11)]
        public static void CreateTurnActionAsset()
        {
            string path = GetTargetPath("Player_Turn.inputactions");
            if (string.IsNullOrEmpty(path))
            {
                return;
            }

            var asset = ScriptableObject.CreateInstance<InputActionAsset>();
            var map = new InputActionMap(_defaultMapName);

            var turn = map.AddAction(name: "Turn", type: InputActionType.Value);
            turn.expectedControlType = "Axis";

            turn.AddCompositeBinding("1DAxis")
                .With("Negative", "<Keyboard>/a")
                .With("Positive", "<Keyboard>/d");

            turn.AddBinding("<Mouse>/delta/x")
                .WithProcessor("scale(factor=0.1)");

            turn.AddBinding("<Gamepad>/rightStick/x")
                .WithProcessor("stickDeadzone(min=0.2,max=0.95)");

            asset.AddActionMap(map);

            SaveInputActionsAsset(asset, path);
        }

        private static string GetTargetPath(string suggestedFileNameWithExt)
        {
            string folder = "Assets";
            if (Selection.activeObject != null)
            {
                string selectedPath = AssetDatabase.GetAssetPath(Selection.activeObject);
                if (AssetDatabase.IsValidFolder(selectedPath))
                {
                    folder = selectedPath;
                }
                else if (!string.IsNullOrEmpty(selectedPath))
                {
                    folder = Path.GetDirectoryName(selectedPath)?.Replace("\\", "/");
                }
            }

            string proposed = AssetDatabase.GenerateUniqueAssetPath($"{folder}/{suggestedFileNameWithExt}");
            string defaultNameNoExt = Path.GetFileNameWithoutExtension(proposed);
            string extension = Path.GetExtension(proposed).TrimStart('.');

            string path = EditorUtility.SaveFilePanelInProject(
                "Create Input Actions Asset",
                defaultNameNoExt,
                string.IsNullOrEmpty(extension) ? "inputactions" : extension,
                "Choose a location for the new Input Actions asset."
            );

            return path;
        }

        private static void SaveInputActionsAsset(InputActionAsset asset, string path)
        {
            string ext = Path.GetExtension(path).ToLowerInvariant();

            if (ext == ".inputactions")
            {
                // Serialize to JSON, write file, and import so the custom importer kicks in.
                Directory.CreateDirectory(Path.GetDirectoryName(path));
                asset.name = Path.GetFileNameWithoutExtension(path);

                string json = asset.ToJson();
                File.WriteAllText(path, json);

                // Clean up the temporary ScriptableObject to avoid leaving an unsaved instance.
                Object.DestroyImmediate(asset);

                AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
                EditorUtility.FocusProjectWindow();

                var imported = AssetDatabase.LoadAssetAtPath<InputActionAsset>(path);
                Selection.activeObject = imported;
            }
            else
            {
                // Fall back to a regular .asset (binary) ScriptableObject.
                string safePath = Path.ChangeExtension(path, ".asset");
                AssetDatabase.CreateAsset(asset, safePath);
                AssetDatabase.SaveAssets();
                AssetDatabase.Refresh();
                EditorUtility.FocusProjectWindow();
                Selection.activeObject = asset;
            }
        }
    }
}