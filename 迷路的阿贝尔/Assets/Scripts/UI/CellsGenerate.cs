using System.Collections;
using System.Collections.Generic;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

public class CellsGenerate : MonoBehaviour
{
    public GameObject cellPrefab;
    public Transform cellRoot;
    [Range(0, 500)]
    public int cellNumber;
}

#if UNITY_EDITOR
[CustomEditor(typeof(CellsGenerate))]
public class CellsGenerateEditor : Editor
{
    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();
        CellsGenerate cellsGenerate = target as CellsGenerate;
        if (GUILayout.Button("Éú³É"))
        {
            int updateCellNumber = cellsGenerate.cellRoot.childCount - cellsGenerate.cellNumber;
            if (updateCellNumber == 0)
            {
                return;
            }
            else if (updateCellNumber > 0)
            {
                while (updateCellNumber > 0)
                {
                    DestroyImmediate(cellsGenerate.cellRoot.GetChild(cellsGenerate.cellNumber).gameObject);
                    updateCellNumber--;
                }
            }
            else
            {
                while (updateCellNumber < 0)
                {
                    Instantiate(cellsGenerate.cellPrefab, cellsGenerate.cellRoot);
                    updateCellNumber++;
                }
            }
        }
    }
}
#endif