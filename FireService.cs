using System;
using FEP.WPF.Communication;
using FEP.WPF.Constants;
using FEP.WPF.Models;
using FEP.WPF.Utilities;

namespace FEP.WPF.Services
{
    /// <summary>
    /// Fire Control Service - from Fire.cpp
    /// Receives fire control data via UDP.
    /// </summary>
    public class FireService : IDisposable
    {
        private UDPManager _udpReceiver;
        private bool _saveFlag = false;
        private System.IO.FileStream _dataFile;

        public int Avail { get; private set; }
        public int TagTime { get; private set; }
        public int RawX { get; private set; }
        public int RawY { get; private set; }
        public int RawZ { get; private set; }
        public double SR { get; private set; }
        public double AZ { get; private set; }
        public double EL { get; private set; }
        public string AvailString { get; private set; }
        public string TimeString { get; private set; }

        public event EventHandler DataUpdated;

        public FireService() { }

        public void Initialize(int udpPort)
        {
            _udpReceiver = new UDPManager(udpPort);
            _udpReceiver.DataReceived += UdpReceiver_DataReceived;
            _udpReceiver.StartListening();
        }

        private void UdpReceiver_DataReceived(object sender, UDPDataReceivedEventArgs e)
        {
            if (e.Size >= 12) ProcessData(e.Data);
        }

        private void ProcessData(byte[] data)
        {
            RawX = BitConverter.ToInt32(data, 0);
            RawY = BitConverter.ToInt32(data, 4);
            RawZ = BitConverter.ToInt32(data, 8);
            Functions.XYZ2SRAzEl(RawX, RawY, RawZ, out double sr, out double az, out double el);
            SR = sr; AZ = az; EL = el;
            DataUpdated?.Invoke(this, EventArgs.Empty);
            if (_saveFlag && _dataFile != null) _dataFile.Write(data, 0, data.Length);
        }

        public void UpdateFromIOSendPacket(FEPData sensorData)
        {
            Avail = sensorData.Avail;
            RawX = sensorData.RawX; RawY = sensorData.RawY; RawZ = sensorData.RawZ;
            Functions.XYZ2SRAzEl(RawX, RawY, RawZ, out double sr, out double az, out double el);
            SR = sr; AZ = az; EL = el;
            switch (Avail) { case 0: AvailString = "0(unlock)"; break; case 1: AvailString = "1(lock)"; break; case 2: AvailString = "2(coast)"; break; case 3: AvailString = "3(comm error)"; break; }
            TimeString = Functions.RCCSTimeToASCII(sensorData.TagTime);
            DataUpdated?.Invoke(this, EventArgs.Empty);
        }

        public void StartSave(string path) { _dataFile = new System.IO.FileStream(path, System.IO.FileMode.Create); _saveFlag = true; }
        public void StopSave() { _saveFlag = false; _dataFile?.Close(); _dataFile = null; }
        public void Dispose() { _udpReceiver?.Dispose(); _dataFile?.Dispose(); }
    }
}
