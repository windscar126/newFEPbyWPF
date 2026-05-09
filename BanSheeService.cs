using System;
using System.Timers;
using FEP.WPF.Communication;
using FEP.WPF.Constants;
using FEP.WPF.Models;
using FEP.WPF.Utilities;

namespace FEP.WPF.Services
{
    /// <summary>
    /// BanShee Service - from BanShee.cpp
    /// Receives BanShee UAV data via serial port.
    /// </summary>
    public class BanSheeService : IDisposable
    {
        private SerialPortManager _comPort;
        private UDPManager _virtualUDP;
        private Timer _timeoutTimer;
        private bool _timeout = true;
        private byte[] _rxBuffer = new byte[4096];
        private int _rxPos = 0;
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

        public BanSheeService()
        {
            _timeoutTimer = new Timer(2000);
            _timeoutTimer.Elapsed += (s, e) => { if (_timeout) TimeoutOccurred?.Invoke(this, EventArgs.Empty); _timeout = true; };
        }

        public void Initialize(int comNumber, int baudRate = 9600)
        {
            _comPort = new SerialPortManager();
            _comPort.DataReceived += ComPort_DataReceived;
            _comPort.Open(comNumber, baudRate);
            _virtualUDP = new UDPManager(0);
            _timeoutTimer.Start();
        }

        private void ComPort_DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            Array.Copy(e.Data, 0, _rxBuffer, _rxPos, Math.Min(e.Data.Length, _rxBuffer.Length - _rxPos));
            _rxPos += e.Data.Length;
            ProcessBuffer();
        }

        private void ProcessBuffer()
        {
            // Look for UAV_Control_Byte (0x11) and UAV_MESSAGE_ID (0x94)
            for (int i = 0; i < _rxPos - 1; i++)
            {
                if (_rxBuffer[i] == 0x11 && _rxBuffer[i + 1] == 0x94)
                {
                    if (_rxPos - i >= 32)
                    {
                        byte[] packet = new byte[32];
                        Array.Copy(_rxBuffer, i, packet, 0, 32);
                        ProcessPacket(packet);
                        int remaining = _rxPos - i - 32;
                        if (remaining > 0) Array.Copy(_rxBuffer, i + 32, _rxBuffer, 0, remaining);
                        _rxPos = remaining > 0 ? remaining : 0;
                        return;
                    }
                    break;
                }
            }
        }

        private void ProcessPacket(byte[] packet)
        {
            _timeout = false;
            // Decode BanShee position (Lat/Lon/H)
            if (packet.Length >= 20)
            {
                // Latitude and Longitude are encoded as integers
                int latRaw = BitConverter.ToInt32(packet, 4);
                int lonRaw = BitConverter.ToInt32(packet, 8);
                int hRaw = BitConverter.ToInt32(packet, 12);
                Latitude = latRaw / 1e7;
                Longitude = lonRaw / 1e7;
                Height = hRaw / 100.0;

                Functions.LatLon2XYZ(Latitude, Longitude, Height, RefLat, RefLon, RefH,
                    out double x, out double y, out double z, 0);
                RawX = (int)x; RawY = (int)y; RawZ = (int)z;

                // Send as VirtualPacket
                var vp = new VirtualPacket
                {
                    HostID = 12,
                    TagTime = 0,
                    ChannelID = 35,
                    SensorType = 3,
                    latitude = Latitude,
                    longtitude = Longitude,
                    height = Height
                };
                byte[] vpData = UDPManager.StructToBytes(vp);
                _virtualUDP.SendBuffer(RCCSConstants.RCCSBroadcastIP, RCCSConstants.virtualUDLPort, vpData);
            }
            DataUpdated?.Invoke(this, EventArgs.Empty);
            if (_saveFlag && _dataFile != null) _dataFile.Write(packet, 0, packet.Length);
        }

        public void StartSave(string path) { _dataFile = new System.IO.FileStream(path, System.IO.FileMode.Create); _saveFlag = true; }
        public void StopSave() { _saveFlag = false; _dataFile?.Close(); _dataFile = null; }
        public void Dispose() { _timeoutTimer?.Dispose(); _comPort?.Dispose(); _virtualUDP?.Dispose(); _dataFile?.Dispose(); }
    }
}
