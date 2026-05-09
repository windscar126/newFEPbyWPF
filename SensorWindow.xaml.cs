using System;
using System.Reflection;
using System.Windows;
using System.Windows.Media;
using System.Windows.Threading;

namespace FEP.WPF.Views
{
    public partial class SensorWindow : Window
    {
        private object _service;
        private string _sensorName;
        private DispatcherTimer _updateTimer;

        public SensorWindow(string sensorName, object service)
        {
            InitializeComponent();
            _sensorName = sensorName;
            _service = service;
            txtTitle.Text = sensorName;
            Title = $"FEP - {sensorName}";
            SetupDataBinding();
            StartUpdateTimer();
        }

        // Parameterless constructor for XAML
        public SensorWindow() { InitializeComponent(); }

        private void SetupDataBinding()
        {
            if (_service == null) return;

            // Detect communication type
            var type = _service.GetType();
            if (type.GetProperty("ComNumber") != null)
            {
                txtCommType.Text = "Serial Port";
                var comNum = type.GetProperty("ComNumber")?.GetValue(_service);
                var baud = type.GetProperty("BaudRate")?.GetValue(_service);
                txtPort.Text = $"COM{comNum}";
                txtBaudRate.Text = baud?.ToString() ?? "--";
            }
            else
            {
                txtCommType.Text = "UDP";
                txtBaudRate.Text = "N/A";
            }

            // Subscribe to DataUpdated event if available
            var dataUpdatedEvent = type.GetEvent("DataUpdated");
            if (dataUpdatedEvent != null)
            {
                var handler = Delegate.CreateDelegate(dataUpdatedEvent.EventHandlerType, this, "OnDataUpdated");
                dataUpdatedEvent.AddEventHandler(_service, handler);
            }
        }

        private void OnDataUpdated(object sender, EventArgs e)
        {
            Dispatcher.Invoke(UpdateDisplay);
        }

        private void StartUpdateTimer()
        {
            _updateTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(200) };
            _updateTimer.Tick += (s, e) => UpdateDisplay();
            _updateTimer.Start();
        }

        private void UpdateDisplay()
        {
            if (_service == null) return;
            var type = _service.GetType();

            // Update position data
            UpdateField(type, "RawX", txtRawX);
            UpdateField(type, "RawY", txtRawY);
            UpdateField(type, "RawZ", txtRawZ);
            UpdateField(type, "SR", txtSR, "F1");
            UpdateField(type, "AZ", txtAZ, "F3");
            UpdateField(type, "EL", txtEL, "F3");
            UpdateField(type, "Latitude", txtLat, "F8");
            UpdateField(type, "Longitude", txtLon, "F8");
            UpdateField(type, "Height", txtHeight, "F2");

            // Update status
            var availProp = type.GetProperty("AvailString") ?? type.GetProperty("Avail");
            if (availProp != null) txtAvail.Text = availProp.GetValue(_service)?.ToString() ?? "--";

            var tagTimeProp = type.GetProperty("TimeString") ?? type.GetProperty("TagTime");
            if (tagTimeProp != null) txtTagTime.Text = tagTimeProp.GetValue(_service)?.ToString() ?? "--";

            // Update timeout status
            var timeoutProp = type.GetProperty("IsTimeout");
            if (timeoutProp != null)
            {
                bool isTimeout = (bool)timeoutProp.GetValue(_service);
                txtTimeout.Text = isTimeout ? "TIMEOUT" : "ONLINE";
                txtTimeout.Foreground = isTimeout ?
                    (Brush)FindResource("AccentRedBrush") :
                    (Brush)FindResource("AccentGreenBrush");
                statusIndicator.Fill = isTimeout ?
                    (Brush)FindResource("AccentRedBrush") :
                    (Brush)FindResource("AccentGreenBrush");
            }
        }

        private void UpdateField(Type type, string propName, System.Windows.Controls.TextBlock textBlock, string format = null)
        {
            var prop = type.GetProperty(propName);
            if (prop != null)
            {
                var value = prop.GetValue(_service);
                if (value != null)
                {
                    if (format != null && value is IFormattable formattable)
                        textBlock.Text = formattable.ToString(format, null);
                    else
                        textBlock.Text = value.ToString();
                }
            }
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new Microsoft.Win32.SaveFileDialog
            {
                Filter = "Data Files|*.dat|All Files|*.*",
                FileName = $"{_sensorName}_{DateTime.Now:yyyyMMdd_HHmmss}.dat"
            };
            if (dlg.ShowDialog() == true)
            {
                var method = _service?.GetType().GetMethod("StartSave");
                method?.Invoke(_service, new object[] { dlg.FileName });
                txtWindowStatus.Text = $"Saving to: {dlg.FileName}";
                AppendLog($"Started saving to {dlg.FileName}");
            }
        }

        private void BtnStopSave_Click(object sender, RoutedEventArgs e)
        {
            var method = _service?.GetType().GetMethod("StopSave");
            method?.Invoke(_service, null);
            txtWindowStatus.Text = "Save stopped";
            AppendLog("Save stopped");
        }

        private void BtnComSettings_Click(object sender, RoutedEventArgs e)
        {
            var settingsWindow = new ComSettingsWindow(_sensorName, _service);
            settingsWindow.Owner = this;
            settingsWindow.ShowDialog();
        }

        private void BtnReset_Click(object sender, RoutedEventArgs e)
        {
            txtRawX.Text = "0"; txtRawY.Text = "0"; txtRawZ.Text = "0";
            txtSR.Text = "0.0"; txtAZ.Text = "0.000"; txtEL.Text = "0.000";
            AppendLog("Display reset");
        }

        private void BtnClose_Click(object sender, RoutedEventArgs e) { Close(); }

        private void AppendLog(string message)
        {
            txtLog.AppendText($"[{DateTime.Now:HH:mm:ss}] {message}\n");
            txtLog.ScrollToEnd();
        }

        protected override void OnClosed(EventArgs e)
        {
            _updateTimer?.Stop();
            base.OnClosed(e);
        }
    }
}
