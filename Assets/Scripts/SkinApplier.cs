using UnityEngine;

public class SkinApplier : MonoBehaviour
{
    public Texture2D[] skinTextures;     // Assign same textures as in SkinManager
    public Renderer playerRenderer;      // Drag the player's Renderer here

    void Start()
    {
        int selectedSkin = PlayerPrefs.GetInt("SelectedSkin", 0);
        ApplySkin(selectedSkin);
    }

    void ApplySkin(int index)
    {
        if (skinTextures.Length > 0 && playerRenderer != null && index < skinTextures.Length)
        {
            playerRenderer.material.mainTexture = skinTextures[index];
        }
    }
}
