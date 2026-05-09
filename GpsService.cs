using System;
using System.Text;
using System.Timers;
using FEP.WPF.Communication;
using FEP.WPF.Constants;
using FEP.WPF.Models;
using FEP.WPF.Utilities;

namespace FEP.WPF.Services
{
    /// <summary>
    /// GPS Service - from Gps.cpp
    /// Receives NMEA GGA sentences via serial port, decodes position data.
    /// </summary>
    public class GpsService : IDisposable
    {
        private SerialPortManager _comPort;
        private Timer _timeoutTimer;
        private bool _timeout = true;
        private bool _bGpsSave = false;
        private System.IO.StreamWriter _dataFile;

        // GPS data
        public double Latitude { get; private set; }
        public double Longitude { get; private set; }
        public double Height { get; private set; }
        public double Lat84 { get; private set; }
        public double Lon84 { get; private set; }
        public double H84 { get; private set; }
        public int Quality { get; private set; }
        public string TimeString { get; private set; }
        public string RawSentence { get; private set; }
        public bool IsTimeout => _timeout;
        public int ComNumber => _comPort?.ComNumber ?? 0;
        public int BaudRate => _comPort?.BaudRate ?? 0;

        // Reference position (from SYSTEMPARM)
        public double RefLat { get; set; }
        public double RefLon { get; set; }
        public double RefH { get; set; }

        public event EventHandler<GpsDataEventArgs> GpsDataUpdated;
        public event EventHandler TimeoutOccurred;
        public event EventHandler<string> StatusChanged;

        public GpsService()
        {
            _timeoutTimer = new Timer(2000);
            _timeoutTimer.Elapsed += TimeoutTimer_Elapsed;
        }

        public void Initialize(int comNumber, int baudRate = 9600)
        {
            try
            {
                _comPort = new SerialPortManager();
                _comPort.SetTrigger("\r\n");
                _comPort.TriggerDataReceived += ComPort_TriggerDataReceived;
                _comPort.Open(comNumber, baudRate);
                _timeoutTimer.Start();
                StatusChanged?.Invoke(this, "Ready");
            }
            catch (Exception ex)
            {
                StatusChanged?.Invoke(this, $"Error: {ex.Message}");
            }
        }

        private void ComPort_TriggerDataReceived(object sender, string data)
        {
            RawSentence = data;
            if (!data.Contains("GGA")) return;

            _timeout = false;
            DecodeGGA(data);
        }

        private void DecodeGGA(string sentence)
        {
            try
            {
                string[] parts = sentence.Split(',');
                if (parts.Length < 15) return;

                // Find GGA
                int ggaIdx = -1;
                for (int i = 0; i < parts.Length; i++)
                    if (parts[i].Contains("GGA")) { ggaIdx = i; break; }
                if (ggaIdx < 0) return;

                // Time
                if (parts.Length > ggaIdx + 1 && parts[ggaIdx + 1].Length >= 6)
                {
                    string t = parts[ggaIdx + 1];
                    TimeString = $"{t.Substring(0, 2)}:{t.Substring(2, 2)}:{t.Substring(4, 2)}";
                }

                // Latitude
                if (parts.Length > ggaIdx + 2 && parts[ggaIdx + 2].Length > 0)
                {
                    string latStr = parts[ggaIdx + 2];
                    int latDeg = int.Parse(latStr.Substring(0, 2));
                    double latMin = double.Parse(latStr.Substring(2));
                    Lat84 = latDeg + latMin / 60.0;
                    if (parts.Length > ggaIdx + 3 && parts[ggaIdx + 3] == "S") Lat84 = -Lat84;
                }

                // Longitude
                if (parts.Length > ggaIdx + 4 && parts[ggaIdx + 4].Length > 0)
                {
                    string lonStr = parts[ggaIdx + 4];
                    int lonDeg = int.Parse(lonStr.Substring(0, 3));
                    double lonMin = double.Parse(lonStr.Substring(3));
                    Lon84 = lonDeg + lonMin / 60.0;
                    if (parts.Length > ggaIdx + 5 && parts[ggaIdx + 5] == "W") Lon84 = -Lon84;
                }

                // Quality
                if (parts.Length > ggaIdx + 6)
                    int.TryParse(parts[ggaIdx + 6], out int q);

                // Height
                if (parts.Length > ggaIdx + 9)
                    double.TryParse(parts[ggaIdx + 9], out double h);

                H84 = Height;

                // Convert WGS84 to GRS67
                Functions.WGS84ToGRS67(Lat84, Lon84, H84, out double grsLat, out double grsLon, out double grsH);
                Latitude = grsLat;
                Longitude = grsLon;
                Height = grsH;

                GpsDataUpdated?.Invoke(this, new GpsDataEventArgs(Lat84, Lon84, H84, Latitude, Longitude, Height, TimeString));

                if (_bGpsSave && _dataFile != null)
                    _dataFile.WriteLine(RawSentence);
            }
            catch { }
        }

        private void TimeoutTimer_Elapsed(object sender, ElapsedEventArgs e)
        {
            if (_timeout)
                TimeoutOccurred?.Invoke(this, EventArgs.Empty);
            _timeout = true;
        }

        public void StartSave(string filePath)
        {
            _dataFile = new System.IO.StreamWriter(filePath, true);
            _bGpsSave = true;
        }

        public void StopSave()
        {
            _bGpsSave = false;
            _dataFile?.Close();
            _dataFile = null;
        }

        public void Dispose()
        {
            _timeoutTimer?.Stop();
            _timeoutTimer?.Dispose();
            _comPort?.Dispose();
            _dataFile?.Dispose();
        }
    }

    public class GpsDataEventArgs : EventArgs
    {
        public double Lat84 { get; }
        public double Lon84 { get; }
        public double H84 { get; }
        public double LatGRS67 { get; }
        public double LonGRS67 { get; }
        public double HGRS67 { get; }
        public string TimeString { get; }

        public GpsDataEventArgs(double lat84, double lon84, double h84,
            double latGrs, double lonGrs, double hGrs, string time)
        {
            Lat84 = lat84; Lon84 = lon84; H84 = h84;
            LatGRS67 = latGrs; LonGRS67 = lonGrs; HGRS67 = hGrs;
            TimeString = time;
        }
    }
}
