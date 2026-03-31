using Microsoft.VisualBasic.Devices;
using System;
using System.Diagnostics.Metrics;
using System.Windows.Forms;

namespace TimerApp;

public partial class Form1 : Form
{
    private MyTimer timer;
    private Clock clock;
    private Counter counter;

    public Form1()
    {
        InitializeComponent();

        timer = new MyTimer();
        clock = new Clock(lblTime);
        counter = new Counter(lblCounter);

        timer.Tick += clock.OnTick;
        timer.Tick += counter.OnTick;
    }

    private void btnStart_Click(object sender, EventArgs e)
    {
        timer.Start();
    }
}