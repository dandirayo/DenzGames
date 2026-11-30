using System.Collections;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public PlayerControl player1;
    public PlayerControl player2;
    public BallControl ball;
    public int maxScore = 5;
    public Trajectory trajectory;

    private PongRuntimeUI runtimeUi;
    private PongAudio pongAudio;
    private Coroutine serveCoroutine;
    private int currentRally;
    private int longestRally;

    public PongPreferences Preferences { get; private set; }
    public PongMatchState MatchState { get; private set; }

    private void Start()
    {
        ResolveSceneReferences();
        Preferences = PongPreferences.Load();
        maxScore = Preferences.TargetScore;

        player1.Initialize(this, ball);
        player2.Initialize(this, ball);
        ball.Initialize(this);

        if (trajectory != null)
        {
            trajectory.enabled = false;
            if (trajectory.ballAtCollision != null)
            {
                trajectory.ballAtCollision.SetActive(false);
            }
        }

        pongAudio = GetComponent<PongAudio>();
        if (pongAudio == null)
        {
            pongAudio = gameObject.AddComponent<PongAudio>();
        }

        runtimeUi = GetComponent<PongRuntimeUI>();
        if (runtimeUi == null)
        {
            runtimeUi = gameObject.AddComponent<PongRuntimeUI>();
        }

        runtimeUi.Build(this);
        ApplySystemPreferences();
        ApplyThemeAndCosmetics();
        ReturnToMainMenu(false);
    }

    private void Update()
    {
        if (!Input.GetKeyDown(KeyCode.Escape) && !Input.GetButtonDown("Cancel"))
        {
            return;
        }

        if (MatchState == PongMatchState.Playing)
        {
            PauseGame();
        }
        else if (MatchState == PongMatchState.Paused)
        {
            ResumeGame();
        }
    }

    private void OnApplicationFocus(bool hasFocus)
    {
        if (!hasFocus && MatchState == PongMatchState.Playing)
        {
            PauseGame();
        }
    }

    public void StartConfiguredMatch()
    {
        StopServeRoutine();
        Time.timeScale = 1f;
        maxScore = Preferences.TargetScore;
        player1.ResetScore();
        player2.ResetScore();
        player1.ResetPosition();
        player2.ResetPosition();
        player1.ConfigureAsComputer(false, Preferences.Difficulty);
        player2.ConfigureAsComputer(Preferences.Mode == PongGameMode.VersusComputer, Preferences.Difficulty);
        currentRally = 0;
        longestRally = 0;
        runtimeUi.ShowHud();
        runtimeUi.UpdateScore(0, 0, maxScore, GetOpponentName());
        BeginServeCountdown(0, true);
    }

    public void ScorePoint(PlayerControl scoringPlayer)
    {
        if (MatchState != PongMatchState.Playing || scoringPlayer == null)
        {
            return;
        }

        scoringPlayer.IncrementScore();
        longestRally = Mathf.Max(longestRally, currentRally);
        currentRally = 0;
        ball.ResetBall();
        player1.StopMoving();
        player2.StopMoving();
        pongAudio.PlayScore();
        runtimeUi.UpdateScore(player1.Score, player2.Score, maxScore, GetOpponentName());

        if (scoringPlayer.Score >= maxScore)
        {
            FinishMatch(scoringPlayer == player1);
            return;
        }

        // Serve toward the player who conceded the previous point.
        BeginServeCountdown(scoringPlayer == player1 ? 1 : -1, false);
    }

    public void OnPaddleHit()
    {
        if (MatchState != PongMatchState.Playing)
        {
            return;
        }

        currentRally++;
        pongAudio.PlayPaddle();
    }

    public void OnWallHit()
    {
        if (MatchState == PongMatchState.Playing)
        {
            pongAudio.PlayWall();
        }
    }

    public void PauseGame()
    {
        if (MatchState != PongMatchState.Playing)
        {
            return;
        }

        MatchState = PongMatchState.Paused;
        Time.timeScale = 0f;
        player1.StopMoving();
        player2.StopMoving();
        runtimeUi.ShowPause();
    }

    public void ResumeGame()
    {
        if (MatchState != PongMatchState.Paused)
        {
            return;
        }

        Time.timeScale = 1f;
        MatchState = PongMatchState.Playing;
        runtimeUi.HidePause();
    }

    public void Rematch()
    {
        StartConfiguredMatch();
    }

    public void ReturnToMainMenu()
    {
        ReturnToMainMenu(true);
    }

    public void ReturnToMainMenu(bool playSound)
    {
        StopServeRoutine();
        Time.timeScale = 1f;
        MatchState = PongMatchState.MainMenu;
        ball.ResetBall();
        player1.ResetPosition();
        player2.ResetPosition();
        player1.ConfigureAsComputer(false, Preferences == null ? PongAiDifficulty.Normal : Preferences.Difficulty);
        player2.ConfigureAsComputer(false, Preferences == null ? PongAiDifficulty.Normal : Preferences.Difficulty);
        if (runtimeUi != null)
        {
            runtimeUi.ShowMainMenu();
        }

        if (playSound && pongAudio != null)
        {
            pongAudio.PlayButton();
        }
    }

    public void SetMode(PongGameMode mode)
    {
        Preferences.Mode = mode;
        SaveAndRefresh();
    }

    public void SetDifficulty(PongAiDifficulty difficulty)
    {
        if (!PongPreferences.IsDifficultyUnlocked(difficulty)) return;
        Preferences.Difficulty = difficulty;
        SaveAndRefresh();
    }

    public void SetTargetScore(int targetScore)
    {
        Preferences.TargetScore = targetScore;
        maxScore = targetScore;
        SaveAndRefresh();
    }

    public void SetBallColor(int colorIndex)
    {
        Preferences.BallColorIndex = Mathf.Clamp(colorIndex, 0, PongPreferences.BallColors.Length - 1);
        Preferences.Save();
        ApplyThemeAndCosmetics();
        runtimeUi.RefreshAll();
    }

    public void SetBallEffect(PongBallEffect effect)
    {
        Preferences.BallEffect = effect;
        Preferences.Save();
        ApplyThemeAndCosmetics();
        runtimeUi.RefreshAll();
    }

    public void SetTheme(PongUiTheme theme)
    {
        Preferences.Theme = theme;
        Preferences.Save();
        ApplyThemeAndCosmetics();
        runtimeUi.RefreshAll();
    }

    public void SetVolume(float value)
    {
        Preferences.Volume = Mathf.Clamp01(value);
        AudioListener.volume = Preferences.Volume;
        Preferences.Save();
    }

    public void SetMusicVolume(float value)
    {
        Preferences.MusicVolume = Mathf.Clamp01(value);
        Preferences.Save();
    }

    public void SetSfxVolume(float value)
    {
        Preferences.SfxVolume = Mathf.Clamp01(value);
        Preferences.Save();
    }

    public void SetBrightness(float value)
    {
        Preferences.Brightness = Mathf.Clamp(value, 0.35f, 1f);
        Preferences.Save();
        runtimeUi.SetBrightness(Preferences.Brightness);
    }

    public void ToggleFullscreen()
    {
        Preferences.Fullscreen = !Preferences.Fullscreen;
        Screen.fullScreen = Preferences.Fullscreen;
        SaveAndRefresh();
    }

    public void CycleQuality()
    {
        var qualityCount = Mathf.Max(1, QualitySettings.names.Length);
        Preferences.QualityLevel = (Preferences.QualityLevel + 1) % qualityCount;
        QualitySettings.SetQualityLevel(Preferences.QualityLevel, true);
        SaveAndRefresh();
    }

    public void CycleResolution()
    {
        var resolutions = Screen.resolutions;
        if (resolutions.Length == 0) return;
        var current = 0;
        for (var i = 0; i < resolutions.Length; i++)
            if (resolutions[i].width == Preferences.ResolutionWidth && resolutions[i].height == Preferences.ResolutionHeight) current = i;
        var next = resolutions[(current + 1) % resolutions.Length];
        Preferences.ResolutionWidth = next.width;
        Preferences.ResolutionHeight = next.height;
        Screen.SetResolution(next.width, next.height, Preferences.Fullscreen);
        SaveAndRefresh();
    }

    public void CycleFrameRate()
    {
        Preferences.FrameRateMode = (Preferences.FrameRateMode + 1) % 4;
        ApplyFrameRate();
        SaveAndRefresh();
    }

    public void UnlockAllProgress() { PongPreferences.UnlockAll(); SaveAndRefresh(); }
    public void ResetProgress() { PongPreferences.ResetProgress(); Preferences.Difficulty = PongAiDifficulty.Easy; SaveAndRefresh(); }

    public void PlayButtonSound()
    {
        if (pongAudio != null)
        {
            pongAudio.PlayButton();
        }
    }

    public void QuitGame()
    {
        Preferences.Save();
        Application.Quit();
    }

    public string GetOpponentName()
    {
        return Preferences.Mode == PongGameMode.VersusComputer ? "KOMPUTER" : "PEMAIN 2";
    }

    public Sprite GetBallSprite()
    {
        var renderer = ball == null ? null : ball.GetComponent<SpriteRenderer>();
        return renderer == null ? null : renderer.sprite;
    }

    public void ApplyThemeAndCosmetics()
    {
        if (Preferences == null)
        {
            return;
        }

        var palette = PongThemePalette.Get(Preferences.Theme);
        if (Camera.main != null)
        {
            Camera.main.backgroundColor = palette.Background;
        }

        ApplyPaddleColor(player1, palette.PaddleOne);
        ApplyPaddleColor(player2, palette.PaddleTwo);

        var ballVisuals = ball == null ? null : ball.GetComponent<PongBallVisuals>();
        if (ballVisuals != null)
        {
            ballVisuals.Apply(PongPreferences.BallColors[Preferences.BallColorIndex], Preferences.BallEffect);
        }

        if (runtimeUi != null)
        {
            runtimeUi.ApplyTheme(palette);
            runtimeUi.SetBrightness(Preferences.Brightness);
        }
    }

    private void BeginServeCountdown(int direction, bool fullCountdown)
    {
        StopServeRoutine();
        serveCoroutine = StartCoroutine(ServeCountdown(direction, fullCountdown));
    }

    private IEnumerator ServeCountdown(int direction, bool fullCountdown)
    {
        MatchState = PongMatchState.Countdown;
        ball.ResetBall();
        var start = fullCountdown ? 3 : 1;
        for (var value = start; value >= 1; value--)
        {
            runtimeUi.ShowCountdown(value.ToString());
            pongAudio.PlayCountdown();
            yield return new WaitForSecondsRealtime(0.65f);
        }

        runtimeUi.ShowCountdown("GO!");
        pongAudio.PlayCountdown();
        yield return new WaitForSecondsRealtime(0.35f);
        runtimeUi.ShowCountdown(string.Empty);
        MatchState = PongMatchState.Playing;
        ball.Serve(direction);
        serveCoroutine = null;
    }

    private void FinishMatch(bool playerOneWon)
    {
        StopServeRoutine();
        MatchState = PongMatchState.MatchOver;
        ball.ResetBall();
        player1.StopMoving();
        player2.StopMoving();
        longestRally = Mathf.Max(longestRally, currentRally);
        PongPreferences.RecordMatch(Preferences.Mode, Preferences.Difficulty, playerOneWon, longestRally);
        pongAudio.PlayVictory();

        var winner = playerOneWon ? "PEMAIN 1 MENANG" : GetOpponentName() + " MENANG";
        var summary = player1.Score + "  —  " + player2.Score + "\nRally terpanjang: " + longestRally;
        runtimeUi.ShowMatchResult(winner, summary);
    }

    private void StopServeRoutine()
    {
        if (serveCoroutine != null)
        {
            StopCoroutine(serveCoroutine);
            serveCoroutine = null;
        }
    }

    private void SaveAndRefresh()
    {
        Preferences.Save();
        if (runtimeUi != null)
        {
            runtimeUi.RefreshAll();
        }
    }

    private void ApplySystemPreferences()
    {
        AudioListener.volume = Preferences.Volume;
        Screen.fullScreen = Preferences.Fullscreen;
        Screen.SetResolution(Preferences.ResolutionWidth, Preferences.ResolutionHeight, Preferences.Fullscreen);
        ApplyFrameRate();
        if (QualitySettings.names.Length > 0)
        {
            Preferences.QualityLevel = Mathf.Clamp(Preferences.QualityLevel, 0, QualitySettings.names.Length - 1);
            QualitySettings.SetQualityLevel(Preferences.QualityLevel, true);
        }
    }

    private void ApplyFrameRate()
    {
        var rates = new[] { 30, 60, 120, -1 };
        var value = rates[Mathf.Clamp(Preferences.FrameRateMode, 0, rates.Length - 1)];
        QualitySettings.vSyncCount = value < 0 ? 1 : 0;
        Application.targetFrameRate = value;
    }

    private static void ApplyPaddleColor(PlayerControl player, Color color)
    {
        if (player == null)
        {
            return;
        }

        var renderers = player.GetComponentsInChildren<SpriteRenderer>(true);
        for (var i = 0; i < renderers.Length; i++)
        {
            renderers[i].color = color;
        }
    }

    private void ResolveSceneReferences()
    {
        if (ball == null)
        {
            ball = FindObjectOfType<BallControl>();
        }

        if (player1 == null || player2 == null)
        {
            var players = FindObjectsOfType<PlayerControl>();
            for (var i = 0; i < players.Length; i++)
            {
                if (players[i].transform.position.x < 0f)
                {
                    player1 = players[i];
                }
                else
                {
                    player2 = players[i];
                }
            }
        }
    }
}
