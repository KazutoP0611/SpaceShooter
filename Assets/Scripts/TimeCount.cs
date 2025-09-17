using System.Threading;
using TMPro;
using UnityEngine;

public class TimeCount : MonoBehaviour
{
    public delegate void TimeEndCallback();
    private TimeEndCallback timeEndCallback;

    [SerializeField] TextMeshProUGUI timeText;
    [SerializeField] float timeCount = 60.0f;

    bool canCountTime = false;

    public void Init(TimeEndCallback callback)
    {
        timeEndCallback = callback;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SetTimeText(timeCount);
    }

    // Update is called once per frame
    void Update()
    {
        if (canCountTime)
        {
            CountdownTime();
        }
    }

    public void SetCanCount(bool canCount)
    {
        canCountTime = canCount;
    }

    private void CountdownTime()
    {
        timeCount -= Time.deltaTime;

        if (timeCount <= 0)
        {
            canCountTime = false;
            timeCount = 0;
            timeEndCallback?.Invoke();
        }

        SetTimeText(timeCount);
    }

    private void SetTimeText(float time)
    {
        float timeLeftMin = time / 60.0f;
        float timeLeftSec = time % 60.0f;
        timeText.text = $"{Mathf.Floor(timeLeftMin).ToString("00")}.{Mathf.Floor(timeLeftSec).ToString("00")}";
    }
}
