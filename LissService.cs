using System;
using System.Timers;
using FEP.WPF.Communication;
using FEP.WPF.Constants;
using FEP.WPF.Models;
using FEP.WPF.Utilities;

namespace FEP.WPF.Services
{
    /// <summary>
    /// Liss Service - from Liss.cpp
    /// Receives LISS data via serial port.
    /// </summary>
    public class LissService : IDisposable
    {
        private SerialPortManager _comPort;
        private Timer _timeoutTimer;
        private bool _timeout = true;
        private bool _saveFlag = false;
        private System.IO.FileStream _dataFile;

        public int RawX { get; private set; }
        public int RawY { get; private set; }
        public int RawZ { get; private set; }
        public double SR { get; private set; }
        public double AZ { get; private set; }
        public double EL { get; private set; }
        public bool IsTimeout => _timeout;

        public event EventHandler DataUpdated;
        public event EventHandler TimeoutOccurred;

        public LissService()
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
            if (e.Data.Length >= 12)
            {
                RawX = BitConverter.ToInt32(e.Data, 0);
                RawY = BitConverter.ToInt32(e.Data, 4);
                RawZ = BitConverter.ToInt32(e.Data, 8);
                Functions.XYZ2SRAzEl(RawX, RawY, RawZ, out double sr, out double az, out double el);
                SR = sr; AZ = az; EL = el;
            }
            DataUpdated?.Invoke(this, EventArgs.Empty);
            if (_saveFlag && _dataFile != null) _dataFile.Write(e.Data, 0, e.Data.Length);
        }

        public void StartSave(string path) { _dataFile = new System.IO.FileStream(path, System.IO.FileMode.Create); _saveFlag = true; }
        public void StopSave() { _saveFlag = false; _dataFile?.Close(); _dataFile = null; }
        public void Dispose() { _timeoutTimer?.Dispose(); _comPort?.Dispose(); _dataFile?.Dispose(); }
    }
}
