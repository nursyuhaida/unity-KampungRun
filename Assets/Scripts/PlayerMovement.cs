using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;

public class PlayerMovement : MonoBehaviour
{
    private GameHUD gameHUD;
    private CharacterController controller;
    private Animator animator;

    private bool isGameOver = false;

    // Post-hit invincibility
    private bool isHitInvincible = false;
    private float hitInvincibleTimer = 0f;
    public float hitInvincibleDuration = 0.75f;

    // Shield
    private bool isShieldActive = false;
    public GameObject shieldEffect;

    public float forwardSpeed = 8f;
    public float laneDistance = 3f;
    public float jumpForce = 8f;
    public float gravity = -20f;

    private int currentLane = 1;
    private float verticalVelocity;

    private bool isSliding = false;
    public float slideDuration = 1f;
    private float slideTimer = 0f;

    private float originalHeight;
    private Vector3 originalCenter;
    public float slideHeight = 0.5f;

    private GameOverManager gameOverManager;

    // Speed Increase
    public float speedIncreaseAmount = 1f;
    public float speedIncreaseDistance = 5f;
    private float lastDistanceCheckpoint = 0f;

    void Start()
    {
        gameHUD = FindObjectOfType<GameHUD>();
        controller = GetComponent<CharacterController>();
        animator = GetComponent<Animator>();

        originalHeight = controller.height;
        originalCenter = controller.center;
        gameOverManager = FindObjectOfType<GameOverManager>();
    }

    void Update()
    {
        if (isGameOver) return;

        if (isHitInvincible)
        {
            hitInvincibleTimer -= Time.deltaTime;
            if (hitInvincibleTimer <= 0f)
                isHitInvincible = false;
        }

        if (gameHUD != null)
        {
            float currentDistance = gameHUD.GetDistance();
            if (currentDistance >= lastDistanceCheckpoint + speedIncreaseDistance)
            {
                forwardSpeed += speedIncreaseAmount;
                lastDistanceCheckpoint = currentDistance;
            }
        }

        if (Input.GetKeyDown(KeyCode.LeftArrow))
            currentLane = Mathf.Max(0, currentLane - 1);
        if (Input.GetKeyDown(KeyCode.RightArrow))
            currentLane = Mathf.Min(2, currentLane + 1);
        if (Input.GetKeyDown(KeyCode.I))
        {
        ActivateInvincibility(1000f);  // 60 seconds = 1 minute
        }

        Vector3 targetPosition = transform.position.z * Vector3.forward;
        if (currentLane == 0) targetPosition += Vector3.left * laneDistance;
        else if (currentLane == 2) targetPosition += Vector3.right * laneDistance;

        Vector3 move = Vector3.zero;
        move.z = forwardSpeed;

        float diffX = targetPosition.x - transform.position.x;
        move.x = diffX * 10;

        if (controller.isGrounded)
        {
            verticalVelocity = -1;

            if (Input.GetKeyDown(KeyCode.UpArrow) && !isSliding)
            {
                verticalVelocity = jumpForce;
                animator.SetTrigger("Jump");
            }

            if (Input.GetKeyDown(KeyCode.DownArrow) && !isSliding)
            {
                StartSlide();
            }
        }
        else
        {
            verticalVelocity += gravity * Time.deltaTime;
        }

        move.y = verticalVelocity;
        controller.Move(move * Time.deltaTime);

        if (isSliding)
        {
            slideTimer -= Time.deltaTime;
            if (slideTimer <= 0f)
                EndSlide();
        }

        animator.SetFloat("Speed", forwardSpeed);
    }

    void StartSlide()
    {
        if (!controller.isGrounded) return;

        isSliding = true;
        slideTimer = slideDuration;
        controller.height = slideHeight;
        controller.center = new Vector3(originalCenter.x, slideHeight / 2f, originalCenter.z);
        animator.SetBool("isSliding", true);
    }

    void EndSlide()
    {
        isSliding = false;
        controller.height = originalHeight;
        controller.center = originalCenter;
        animator.SetBool("isSliding", false);
    }

    void OnControllerColliderHit(ControllerColliderHit hit)
    {
        if (hit.collider.CompareTag("obstacle") && !isGameOver)
        {
            if (isShieldActive)
                return;

            if (isHitInvincible)
                return;

            if (gameHUD != null && gameHUD.LoseLife())
            {
                isGameOver = true;
                forwardSpeed = 0;
                animator.SetFloat("Speed", 0);

                if (gameOverManager != null)
                    gameOverManager.ShowGameOver();
            }

            isHitInvincible = true;
            hitInvincibleTimer = hitInvincibleDuration;
        }
    }

    public void ActivateInvincibility(float duration)
    {
        StartCoroutine(ShieldRoutine(duration));
    }

    private IEnumerator ShieldRoutine(float duration)
    {
        isShieldActive = true;

        if (shieldEffect != null)
            shieldEffect.SetActive(true);

        Physics.IgnoreLayerCollision(gameObject.layer, LayerMask.NameToLayer("Obstacle"), true);

        yield return new WaitForSeconds(duration);

        Physics.IgnoreLayerCollision(gameObject.layer, LayerMask.NameToLayer("Obstacle"), false);

        if (shieldEffect != null)
            shieldEffect.SetActive(false);

        isShieldActive = false;
    }
}
