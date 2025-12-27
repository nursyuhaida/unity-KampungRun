using UnityEngine;

public class SkinManager : MonoBehaviour
{
    public Texture2D[] skinTextures;   // Assign your PNG textures in Inspector
    public Renderer playerRenderer;    // Drag the Player's Renderer here

    private int currentSkinIndex = 0;
    private const string skinKey = "SelectedSkin"; // PlayerPrefs key

    void Start()
    {
        currentSkinIndex = PlayerPrefs.GetInt(skinKey, 0); // Load saved skin or default to 0
        ApplySkin(currentSkinIndex);
    }

    public void ChangeSkin()
    {
        currentSkinIndex = (currentSkinIndex + 1) % skinTextures.Length;
        PlayerPrefs.SetInt(skinKey, currentSkinIndex); // Save selected skin
        PlayerPrefs.Save();
        ApplySkin(currentSkinIndex);
    }

    void ApplySkin(int index)
    {
        if (skinTextures.Length > 0 && playerRenderer != null && index < skinTextures.Length)
        {
            playerRenderer.material.mainTexture = skinTextures[index];
        }
    }
}
