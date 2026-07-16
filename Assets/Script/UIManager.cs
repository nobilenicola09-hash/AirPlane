using System;
using TMPro;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    [SerializeField] TMP_Text scoreText;
    [SerializeField] TMP_Text timeText;
    private void Start()
    {
        scoreText.text = $"{0:000}";
        InvokeRepeating(nameof(UpdateUI), 1, 1);
    }
    private void OnEnable()
    {
        PlaneManager.onScore += OnScore;
    }
    private void OnDisable()
    {
        PlaneManager.onScore -= OnScore;
    }
    private void OnScore()
    {
        scoreText.text = $"{(int.Parse(scoreText.text) + 1):000}";
    }
    private void UpdateUI()
    {
        timeText.text = TimeSpan.FromSeconds(Time.time).ToString(@"hh\:mm\:ss");
    }

}
