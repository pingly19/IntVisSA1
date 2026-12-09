using UnityEditor;
using UnityEditor.UI;

namespace Indigolay.StylizedFPSUI.Lite.Editor
{
    /// <summary>Inspector for <see cref="UIButton"/>: the regular Button inspector plus the state brushes and events.</summary>
    [CustomEditor(typeof(UIButton), true)]
    [CanEditMultipleObjects]
    public class UIButtonEditor : ButtonEditor
    {
        private SerializedProperty useBrushes, normalBrush, hoveredBrush, pressedBrush, disabledBrush;
        private SerializedProperty contentSlot, normalPadding, pressedPadding;
        private SerializedProperty onHovered, onUnhovered, onPressed, onReleased;

        protected override void OnEnable()
        {
            base.OnEnable();
            useBrushes = serializedObject.FindProperty("useBrushes");
            normalBrush = serializedObject.FindProperty("normalBrush");
            hoveredBrush = serializedObject.FindProperty("hoveredBrush");
            pressedBrush = serializedObject.FindProperty("pressedBrush");
            disabledBrush = serializedObject.FindProperty("disabledBrush");
            contentSlot = serializedObject.FindProperty("contentSlot");
            normalPadding = serializedObject.FindProperty("normalPadding");
            pressedPadding = serializedObject.FindProperty("pressedPadding");
            onHovered = serializedObject.FindProperty("onHovered");
            onUnhovered = serializedObject.FindProperty("onUnhovered");
            onPressed = serializedObject.FindProperty("onPressed");
            onReleased = serializedObject.FindProperty("onReleased");
        }

        public override void OnInspectorGUI()
        {
            base.OnInspectorGUI();
            serializedObject.Update();
            EditorGUILayout.Space();
            EditorGUILayout.LabelField("State Brushes", EditorStyles.boldLabel);
            EditorGUILayout.PropertyField(useBrushes);
            if (useBrushes.boolValue)
            {
                EditorGUILayout.PropertyField(normalBrush, true);
                EditorGUILayout.PropertyField(hoveredBrush, true);
                EditorGUILayout.PropertyField(pressedBrush, true);
                EditorGUILayout.PropertyField(disabledBrush, true);
            }
            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Content", EditorStyles.boldLabel);
            EditorGUILayout.PropertyField(contentSlot);
            EditorGUILayout.PropertyField(normalPadding, true);
            EditorGUILayout.PropertyField(pressedPadding, true);
            EditorGUILayout.Space();
            EditorGUILayout.PropertyField(onHovered);
            EditorGUILayout.PropertyField(onUnhovered);
            EditorGUILayout.PropertyField(onPressed);
            EditorGUILayout.PropertyField(onReleased);
            serializedObject.ApplyModifiedProperties();
        }
    }
}
