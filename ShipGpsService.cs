using System;
using System.Timers;
using FEP.WPF.Communication;
using FEP.WPF.Constants;
using FEP.WPF.Models;
using FEP.WPF.Utilities;

namespace FEP.WPF.Services
{
    /// <summary>
    /// ShipGps Service - from ShipGps.cpp
    /// Receives ship GPS NMEA data via serial port.
    /// </summary>
    public class ShipGpsService : IDisposable
    {
        private SerialPortManager _comPort;
        private Timer _timeoutTimer;
        private bool _timeout = true;
        private bool _saveFlag = false;
        private System.IO.StreamWriter _dataFile;

        public double Latitude { get; private set; }
        public double Longitude { get; private set; }
        public double Height { get; private set; }
        public double Speed { get; private set; }
        public double Course { get; private set; }
        public string TimeString { get; private set; }
        public bool IsTimeout => _timeout;

        public event EventHandler DataUpdated;
        public event EventHandler TimeoutOccurred;

        public ShipGpsService()
        {
            _timeoutTimer = new Timer(2000);
            _timeoutTimer.Elapsed += (s, e) => { if (_timeout) TimeoutOccurred?.Invoke(this, EventArgs.Empty); _timeout = true; };
        }

        public void Initialize(int comNumber, int baudRate = 4800)
        {
            _comPort = new SerialPortManager();
            _comPort.SetTrigger("\r\n");
            _comPort.TriggerDataReceived += ComPort_TriggerDataReceived;
            _comPort.Open(comNumber, baudRate);
            _timeoutTimer.Start();
        }

        private void ComPort_TriggerDataReceived(object sender, string data)
        {
            if (data.Contains("GGA") || data.Contains("RMC"))
            {
                _timeout = false;
                DecodeNMEA(data);
            }
        }

        private void DecodeNMEA(string sentence)
        {
            try
            {
                string[] parts = sentence.Split(',');
                if (sentence.Contains("GGA") && parts.Length >= 10)
                {
                    // Similar to GPS decode
                    if (parts.Length > 2 && parts[2].Length > 0)
                    {
                        int latDeg = int.Parse(parts[2].Substring(0, 2));
                        double latMin = double.Parse(parts[2].Substring(2));
                        Latitude = latDeg + latMin / 60.0;
                        if (parts[3] == "S") Latitude = -Latitude;
                    }
                    if (parts.Length > 4 && parts[4].Length > 0)
                    {
                        int lonDeg = int.Parse(parts[4].Substring(0, 3));
                        double lonMin = double.Parse(parts[4].Substring(3));
                        Longitude = lonDeg + lonMin / 60.0;
                        if (parts[5] == "W") Longitude = -Longitude;
                    }
                    if (parts.Length > 9) double.TryParse(parts[9], out double h);
                }
                DataUpdated?.Invoke(this, EventArgs.Empty);
                if (_saveFlag && _dataFile != null) _dataFile.WriteLine(sentence);
            }
            catch { }
        }

        public void StartSave(string path) { _dataFile = new System.IO.StreamWriter(path, true); _saveFlag = true; }
        public void StopSave() { _saveFlag = false; _dataFile?.Close(); _dataFile = null; }
        public void Dispose() { _timeoutTimer?.Dispose(); _comPort?.Dispose(); _dataFile?.Dispose(); }
    }
}
