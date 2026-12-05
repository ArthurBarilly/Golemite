using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Steamworks;

public class PlayerListItem : MonoBehaviour
{
    public string PlayerName;
    public int ConnectionID;
    public ulong PlayerSteamID;
    private bool AvatarReceived;

    [Header("UI Elements")]
    public Text PlayerNameText;
    public RawImage PlayerIcon;
    public RawImage CharacterIcon;
    public Text PlayerReadyText;
    public bool Ready;

    [Header("Sprites des persos")]
    public Sprite[] characterSprites;

    protected Callback<AvatarImageLoaded_t> ImageLoaded;

    public void ChangeReadyStatus()
    {
        if(Ready)
        {
            PlayerReadyText.text = "Ready";
            PlayerReadyText.color = Color.green;
            if (CharacterIcon != null)
            {
                CharacterIcon.color = new Color(1f, 1f, 1f, 0.9f);
            }
        }
        else
        {
            PlayerReadyText.text = "Unready";
            PlayerReadyText.color = Color.red;
            if (CharacterIcon != null)
            {
                CharacterIcon.color = new Color(0.6f, 0.6f, 0.6f, 0.5f);
            }
        }
    }

    public void UpdateCharacterIcon(int characterIndex)
    {
        if (CharacterIcon != null && characterSprites != null && characterSprites.Length > 0)
        {
            if (characterIndex >= 0 && characterIndex < characterSprites.Length)
            {
                CharacterIcon.texture = characterSprites[characterIndex].texture;
            }
        }
    }

    private void Start()
    {
        ImageLoaded = Callback<AvatarImageLoaded_t>.Create(OnImageLoaded);
    }

    public void SetPlayerValue()
    {
        PlayerNameText.text = PlayerName;
        ChangeReadyStatus();
        if (!AvatarReceived)
        {
            GetPlayerIcon();
            AvatarReceived = true;
        }
    }

    void GetPlayerIcon()
    {
        int ImageID = SteamFriends.GetLargeFriendAvatar(new CSteamID(PlayerSteamID));
        if(ImageID == -1) { return; }
        PlayerIcon.texture = GetSteamImageAsTexture(ImageID);

    }

    private void OnImageLoaded(AvatarImageLoaded_t callback)
    {
        if (callback.m_steamID.m_SteamID == PlayerSteamID)
        {
            if(callback.m_steamID.m_SteamID == PlayerSteamID)
            {
                PlayerIcon.texture = GetSteamImageAsTexture(callback.m_iImage);

            }
            else
            {
                return;
            }
        }
    }

    private Texture2D GetSteamImageAsTexture(int iImage)
    {
        Texture2D texture = null;
        bool isValid = SteamUtils.GetImageSize(iImage, out uint width, out uint height);
        if (isValid)
        {
            byte[] image = new byte[width * height * 4];

            isValid = SteamUtils.GetImageRGBA(iImage, image, (int)(width * height * 4));
            if (isValid)
            {
                texture = new Texture2D((int)width, (int)height, TextureFormat.RGBA32, false, true);
                texture.LoadRawTextureData(image);
                texture.Apply();
            }
        }
        return texture;
    }
}

