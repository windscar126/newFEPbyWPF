using System;
using System.Timers;
using FEP.WPF.Communication;
using FEP.WPF.Constants;
using FEP.WPF.Models;
using FEP.WPF.Utilities;

namespace FEP.WPF.Services
{
    /// <summary>
    /// CBand Service - from cband1.cpp
    /// Receives C-Band tracking data via serial port with sync pattern 0xEB90.
    /// </summary>
    public class CBandService : IDisposable
    {
        private SerialPortManager _comPort;
        private Timer _timeoutTimer;
        private bool _timeout = true;
        private byte[] _syncPattern = { 0xEB, 0x90 };
        private byte[] _rxBuffer = new byte[4096];
        private int _rxPos = 0;
        private bool _saveFlag = false;
        private System.IO.FileStream _dataFile;

        // CBand data
        public int RawX { get; private set; }
        public int RawY { get; private set; }
        public int RawZ { get; private set; }
        public double SR { get; private set; }
        public double AZ { get; private set; }
        public double EL { get; private set; }
        public byte Status { get; private set; }
        public bool IsTimeout => _timeout;
        public int ComNumber => _comPort?.ComNumber ?? 0;

        // Reference position
        public double RefLat { get; set; }
        public double RefLon { get; set; }
        public double RefH { get; set; }

        public event EventHandler DataUpdated;
        public event EventHandler TimeoutOccurred;

        public CBandService()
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
            // Buffer incoming data and look for sync pattern
            Array.Copy(e.Data, 0, _rxBuffer, _rxPos, Math.Min(e.Data.Length, _rxBuffer.Length - _rxPos));
            _rxPos += e.Data.Length;

            // Search for 0xEB 0x90 sync
            for (int i = 0; i < _rxPos - 1; i++)
            {
                if (_rxBuffer[i] == 0xEB && _rxBuffer[i + 1] == 0x90)
                {
                    if (i >= 28) // minimum packet size
                    {
                        byte[] packet = new byte[i];
                        Array.Copy(_rxBuffer, 0, packet, 0, i);
                        ProcessPacket(packet);
                    }
                    // Shift buffer
                    int remaining = _rxPos - i;
                    Array.Copy(_rxBuffer, i, _rxBuffer, 0, remaining);
                    _rxPos = remaining;
                    break;
                }
            }
        }

        private void ProcessPacket(byte[] packet)
        {
            _timeout = false;
            if (packet.Length < 12) return;

            // Decode XYZ (format depends on old/new CBand protocol)
            RawX = BitConverter.ToInt32(packet, 0);
            RawY = BitConverter.ToInt32(packet, 4);
            RawZ = BitConverter.ToInt32(packet, 8);
            if (packet.Length > 12) Status = packet[12];

            Functions.XYZ2SRAzEl(RawX, RawY, RawZ, out double sr, out double az, out double el);
            SR = sr; AZ = az; EL = el;

            DataUpdated?.Invoke(this, EventArgs.Empty);

            if (_saveFlag && _dataFile != null)
                _dataFile.Write(packet, 0, packet.Length);
        }

        public void StartSave(string path)
        {
            _dataFile = new System.IO.FileStream(path, System.IO.FileMode.Create);
            _saveFlag = true;
        }

        public void StopSave() { _saveFlag = false; _dataFile?.Close(); _dataFile = null; }
        public void Dispose() { _timeoutTimer?.Dispose(); _comPort?.Dispose(); _dataFile?.Dispose(); }
    }
}
