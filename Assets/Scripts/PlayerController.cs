using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class PlayerController : MonoBehaviour
{
    private float elapsedTime = 0f;
    private float score = 0f;

    public float scoreMultiplier = 10f;
    public float thrustForce = 1f;

    public float maxSpeed = 5f;
    public GameObject boosterFlame;
    private Label highScoreLabel;
    Rigidbody2D rb;

    public UIDocument uiDocument;
    private Label scoreText;
    private Button restartButton;
    public GameObject explosionEffect;
    private int highScore;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        highScore = PlayerPrefs.GetInt("highScore", 0);

        highScoreLabel = uiDocument.rootVisualElement.Q<Label>("HighScoreLabel");
        highScoreLabel.text = "High Score: " + highScore;

        rb = GetComponent<Rigidbody2D>();
        scoreText = uiDocument.rootVisualElement.Q<Label>("ScoreLabel");
        restartButton = uiDocument.rootVisualElement.Q<Button>("RestartButton");
        restartButton.style.display = DisplayStyle.None;
        restartButton.clicked += ReloadScene;

        if (boosterFlame == null)
            Debug.LogError("boosterFlame não foi atribuído no Inspector!");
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
        Debug.Log("Score: " + score);
        scoreText.text = "Score: " + score;
    }

    void MovePlayer()
    {
        if (Mouse.current.leftButton.isPressed)
        {
            // Calculate mouse direction
            Vector3 mousePos = Camera.main.ScreenToWorldPoint(Mouse.current.position.value);
            Vector2 direction = (mousePos - transform.position).normalized;

            // Move player in direction of mouse
            transform.up = direction;
            rb.AddForce(direction * thrustForce);
            if (rb.linearVelocity.magnitude > maxSpeed)
            {
                rb.linearVelocity = rb.linearVelocity.normalized * maxSpeed;
            }
        }
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
        boosterFlame.SetActive(true);
        }
        else if (Mouse.current.leftButton.wasReleasedThisFrame)
        {
        boosterFlame.SetActive(false);
        }
    }

    void SavehighScore()
    {
        if (score > highScore)
        {
            highScore = (int)score;
            PlayerPrefs.SetInt("highScore", highScore);
            PlayerPrefs.Save();
        }
        highScoreLabel.text = "High Score: " + highScore;
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        Destroy(gameObject);
        Instantiate(explosionEffect, transform.position,transform.rotation);
        restartButton.style.display = DisplayStyle.Flex;

        SavehighScore();
        Destroy(gameObject);
    }

    void ReloadScene(){
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
    
    
}
