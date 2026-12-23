using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using Steamworks;
using Mirror;
using UnityEngine.InputSystem;

public class ChatManager : MonoBehaviour
{
    public static ChatManager Singleton;

    [SerializeField] private ChatMessage chatMessagePrefab;
    [SerializeField] private RectTransform chatContent;
    [SerializeField] private TMP_InputField chatInput;

    void Awake()
    {
        Singleton = this;
    }

    void Start()
    {
        if (chatInput != null)
        {
            chatInput.onSubmit.AddListener(OnInputSubmit);
            chatInput.gameObject.SetActive(false);
        }
    }

    public void OuvrirChat()
    {
        if (chatInput == null || chatInput.gameObject.activeSelf) return;

        if (UnityEngine.EventSystems.EventSystem.current != null &&
            UnityEngine.EventSystems.EventSystem.current.currentSelectedGameObject != null &&
            UnityEngine.EventSystems.EventSystem.current.currentSelectedGameObject.GetComponent<TMP_InputField>() != null)
        {
            return;
        }

        chatInput.gameObject.SetActive(true);
        chatInput.Select();
        chatInput.ActivateInputField();

        if (PlayerController.Instance != null)
        {
            PlayerInput pInput = PlayerController.Instance.GetComponent<PlayerInput>();
            if (pInput != null)
            {
                pInput.actions.FindActionMap("Player")?.Disable();
            }
        }
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void FermerChat()
    {
        if (chatInput == null) return;

        chatInput.text = "";
        chatInput.gameObject.SetActive(false);

        if (PlayerController.Instance != null)
        {
            PlayerInput pInput = PlayerController.Instance.GetComponent<PlayerInput>();
            if (pInput != null)
            {
                pInput.actions.FindActionMap("Player")?.Enable();
            }
        }

        if (!PlayerController.isBookOpen)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }

    void OnInputSubmit(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            FermerChat();
            return;
        }

        string steamName = "Joueur";
        if (SteamManager.Initialized)
        {
            steamName = SteamFriends.GetPersonaName();
        }

        SendChatMessage(text, steamName);
        FermerChat();
    }

    public void SendChatMessage(string _message, string _fromWho = null)
    {
        string fullMessage = _fromWho + " > " + _message;

        if (NetworkClient.active)
        {
            NetworkClient.Send(new ChatMessageMessage { message = fullMessage });
        }
    }

    public void OnReceiveMessageFromServer(string message)
    {
        if (chatMessagePrefab == null || chatContent == null) return;

        ChatMessage CM = Instantiate(chatMessagePrefab, chatContent);
        CM.transform.localScale = Vector3.one;
        CM.SetText(message);

        Canvas.ForceUpdateCanvases();
    }
}

public struct ChatMessageMessage : NetworkMessage
{
    public string message;
}