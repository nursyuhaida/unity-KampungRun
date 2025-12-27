using UnityEngine;

public enum CollectibleType { Coin, Heart, Shield, Magnet }

public class Collectible : MonoBehaviour
{
    public CollectibleType type;
    public int value = 1;
}
