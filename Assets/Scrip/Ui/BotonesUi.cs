using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class BotonesUi : MonoBehaviour
{
    public void Play()
    {
        // NUEVO: Restablecer el tiempo del juego.
        Time.timeScale = 1f;

        SceneManager.LoadScene("Scena1");
    }

    public void Menu()
    {
        // NUEVO: Restablecer el tiempo del juego.
        Time.timeScale = 1f;

        SceneManager.LoadScene("M");
    }
    public void creditos()
    {
        // NUEVO: Restablecer el tiempo del juego.
        Time.timeScale = 1f;

        SceneManager.LoadScene("Creditos");
    }
    public void Quit()
    {
        Application.Quit();
    }
}