using System;
using System.Collections.Generic;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Threading;

namespace minutnik;

public partial class MainWindow : Window
{
    private readonly DispatcherTimer _timer;
    private bool _isWorkPhase = true;
    private bool _isRunning;
    private bool _hasStartedPhase;
    private int _remainingSeconds = 25 * 60;
    private int _cycles;
    private readonly List<string> _history = new();

    public MainWindow()
    {
        InitializeComponent();

        _timer = new DispatcherTimer
        {
            Interval = TimeSpan.FromSeconds(1)
        };
        _timer.Tick += OnTimerTick;

        UpdateDisplay();
    }

    private void OnTimerTick(object? sender, EventArgs e)
    {
        if (_remainingSeconds > 0)
        {
            _remainingSeconds--;
        }

        if (_remainingSeconds > 0)
        {
            UpdateDisplay();
            return;
        }

        if (_isWorkPhase)
        {
            _cycles++;
            _history.Add($"{DateTime.Now:HH:mm} - cykl {_cycles}");
            HistoryList.ItemsSource = _history.ToArray();
            _isWorkPhase = false;
            _remainingSeconds = ReadMinutesInSeconds(BreakMinutesBox.Text, 5);
            _hasStartedPhase = true;
            UpdateDisplay();
        }
        else
        {
            _timer.Stop();
            _isRunning = false;
            _isWorkPhase = true;
            _hasStartedPhase = false;
            _remainingSeconds = ReadMinutesInSeconds(WorkMinutesBox.Text, 25);
            StartPauseButton.Content = "Start";
            UpdateDisplay();
        }
    }

    private void OnStartPauseClick(object? sender, RoutedEventArgs e)
    {
        if (_isRunning)
        {
            _timer.Stop();
            _isRunning = false;
            StartPauseButton.Content = "Start";
            return;
        }

        if (!_hasStartedPhase)
        {
            if (!TryReadMinutes(WorkMinutesBox.Text, out int workSeconds) ||
                !TryReadMinutes(BreakMinutesBox.Text, out int breakSeconds))
            {
                StatusText.Text = "Podaj poprawną dodatnią liczbę minut.";
                return;
            }

            StatusText.Text = string.Empty;
            _remainingSeconds = _isWorkPhase ? workSeconds : breakSeconds;
            _hasStartedPhase = true;
            UpdateDisplay();
        }

        _isRunning = true;
        StartPauseButton.Content = "Pauza";
        _timer.Start();
    }

    private void OnResetClick(object? sender, RoutedEventArgs e)
    {
        _timer.Stop();
        _isRunning = false;
        _isWorkPhase = true;
        _hasStartedPhase = false;
        StartPauseButton.Content = "Start";

        if (TryReadMinutes(WorkMinutesBox.Text, out int workSeconds))
        {
            StatusText.Text = string.Empty;
            _remainingSeconds = workSeconds;
        }
        else
        {
            StatusText.Text = "Podaj poprawną dodatnią liczbę minut.";
            _remainingSeconds = 25 * 60;
        }

        UpdateDisplay();
    }

    private void OnDurationTextChanged(object? sender, TextChangedEventArgs e)
    {
        if (_isRunning || _hasStartedPhase || WorkMinutesBox is null || BreakMinutesBox is null)
        {
            return;
        }

        string? activeText = _isWorkPhase ? WorkMinutesBox.Text : BreakMinutesBox.Text;
        if (TryReadMinutes(activeText, out int seconds))
        {
            StatusText.Text = string.Empty;
            _remainingSeconds = seconds;
            UpdateDisplay();
        }
        else
        {
            StatusText.Text = "Nieprawidłowa wartość minut.";
        }
    }

    private static bool TryReadMinutes(string? text, out int seconds)
    {
        if (double.TryParse(text, out double minutes) && minutes > 0 && !double.IsNaN(minutes) && !double.IsInfinity(minutes))
        {
            seconds = Math.Max(1, (int)Math.Round(minutes * 60));
            return true;
        }

        seconds = 0;
        return false;
    }

    private static int ReadMinutesInSeconds(string? text, int fallbackMinutes)
    {
        return TryReadMinutes(text, out int seconds) ? seconds : fallbackMinutes * 60;
    }

    private void UpdateDisplay()
    {
        int minutes = _remainingSeconds / 60;
        int seconds = _remainingSeconds % 60;
        TimerText.Text = $"{minutes:00}:{seconds:00}";
        CyclesText.Text = _cycles.ToString();
        PhaseText.Text = _isWorkPhase ? "Tryb: Praca" : "Tryb: Przerwa";
    }
}
