using UnityEngine;
using System;

public class Main : MonoBehaviour
{
    public ClockRender mCR;
    private DateTime now;

    void Start()
    {
        Application.targetFrameRate = 30;
    }
    
    void Update()
    {
        now = DateTime.Now;
        mCR.SetHMS(now.Ticks/TimeSpan.TicksPerMillisecond);
    }

}
