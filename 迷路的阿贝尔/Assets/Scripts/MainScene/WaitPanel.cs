using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WaitPanel : MonoBehaviour
{
    private void Update()
    {
        if (Input.anyKeyDown)
        {
            Destroy(gameObject);
            PanelManager.Instance.DisplayPanel(Panel.MainPanel);
        }
    }
}