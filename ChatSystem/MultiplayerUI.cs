using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Unity.Netcode;
using UnityEngine.UI;

public class MultiplayerUI : MonoBehaviour
{
    [Header("UI Elements")]
    [SerializeField] private Button hostBtn;
    [SerializeField] private Button joinBtn;
    [SerializeField] private GameObject menuPanel;

    void Awake()
    {
        AssignInputs();
    }

    void AssignInputs()
    {
        if (hostBtn == null || joinBtn == null) return;

        hostBtn.onClick.AddListener(() => {
            if (NetworkManager.Singleton != null)
            {
                NetworkManager.Singleton.StartHost();
                HideMenu();
            }
        });

        joinBtn.onClick.AddListener(() => {
            if (NetworkManager.Singleton != null)
            {
                NetworkManager.Singleton.StartClient();
                HideMenu();
            }
        });
    }

    void HideMenu()
    {
        if (menuPanel != null)
        {
            menuPanel.SetActive(false);
        }
    }
}