using System.Windows.Forms;
using System;

namespace TimerApp;

public class Counter
{
    private int count = 0;
    private Label label;

    public Counter(Label label)
    {
        this.label = label;
    }

    public void OnTick(object sender, EventArgs e)
    {
        count++;
        label.Text = $"Счётчик: {count}";
    }
}