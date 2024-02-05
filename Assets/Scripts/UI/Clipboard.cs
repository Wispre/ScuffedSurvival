using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Clipboard : MonoBehaviour
{
    [SerializeField] private TMP_Text lobbyCode; 

    public void CopyToClipboard()
    {
        GUIUtility.systemCopyBuffer = lobbyCode.text.ToString();
    }
}
