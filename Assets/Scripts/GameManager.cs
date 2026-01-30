using UnityEngine;
using TMPro;

public enum GameState
{
    Start,
    Playing,
    GameOver
}

public class GameManager : MonoBehaviour
{
    [Header("Players")]
    public ThumbPlayer player1;
    public ThumbPlayer player2;

    [Header("Match Settings")]
    public float matchDuration = 60f;
    public float hitRange = 1.5f;
    public float hitCooldown = 0.15f;
    public float endDelay = 3f;

    [Header("UI References")]
    public GameObject startPanel;
    public TextMeshProUGUI txtTimer;
    public TextMeshProUGUI txtP1Score;
    public TextMeshProUGUI txtP2Score;
    public TextMeshProUGUI txtResult;

    [Header("UI Juice")]
    public UIPunchScale p1ScorePunch;
    public UIPunchScale p2ScorePunch;

    [Header("VFX")]
    public GameObject hitVfxPrefab;
    public float hitVfxXOffset = 0.4f;

    GameState state;
    float timeRemaining;
    float lastHitTime;

    int p1Score;
    int p2Score;

    void Start()
    {
        player1.onThumbDown += OnPlayerThumbDown;
        player2.onThumbDown += OnPlayerThumbDown;

        EnterStartState();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
            QuitGame();

        if (state == GameState.Playing)
            UpdateTimer();
    }

    // =========================
    // STATE FLOW
    // =========================
    void EnterStartState()
    {
        state = GameState.Start;

        p1Score = 0;
        p2Score = 0;
        timeRemaining = matchDuration;

        // Reset players
        player1.ResetToStartPosition();
        player2.ResetToStartPosition();

        player1.SetMovementEnabled(false);
        player2.SetMovementEnabled(false);

        // UI
        startPanel.SetActive(true);
        txtResult.gameObject.SetActive(false);

        UpdateScoreUI();
        UpdateTimerUI();

        Debug.Log("[GAME] Start state");
    }

    void StartGame()
    {
        state = GameState.Playing;

        startPanel.SetActive(false);
        txtResult.gameObject.SetActive(false);

        player1.SetMovementEnabled(true);
        player2.SetMovementEnabled(true);

        Debug.Log("[GAME] Playing");
    }

    void EndGame()
    {
        state = GameState.GameOver;

        player1.SetMovementEnabled(false);
        player2.SetMovementEnabled(false);

        txtResult.gameObject.SetActive(true);

        if (p1Score > p2Score)
            txtResult.text = "PLAYER 1 WINS";
        else if (p2Score > p1Score)
            txtResult.text = "PLAYER 2 WINS";
        else
            txtResult.text = "DRAW";

        Debug.Log("[GAME] Game Over");

        Invoke(nameof(EnterStartState), endDelay);
    }

    // =========================
    // TIMER
    // =========================
    void UpdateTimer()
    {
        timeRemaining -= Time.deltaTime;
        timeRemaining = Mathf.Max(timeRemaining, 0f);

        UpdateTimerUI();

        if (timeRemaining <= 0f)
            EndGame();
    }

    void UpdateTimerUI()
    {
        int seconds = Mathf.CeilToInt(timeRemaining);
        txtTimer.text = seconds.ToString();
    }

    // =========================
    // HIT + SCORE
    // =========================
    void OnPlayerThumbDown(ThumbPlayer attacker)
    {
        // Start condition
        if (state == GameState.Start)
        {
            if (player1.IsThumbDown() && player2.IsThumbDown())
                StartGame();
            return;
        }

        if (state != GameState.Playing)
            return;

        if (Time.time - lastHitTime < hitCooldown)
            return;

        ThumbPlayer victim = attacker == player1 ? player2 : player1;

        if (!victim.IsThumbDown())
            return;

        float dist = Vector2.Distance(
            attacker.transform.position,
            victim.transform.position
        );

        if (dist > hitRange)
            return;

        lastHitTime = Time.time;

        // VFX
        PlayHitVfx(victim);

        // Score
        if (victim == player1)
        {
            p2Score++;
            UpdateScoreUI();
            p2ScorePunch.Punch();
        }
        else
        {
            p1Score++;
            UpdateScoreUI();
            p1ScorePunch.Punch();
        }

        Debug.Log($"[HIT] {attacker.playerId} hit {victim.playerId}");
    }

    // =========================
    // VFX
    // =========================
    void PlayHitVfx(ThumbPlayer victim)
    {
        if (hitVfxPrefab == null)
            return;

        Vector3 pos = victim.transform.position;

        // Player-specific forward offset
        if (victim == player1)
            pos.x += hitVfxXOffset;   // Player 1 → positive X
        else if (victim == player2)
            pos.x -= hitVfxXOffset;   // Player 2 → negative X

        GameObject vfx = Instantiate(
            hitVfxPrefab,
            pos,
            Quaternion.identity
        );

        ParticleSystem ps = vfx.GetComponent<ParticleSystem>();
        if (ps != null)
        {
            Destroy(vfx, ps.main.duration + ps.main.startLifetime.constantMax);
        }
        else
        {
            Destroy(vfx, 2f);
        }
    }


    // =========================
    // UI HELPERS
    // =========================
    void UpdateScoreUI()
    {
        txtP1Score.text = p1Score.ToString();
        txtP2Score.text = p2Score.ToString();
    }
    void QuitGame()
    {
        Debug.Log("[GAME] Quit requested");

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
    Application.Quit();
#endif
    }

}
