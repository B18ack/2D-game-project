using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class PlayerConroller : MonoBehaviour
{
    private float elapsedTime = 0f;
    private float score = 0f;
    private int record = 0;
    public float scoreMultiplier = 10f;

    public float thrustForce = 1.0f;
    public float maxSpeed = 5f;

    public InputAction moveForward;
    public InputAction lookPosition;
    public GameObject boosterFlame;
    public GameObject explosionEffect;
    public AudioClip explosionSound;
    private AudioSource engineSound;
    public UIDocument uiDocument;
    private Label scoreText;
    private Label recordText;
    private Button restartButton;

    Rigidbody2D rb;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        moveForward.Enable();
        lookPosition.Enable();

        rb = GetComponent<Rigidbody2D>();
        engineSound = GetComponent<AudioSource>();
        scoreText = uiDocument.rootVisualElement.Q<Label>("ScoreLabel");
        recordText = uiDocument.rootVisualElement.Q<Label>("RecordLabel");
        restartButton = uiDocument.rootVisualElement.Q<Button>("RestartButton");
        restartButton.style.display = DisplayStyle.None;
        restartButton.clicked += ReloadScene;

        record = PlayerPrefs.GetInt("Record", 0);
        recordText.text = "Record: " + record;
    }

    // Update is called once per frame
    void Update()
    {
        UpdateScore();
        MovePlayer();
    }

    void UpdateScore()
    {
        elapsedTime += Time.deltaTime;
        score = Mathf.FloorToInt(elapsedTime * scoreMultiplier);
        scoreText.text = "Score: " + score;
    }

    void MovePlayer()
    {
        if (moveForward.IsPressed())
        {
            // Calculate mouse direction
            Vector3 mousePos = Camera.main.ScreenToWorldPoint(lookPosition.ReadValue<Vector2>());
            Vector2 direction = (mousePos - transform.position).normalized;

            // Move player in direction of mouse
            transform.up = direction;
            rb.AddForce(direction * thrustForce);

            if (rb.linearVelocity.magnitude > maxSpeed)
            {
                rb.linearVelocity = rb.linearVelocity.normalized * maxSpeed;
            }
        }

        if (moveForward.WasPressedThisFrame())
        {
            boosterFlame.SetActive(true);
            engineSound.Play();
        }
        else if (moveForward.WasReleasedThisFrame())
        {
            boosterFlame.SetActive(false);
            engineSound.Stop();
        }
    }

    void ReloadScene()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (explosionSound != null)
            AudioSource.PlayClipAtPoint(explosionSound, transform.position);
        Destroy(gameObject);
        Instantiate(explosionEffect, transform.position, transform.rotation);
        restartButton.style.display = DisplayStyle.Flex;
        if (score > record)
        {
            record = (int)score;
            PlayerPrefs.SetInt("Record", record);
            PlayerPrefs.Save();
        }
        recordText.text = "Record: " + record;
    }
}
