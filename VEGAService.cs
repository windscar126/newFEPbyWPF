using System;
using System.Timers;
using FEP.WPF.Communication;
using FEP.WPF.Constants;
using FEP.WPF.Models;
using FEP.WPF.Utilities;

namespace FEP.WPF.Services
{
    /// <summary>
    /// VEGA Service - from VEGA1.cpp
    /// Receives VEGA tracking data via serial port (old/new protocol).
    /// Supports both 250ms and 500ms modes.
    /// </summary>
    public class VEGAService : IDisposable
    {
        private SerialPortManager _comPort;
        private UDPManager _tick250msUDP;
        private UDPManager _tick500msUDP;
        private Timer _timeoutTimer;
        private bool _timeout = true;
        private byte[] _rxBuffer = new byte[4096];
        private int _rxPos = 0;
        private bool _saveFlag = false;
        private System.IO.FileStream _dataFile;

        // VEGA data
        public double Latitude { get; private set; }
        public double Longitude { get; private set; }
        public double Height { get; private set; }
        public int RawX { get; private set; }
        public int RawY { get; private set; }
        public int RawZ { get; private set; }
        public double SR { get; private set; }
        public double AZ { get; private set; }
        public double EL { get; private set; }
        public int ModeIndex { get; set; } // 0=500ms, other=250ms
        public bool TxEnabled { get; set; }
        public bool IsTimeout => _timeout;

        // Reference position
        public double RefLat { get; set; }
        public double RefLon { get; set; }
        public double RefH { get; set; }

        public event EventHandler DataUpdated;
        public event EventHandler TimeoutOccurred;

        public VEGAService()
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

        public void InitializeUDP(int tick250Port, int tick500Port)
        {
            _tick250msUDP = new UDPManager(tick250Port);
            _tick250msUDP.DataReceived += Tick250_DataReceived;
            _tick250msUDP.StartListening();

            _tick500msUDP = new UDPManager(tick500Port);
            _tick500msUDP.DataReceived += Tick500_DataReceived;
            _tick500msUDP.StartListening();
        }

        private void Tick250_DataReceived(object sender, UDPDataReceivedEventArgs e)
        {
            if (TxEnabled && ModeIndex != 0) SendVEGAData();
        }

        private void Tick500_DataReceived(object sender, UDPDataReceivedEventArgs e)
        {
            if (TxEnabled && ModeIndex == 0) SendVEGAData();
        }

        private void SendVEGAData()
        {
            // Send current position data to RCCS via serial
            if (_comPort != null && _comPort.IsOpen)
            {
                // Build VEGA response packet
                byte[] txData = BuildVEGAPacket();
                _comPort.Write(txData);
            }
        }

        private byte[] BuildVEGAPacket()
        {
            // Build packet based on current Lat/Lon/H
            byte[] packet = new byte[32];
            // Header
            packet[0] = 0xEB; packet[1] = 0x90;
            // Lat/Lon/H encoded
            byte[] latBytes = BitConverter.GetBytes(Latitude);
            byte[] lonBytes = BitConverter.GetBytes(Longitude);
            byte[] hBytes = BitConverter.GetBytes(Height);
            Array.Copy(latBytes, 0, packet, 2, 8);
            Array.Copy(lonBytes, 0, packet, 10, 8);
            Array.Copy(hBytes, 0, packet, 18, 8);
            return packet;
        }

        private void ComPort_DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            Array.Copy(e.Data, 0, _rxBuffer, _rxPos, Math.Min(e.Data.Length, _rxBuffer.Length - _rxPos));
            _rxPos += e.Data.Length;
            ProcessBuffer();
        }

        private void ProcessBuffer()
        {
            for (int i = 0; i < _rxPos - 1; i++)
            {
                if (_rxBuffer[i] == 0xEB && _rxBuffer[i + 1] == 0x90)
                {
                    if (i >= 10)
                    {
                        byte[] packet = new byte[i];
                        Array.Copy(_rxBuffer, 0, packet, 0, i);
                        ProcessPacket(packet);
                    }
                    int remaining = _rxPos - i;
                    Array.Copy(_rxBuffer, i, _rxBuffer, 0, remaining);
                    _rxPos = remaining;
                    return;
                }
            }
        }

        private void ProcessPacket(byte[] packet)
        {
            _timeout = false;
            // Decode VEGA position data
            if (packet.Length >= 24)
            {
                Latitude = BitConverter.ToDouble(packet, 0);
                Longitude = BitConverter.ToDouble(packet, 8);
                Height = BitConverter.ToDouble(packet, 16);

                // Convert to XYZ
                Functions.LatLon2XYZ(Latitude, Longitude, Height, RefLat, RefLon, RefH,
                    out double x, out double y, out double z, 1);
                RawX = (int)x; RawY = (int)y; RawZ = (int)z;
                Functions.XYZ2SRAzEl(x, y, z, out double sr, out double az, out double el);
                SR = sr; AZ = az; EL = el;
            }
            DataUpdated?.Invoke(this, EventArgs.Empty);
            if (_saveFlag && _dataFile != null) _dataFile.Write(packet, 0, packet.Length);
        }

        public void StartSave(string path) { _dataFile = new System.IO.FileStream(path, System.IO.FileMode.Create); _saveFlag = true; }
        public void StopSave() { _saveFlag = false; _dataFile?.Close(); _dataFile = null; }
        public void Dispose() { _timeoutTimer?.Dispose(); _comPort?.Dispose(); _tick250msUDP?.Dispose(); _tick500msUDP?.Dispose(); _dataFile?.Dispose(); }
    }
}
