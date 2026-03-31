using System;
using System.Windows.Forms;

namespace TimerApp;

public class MyTimer
{
    public event EventHandler Tick;

    private Timer timer;

    public MyTimer()
    {
        timer = new Timer();
        timer.Interval = 1000;
        timer.Tick += (s, e) => Tick?.Invoke(this, EventArgs.Empty);
    }

    public void Start() => timer.Start();
    public void Stop() => timer.Stop();
}