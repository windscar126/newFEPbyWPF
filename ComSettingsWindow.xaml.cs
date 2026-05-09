using System;
using System.IO.Ports;
using System.Windows;

namespace FEP.WPF.Views
{
    public partial class ComSettingsWindow : Window
    {
        private string _sensorName;
        private object _service;

        public ComSettingsWindow(string sensorName, object service)
        {
            InitializeComponent();
            _sensorName = sensorName;
            _service = service;
            txtSettingsTitle.Text = $"{sensorName} - COM Settings";
            LoadComPorts();
        }

        // Parameterless constructor for XAML
        public ComSettingsWindow() { InitializeComponent(); LoadComPorts(); }

        private void LoadComPorts()
        {
            string[] ports = SerialPort.GetPortNames();
            foreach (var port in ports)
                cboComPort.Items.Add(port);
            if (cboComPort.Items.Count > 0)
                cboComPort.SelectedIndex = 0;
        }

        private void BtnApply_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string portName = cboComPort.SelectedItem?.ToString() ?? "COM1";
                int comNumber = int.Parse(portName.Replace("COM", ""));
                int baudRate = int.Parse(((System.Windows.Controls.ComboBoxItem)cboBaudRate.SelectedItem).Content.ToString());

                var method = _service?.GetType().GetMethod("Initialize");
                if (method != null)
                {
                    var parameters = method.GetParameters();
                    if (parameters.Length >= 2)
                        method.Invoke(_service, new object[] { comNumber, baudRate });
                    else if (parameters.Length == 1)
                        method.Invoke(_service, new object[] { comNumber });
                }
                MessageBox.Show($"Applied: {portName} @ {baudRate}", "Success", MessageBoxButton.OK);
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e) { Close(); }
    }
}
