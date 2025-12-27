using UnityEngine;

public class PlayerCollectibles : MonoBehaviour
{
    private GameHUD gameHUD;
    private PlayerMovement playerMovement;

    private float magnetTimer = 0f;
    public float magnetDuration = 10f;
    public float magnetRadius = 5f;

    // 🎵 Sound clips
    public AudioClip coinSound;
    public AudioClip heartSound;
    public AudioClip shieldSound;
    public AudioClip magnetSound;

    private AudioSource audioSource;

    void Start()
    {
        gameHUD = FindObjectOfType<GameHUD>();
        playerMovement = GetComponent<PlayerMovement>();
        audioSource = GetComponent<AudioSource>();

        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }
    }

    void Update()
    {
        if (magnetTimer > 0)
        {
            magnetTimer -= Time.deltaTime;
            AttractCoins();
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Collectible"))
        {
            Collectible item = other.GetComponent<Collectible>();
            if (item != null)
            {
                switch (item.type)
                {
                    case CollectibleType.Coin:
                        gameHUD.AddCoin(item.value);
                        PlaySound(coinSound);
                        break;

                    case CollectibleType.Heart:
                        if (gameHUD.GetCurrentLives() < gameHUD.maxLives)
                        {
                            gameHUD.GainLife();
                            PlaySound(heartSound);
                        }
                        else
                        {
                            return;
                        }
                        break;

                    case CollectibleType.Shield:
                        playerMovement.ActivateInvincibility(10f);
                        PlaySound(shieldSound);
                        break;

                    case CollectibleType.Magnet:
                        magnetTimer = magnetDuration;
                        PlaySound(magnetSound);
                        break;
                }

                Destroy(other.gameObject);
            }
        }
    }

    void AttractCoins()
    {
    Collider[] hits = Physics.OverlapSphere(transform.position, magnetRadius);
    float suctionSpeed = playerMovement.forwardSpeed * 2.5f; // Adjust multiplier for desired pull speed

    foreach (var hit in hits)
    {
        Collectible c = hit.GetComponent<Collectible>();
        if (c != null && c.type == CollectibleType.Coin)
        {
            hit.transform.position = Vector3.MoveTowards(
                hit.transform.position,
                transform.position,
                suctionSpeed * Time.deltaTime
            );
        }
    }
    }


    void PlaySound(AudioClip clip)
    {
        if (clip != null && audioSource != null)
        {
            audioSource.PlayOneShot(clip);
        }
    }
}
