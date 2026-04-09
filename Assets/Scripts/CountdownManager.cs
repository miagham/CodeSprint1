using TMPro;
using UnityEngine;
using System.Collections;

public class CountdownManager : MonoBehaviour
{
    public TextMeshProUGUI countdownText;
    public GameObject mainMenu;

    IEnumerator Countdown()
    {
        GameManager.instance.canMove = false;
        Time.timeScale = 0f;

        countdownText.gameObject.SetActive(true);

        countdownText.text = "3";
        yield return new WaitForSecondsRealtime(1);

        countdownText.text = "2";
        yield return new WaitForSecondsRealtime(1);

        countdownText.text = "1";
        yield return new WaitForSecondsRealtime(1);

        countdownText.text = "GO!";
        yield return new WaitForSecondsRealtime(0.5f);

        countdownText.gameObject.SetActive(false);

        Time.timeScale = 1f;
        GameManager.instance.canMove = true;
    }
    public void StartSinglePlayer()
    {
        mainMenu.SetActive(false);
        StartCoroutine(Countdown());
        GameManager.instance.StartSinglePlayer();
    }

    public void StartMultiplayer()
    {
        mainMenu.SetActive(false);
        GameManager.instance.StartMultiplayer();
        StartCoroutine(Countdown());
    }


}