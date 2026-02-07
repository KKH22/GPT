using System;
using System.Drawing;
using System.Windows.Forms;

namespace TimerBarApp;

public sealed class MainForm : Form
{
    private readonly Timer _timer;
    private readonly Label _timeLabel;
    private readonly ProgressBar _progressBar;
    private readonly Button _startPauseButton;
    private readonly Button _resetButton;
    private readonly Button _hoursUp;
    private readonly Button _hoursDown;
    private readonly Button _minutesUp;
    private readonly Button _minutesDown;
    private readonly Button _secondsUp;
    private readonly Button _secondsDown;
    private readonly CheckBox _alwaysOnTopCheck;

    private int _totalSeconds;
    private int _remainingSeconds;
    private bool _isRunning;
    private readonly AppConfig _config;

    public MainForm()
    {
        Text = "Timer Bar";
        MinimumSize = new Size(480, 320);
        StartPosition = FormStartPosition.CenterScreen;

        _config = AppConfig.Load();

        _timer = new Timer { Interval = 1000 };
        _timer.Tick += TimerOnTick;

        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 5,
            Padding = new Padding(16),
        };
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 60));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 30));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 80));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 60));

        _timeLabel = new Label
        {
            Dock = DockStyle.Fill,
            Font = new Font(FontFamily.GenericSansSerif, 26, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleCenter,
        };

        _progressBar = new ProgressBar
        {
            Dock = DockStyle.Fill,
            Minimum = 0,
            Maximum = 1,
            Value = 0,
            Style = ProgressBarStyle.Continuous,
        };

        var progressLabel = new Label
        {
            Dock = DockStyle.Fill,
            Text = "남은 시간",
            TextAlign = ContentAlignment.MiddleLeft,
        };

        var adjustPanel = BuildAdjustPanel();

        var controlPanel = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.LeftToRight,
            AutoSize = true,
            WrapContents = false,
        };

        _startPauseButton = new Button
        {
            Text = "시작",
            Width = 120,
            Height = 36,
        };
        _startPauseButton.Click += (_, _) => ToggleStartPause();

        _resetButton = new Button
        {
            Text = "초기화",
            Width = 120,
            Height = 36,
        };
        _resetButton.Click += (_, _) => ResetTimer();

        _alwaysOnTopCheck = new CheckBox
        {
            Text = "항상 위",
            Checked = _config.AlwaysOnTop,
            AutoSize = true,
        };
        _alwaysOnTopCheck.CheckedChanged += (_, _) =>
        {
            TopMost = _alwaysOnTopCheck.Checked;
        };

        controlPanel.Controls.Add(_startPauseButton);
        controlPanel.Controls.Add(_resetButton);
        controlPanel.Controls.Add(_alwaysOnTopCheck);

        root.Controls.Add(_timeLabel, 0, 0);
        root.Controls.Add(progressLabel, 0, 1);
        root.Controls.Add(_progressBar, 0, 2);
        root.Controls.Add(adjustPanel, 0, 3);
        root.Controls.Add(controlPanel, 0, 4);

        Controls.Add(root);

        ApplyConfig();
        UpdateDisplay();
        UpdateControlState();
    }

    private TableLayoutPanel BuildAdjustPanel()
    {
        var adjustPanel = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 3,
            RowCount = 3,
        };
        adjustPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33));
        adjustPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33));
        adjustPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34));
        adjustPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 30));
        adjustPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));
        adjustPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));

        adjustPanel.Controls.Add(new Label { Text = "시", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter }, 0, 0);
        adjustPanel.Controls.Add(new Label { Text = "분", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter }, 1, 0);
        adjustPanel.Controls.Add(new Label { Text = "초", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter }, 2, 0);

        _hoursUp = CreateAdjustButton("+", () => AdjustTime(3600));
        _hoursDown = CreateAdjustButton("-", () => AdjustTime(-3600));
        _minutesUp = CreateAdjustButton("+", () => AdjustTime(60));
        _minutesDown = CreateAdjustButton("-", () => AdjustTime(-60));
        _secondsUp = CreateAdjustButton("+", () => AdjustTime(1));
        _secondsDown = CreateAdjustButton("-", () => AdjustTime(-1));

        adjustPanel.Controls.Add(_hoursUp, 0, 1);
        adjustPanel.Controls.Add(_minutesUp, 1, 1);
        adjustPanel.Controls.Add(_secondsUp, 2, 1);
        adjustPanel.Controls.Add(_hoursDown, 0, 2);
        adjustPanel.Controls.Add(_minutesDown, 1, 2);
        adjustPanel.Controls.Add(_secondsDown, 2, 2);

        return adjustPanel;
    }

    private Button CreateAdjustButton(string text, Action action)
    {
        var button = new Button
        {
            Text = text,
            Dock = DockStyle.Fill,
        };
        button.Click += (_, _) => action();
        return button;
    }

    private void ApplyConfig()
    {
        TopMost = _config.AlwaysOnTop;
        _alwaysOnTopCheck.Checked = _config.AlwaysOnTop;

        var initialSeconds = _config.LastHours * 3600 + _config.LastMinutes * 60 + _config.LastSeconds;
        SetTotalSeconds(initialSeconds);
    }

    private void SetTotalSeconds(int totalSeconds)
    {
        _totalSeconds = Math.Max(0, totalSeconds);
        _remainingSeconds = _totalSeconds;
        UpdateProgress();
        UpdateDisplay();
    }

    private void AdjustTime(int deltaSeconds)
    {
        if (_isRunning)
        {
            return;
        }

        var newTotal = _totalSeconds + deltaSeconds;
        SetTotalSeconds(newTotal);
    }

    private void ToggleStartPause()
    {
        if (_isRunning)
        {
            PauseTimer();
        }
        else
        {
            StartTimer();
        }
    }

    private void StartTimer()
    {
        if (_remainingSeconds <= 0)
        {
            return;
        }

        _isRunning = true;
        _timer.Start();
        UpdateControlState();
    }

    private void PauseTimer()
    {
        _isRunning = false;
        _timer.Stop();
        UpdateControlState();
    }

    private void ResetTimer()
    {
        PauseTimer();
        _remainingSeconds = _totalSeconds;
        UpdateDisplay();
        UpdateProgress();
    }

    private void TimerOnTick(object? sender, EventArgs e)
    {
        if (_remainingSeconds <= 0)
        {
            PauseTimer();
            return;
        }

        _remainingSeconds = Math.Max(0, _remainingSeconds - 1);
        UpdateDisplay();
        UpdateProgress();

        if (_remainingSeconds == 0)
        {
            PauseTimer();
        }
    }

    private void UpdateDisplay()
    {
        var time = TimeSpan.FromSeconds(_remainingSeconds);
        _timeLabel.Text = $"{time.Hours:00}:{time.Minutes:00}:{time.Seconds:00}";
    }

    private void UpdateProgress()
    {
        if (_totalSeconds <= 0)
        {
            _progressBar.Maximum = 1;
            _progressBar.Value = 0;
            return;
        }

        if (_progressBar.Maximum != _totalSeconds)
        {
            _progressBar.Maximum = _totalSeconds;
        }

        _progressBar.Value = Math.Min(_remainingSeconds, _progressBar.Maximum);
    }

    private void UpdateControlState()
    {
        _startPauseButton.Text = _isRunning ? "일시정지" : "시작";

        var adjustEnabled = !_isRunning;
        _hoursUp.Enabled = adjustEnabled;
        _hoursDown.Enabled = adjustEnabled;
        _minutesUp.Enabled = adjustEnabled;
        _minutesDown.Enabled = adjustEnabled;
        _secondsUp.Enabled = adjustEnabled;
        _secondsDown.Enabled = adjustEnabled;
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        base.OnFormClosing(e);
        var time = TimeSpan.FromSeconds(_totalSeconds);
        _config.AlwaysOnTop = _alwaysOnTopCheck.Checked;
        _config.LastHours = time.Hours;
        _config.LastMinutes = time.Minutes;
        _config.LastSeconds = time.Seconds;
        _config.Save();
    }
}
