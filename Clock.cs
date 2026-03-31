using System;
using System.Windows.Forms;

namespace TimerApp;

public class Clock
{
    private Label label;

    public Clock(Label label)
    {
        this.label = label;
    }

    public void OnTick(object sender, EventArgs e)
    {
        label.Text = "Время: " + DateTime.Now.ToLongTimeString();
    }
}