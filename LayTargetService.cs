using System;
using System.Timers;
using FEP.WPF.Communication;
using FEP.WPF.Constants;
using FEP.WPF.Models;
using FEP.WPF.Utilities;

namespace FEP.WPF.Services
{
    /// <summary>
    /// LayTarget Service - from LayTarget.cpp
    /// Receives ship GPS data via serial port, calculates target position, sends VirtualPacket.
    /// </summary>
    public class LayTargetService : IDisposable
    {
        private SerialPortManager _comPort;
        private UDPManager _virtualUDP;
        private Timer _timeoutTimer;
        private bool _timeout = true;
        private bool _saveFlag = false;
        private System.IO.StreamWriter _dataFile;

        public double Latitude { get; private set; }
        public double Longitude { get; private set; }
        public double Height { get; private set; }
        public double Speed { get; private set; }
        public double Course { get; private set; }
        public int RawX { get; private set; }
        public int RawY { get; private set; }
        public int RawZ { get; private set; }
        public bool IsTimeout => _timeout;

        public double RefLat { get; set; }
        public double RefLon { get; set; }
        public double RefH { get; set; }

        public event EventHandler DataUpdated;
        public event EventHandler TimeoutOccurred;

        public LayTargetService()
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
            _virtualUDP = new UDPManager(0);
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
                // Decode position from GGA
                if (sentence.Contains("GGA") && parts.Length >= 10)
                {
                    // Parse lat/lon similar to GPS
                    for (int i = 0; i < parts.Length; i++)
                    {
                        if (parts[i].Contains("GGA") && parts.Length > i + 9)
                        {
                            if (parts[i + 2].Length > 0)
                            {
                                int latDeg = int.Parse(parts[i + 2].Substring(0, 2));
                                double latMin = double.Parse(parts[i + 2].Substring(2));
                                Latitude = latDeg + latMin / 60.0;
                                if (parts[i + 3] == "S") Latitude = -Latitude;
                            }
                            if (parts[i + 4].Length > 0)
                            {
                                int lonDeg = int.Parse(parts[i + 4].Substring(0, 3));
                                double lonMin = double.Parse(parts[i + 4].Substring(3));
                                Longitude = lonDeg + lonMin / 60.0;
                                if (parts[i + 5] == "W") Longitude = -Longitude;
                            }
                            break;
                        }
                    }
                }

                // Convert to XYZ
                Functions.LatLon2XYZ(Latitude, Longitude, Height, RefLat, RefLon, RefH,
                    out double x, out double y, out double z, 0);
                RawX = (int)x; RawY = (int)y; RawZ = (int)z;

                // Send VirtualPacket
                var vp = new VirtualPacket
                {
                    HostID = 12,
                    TagTime = 0,
                    ChannelID = RCCSConstants.UDL,
                    SensorType = 3,
                    latitude = Latitude,
                    longtitude = Longitude,
                    height = Height
                };
                byte[] vpData = UDPManager.StructToBytes(vp);
                _virtualUDP.SendBuffer(RCCSConstants.RCCSBroadcastIP, RCCSConstants.LocalUDLPort_GEMINI, vpData);

                DataUpdated?.Invoke(this, EventArgs.Empty);
                if (_saveFlag && _dataFile != null) _dataFile.WriteLine(sentence);
            }
            catch { }
        }

        public void StartSave(string path) { _dataFile = new System.IO.StreamWriter(path, true); _saveFlag = true; }
        public void StopSave() { _saveFlag = false; _dataFile?.Close(); _dataFile = null; }
        public void Dispose() { _timeoutTimer?.Dispose(); _comPort?.Dispose(); _virtualUDP?.Dispose(); _dataFile?.Dispose(); }
    }
}
