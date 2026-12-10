using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public Health foxHealth;
    public List<Health> ducklings = new List<Health>();
    public KeyCode restartKey = KeyCode.R;

    private int ducklingsAlive;
    private bool isGameOver;
    private string resultText = "";

    void Start()
    {
        Time.timeScale = 1f;

        if (ducklings.Count == 0)
        {
            foreach (DucklingFSM duckling in FindObjectsByType<DucklingFSM>(FindObjectsSortMode.None))
            {
                Health health = duckling.GetComponent<Health>();
                if (health != null) ducklings.Add(health);
            }
        }

        ducklingsAlive = ducklings.Count;

        foreach (Health duckling in ducklings) duckling.OnDeath += OnDucklingDeath;
        if (foxHealth != null) foxHealth.OnDeath += OnFoxDeath;
    }

    void Update()
    {
        if (isGameOver && Input.GetKeyDown(restartKey))
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }

    private void OnDucklingDeath(Health duckling)
    {
        ducklingsAlive--;
        if (ducklingsAlive <= 0) EndGame("YOU WIN! All ducklings caught.");
    }

    private void OnFoxDeath(Health fox)
    {
        FoxController controller = fox.GetComponent<FoxController>();
        if (controller != null) controller.enabled = false;

        EndGame("YOU LOSE! The mother duck got you.");
    }

    private void EndGame(string message)
    {
        if (isGameOver) return;

        isGameOver = true;
        resultText = message;
        Time.timeScale = 0f;
    }

    void OnGUI()
    {
        GUIStyle style = new GUIStyle(GUI.skin.label) { fontSize = 22 };

        if (foxHealth != null)
            GUI.Label(new Rect(20, 20, 400, 30), "Fox HP: " + foxHealth.currentHealth + " / " + foxHealth.maxHealth, style);
        GUI.Label(new Rect(20, 50, 400, 30), "Ducklings left: " + ducklingsAlive, style);

        if (isGameOver)
        {
            GUIStyle big = new GUIStyle(GUI.skin.label) { fontSize = 40, alignment = TextAnchor.MiddleCenter };
            GUI.Label(new Rect(0, Screen.height / 2 - 60, Screen.width, 60), resultText, big);
            GUI.Label(new Rect(0, Screen.height / 2, Screen.width, 40), "Press R to restart", style);
        }
    }
}