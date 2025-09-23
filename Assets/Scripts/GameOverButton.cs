using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
public class GameOverButton : MonoBehaviour
{
    public Text pointsText;
    public void RestartButton()
    {
        SceneManager.LoadScene("GameScene");

    }



}