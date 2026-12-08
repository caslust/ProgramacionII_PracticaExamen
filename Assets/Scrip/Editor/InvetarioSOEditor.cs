using UnityEngine;
using UnityEditor;

[CustomEditor(typeof(InvetarioSO))]
public class InvetarioSOEditor : Editor
{
    SerializedProperty _tipoEquipamiento;
    SerializedProperty _nombreObjeto;
    SerializedProperty _velocidadDeAttaque;
    SerializedProperty _danio;
    SerializedProperty _vidaExtra;

    private bool invetarioGrup = false;

    private void OnEnable()
    {
        _tipoEquipamiento = serializedObject.FindProperty("tipoEquipamiento");
        _nombreObjeto = serializedObject.FindProperty("nombreObjeto");
        _velocidadDeAttaque = serializedObject.FindProperty("velocidadDeAttaque");
        _danio = serializedObject.FindProperty("danio");
        _vidaExtra = serializedObject.FindProperty("vidaExtra");
    }

    public override void OnInspectorGUI()
    {
        serializedObject.Update();

        InvetarioSO targetreferencia = (InvetarioSO)target;

        EditorGUILayout.PropertyField(_tipoEquipamiento);

        invetarioGrup = EditorGUILayout.BeginFoldoutHeaderGroup(
            invetarioGrup, "Inventario");

        EditorGUILayout.EndFoldoutHeaderGroup();

        if (invetarioGrup)
        {
            EditorGUILayout.PropertyField(_nombreObjeto);

            // Mostrar variables del arma.
            if (targetreferencia.tipoEquipamiento == TipoEquipamiento.Arma)
            {
                EditorGUILayout.PropertyField(_velocidadDeAttaque);
                EditorGUILayout.PropertyField(_danio);
            }

            // Mostrar variables de la armadura.
            else if (targetreferencia.tipoEquipamiento == TipoEquipamiento.Armadura)
            {
                EditorGUILayout.PropertyField(_vidaExtra);
            }
        }

        serializedObject.ApplyModifiedProperties();
    }
}