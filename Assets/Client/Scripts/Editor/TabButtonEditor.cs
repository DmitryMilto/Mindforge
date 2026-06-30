using UnityEditor;
using UnityEditor.UI;


/// <summary>
///   <para>Custom Editor for the Button Component.</para>
/// </summary>
[CustomEditor(typeof(UI.TabButton), true)]
[CanEditMultipleObjects]
public class TabButtonEditor : ButtonEditor
{
    private SerializedProperty m_ButtonTitleProperty;
    private SerializedProperty m_ButtonBgProperty;
    private SerializedProperty m_ButtonShadowProperty;
    private SerializedProperty m_ButtonBadgeProperty;

    private SerializedProperty m_NormalTextColorProperty;
    private SerializedProperty m_HighlightedTextColorProperty;
    private SerializedProperty m_DisabledTextColorProperty;
    private SerializedProperty m_NormalBgColorProperty;
    private SerializedProperty m_HighlightedBgColorProperty;
    private SerializedProperty m_DisabledBgColorProperty;


    protected override void OnEnable()
    {
        base.OnEnable();
        this.m_ButtonTitleProperty = this.serializedObject.FindProperty("_buttonTitle");
        this.m_ButtonBgProperty = this.serializedObject.FindProperty("_bg");
        this.m_ButtonShadowProperty = this.serializedObject.FindProperty("_shadow");
        this.m_ButtonBadgeProperty = this.serializedObject.FindProperty("_badge");

        this.m_NormalTextColorProperty = this.serializedObject.FindProperty("_normalTextColor");
        this.m_HighlightedTextColorProperty = this.serializedObject.FindProperty("_highlightedTextColor");
        this.m_DisabledTextColorProperty = this.serializedObject.FindProperty("_disabledTextColor");
        this.m_NormalBgColorProperty = this.serializedObject.FindProperty("_normalBgColor");
        this.m_HighlightedBgColorProperty = this.serializedObject.FindProperty("_highlightedBgColor");
        this.m_DisabledBgColorProperty = this.serializedObject.FindProperty("_disabledBgColor");
    }

    /// <summary>
    ///   <para>See Editor.OnInspectorGUI.</para>
    /// </summary>
    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();
        EditorGUILayout.Space();
        this.serializedObject.Update();
        EditorGUILayout.PropertyField(this.m_ButtonTitleProperty);
        EditorGUILayout.PropertyField(this.m_ButtonBgProperty);
        EditorGUILayout.PropertyField(this.m_ButtonShadowProperty);
        EditorGUILayout.PropertyField(this.m_ButtonBadgeProperty);

        EditorGUILayout.PropertyField(this.m_NormalTextColorProperty);
        EditorGUILayout.PropertyField(this.m_HighlightedTextColorProperty);
        EditorGUILayout.PropertyField(this.m_DisabledTextColorProperty);
        EditorGUILayout.PropertyField(this.m_NormalBgColorProperty);
        EditorGUILayout.PropertyField(this.m_HighlightedBgColorProperty);
        EditorGUILayout.PropertyField(this.m_DisabledBgColorProperty);
        
        this.serializedObject.ApplyModifiedProperties();
    }
}