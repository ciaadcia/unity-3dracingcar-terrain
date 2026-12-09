
using UnityEngine;
using TMPro;

public class Stopwatch : MonoBehaviour
{
    public bool hasFinished;

    float minutes;
    float seconds;
    bool resultSaved;

    public TextMeshProUGUI stopwatch;
    public TextMeshProUGUI winText;
    public TextMeshProUGUI finishTimeText;
    public TextMeshProUGUI bestTimeText;

    void Start()
    {
        winText.gameObject.SetActive(false);
        finishTimeText.gameObject.SetActive(false);
        bestTimeText.gameObject.SetActive(false);
    }

    void Update()
    {
        if (!hasFinished)
        {
            seconds += Time.deltaTime;

            if (seconds >= 60)
            {
                minutes++;
                seconds -= 60;
            }
        }

        stopwatch.text = FormatTime(minutes * 60 + seconds);

        if (hasFinished && !resultSaved)
        {
            ShowResult();
        }
    }

    string FormatTime(float time)
    {
        int m = Mathf.FloorToInt(time / 60);
        float s = time % 60;

        return m.ToString("00") + ":" + s.ToString("00.00");
    }

    void ShowResult()
    {
        resultSaved = true;

        float finalTime = minutes * 60 + seconds;

        float bestTime = PlayerPrefs.GetFloat(
            "BestRaceTime", float.MaxValue
        );

        bool newRecord = finalTime < bestTime;

        if (newRecord)
        {
            bestTime = finalTime;

            PlayerPrefs.SetFloat("BestRaceTime", bestTime);
            PlayerPrefs.Save();
        }

        winText.text = newRecord ? "NEW RECORD!" : "YOU WIN!";

        finishTimeText.text = "Finish Time: " + FormatTime(finalTime);

        bestTimeText.text = "Best Time: " + FormatTime(bestTime);

        winText.gameObject.SetActive(true);
        finishTimeText.gameObject.SetActive(true);
        bestTimeText.gameObject.SetActive(true);
    }
}
