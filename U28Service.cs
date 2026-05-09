using System;
using System.Timers;
using FEP.WPF.Communication;
using FEP.WPF.Constants;
using FEP.WPF.Models;
using FEP.WPF.Utilities;

namespace FEP.WPF.Services
{
    /// <summary>
    /// U28 Service - from U28.cpp
    /// Receives U28 GPS data via serial port.
    /// </summary>
    public class U28Service : IDisposable
    {
        private SerialPortManager _comPort;
        private Timer _timeoutTimer;
        private bool _timeout = true;
        private bool _saveFlag = false;
        private System.IO.FileStream _dataFile;

        public double Latitude { get; private set; }
        public double Longitude { get; private set; }
        public double Height { get; private set; }
        public int RawX { get; private set; }
        public int RawY { get; private set; }
        public int RawZ { get; private set; }
        public bool IsTimeout => _timeout;

        public double RefLat { get; set; }
        public double RefLon { get; set; }
        public double RefH { get; set; }

        public event EventHandler DataUpdated;
        public event EventHandler TimeoutOccurred;

        public U28Service()
        {
            _timeoutTimer = new Timer(2000);
            _timeoutTimer.Elapsed += (s, e) => { if (_timeout) TimeoutOccurred?.Invoke(this, EventArgs.Empty); _timeout = true; };
        }

        public void Initialize(int comNumber, int baudRate = 9600)
        {
            _comPort = new SerialPortManager();
            _comPort.DataReceived += ComPort_DataReceived;
            _comPort.Open(comNumber, baudRate);
            _timeoutTimer.Start();
        }

        private void ComPort_DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            _timeout = false;
            ProcessData(e.Data);
        }

        private void ProcessData(byte[] data)
        {
            // U28 protocol decode
            if (data.Length >= 24)
            {
                Latitude = BitConverter.ToDouble(data, 0);
                Longitude = BitConverter.ToDouble(data, 8);
                Height = BitConverter.ToDouble(data, 16);
                Functions.LatLon2XYZ(Latitude, Longitude, Height, RefLat, RefLon, RefH,
                    out double x, out double y, out double z, 0);
                RawX = (int)x; RawY = (int)y; RawZ = (int)z;
            }
            DataUpdated?.Invoke(this, EventArgs.Empty);
            if (_saveFlag && _dataFile != null) _dataFile.Write(data, 0, data.Length);
        }

        public void StartSave(string path) { _dataFile = new System.IO.FileStream(path, System.IO.FileMode.Create); _saveFlag = true; }
        public void StopSave() { _saveFlag = false; _dataFile?.Close(); _dataFile = null; }
        public void Dispose() { _timeoutTimer?.Dispose(); _comPort?.Dispose(); _dataFile?.Dispose(); }
    }
}
