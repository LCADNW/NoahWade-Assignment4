using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;


public class ScoreManager : MonoBehaviour
{
        public CoinInteract coinInteract;
        public TextMeshProUGUI scoreText;
    private void Update()
    {
        scoreText.text = "Score: " + coinInteract.coinScore.ToString();
    }









}
