using System;
using FEP.WPF.Communication;
using FEP.WPF.Constants;
using FEP.WPF.Models;
using FEP.WPF.Utilities;

namespace FEP.WPF.Services
{
    /// <summary>
    /// TOAME Service - from TOAME.cpp
    /// Receives TOAME radar data via UDP.
    /// </summary>
    public class TOAMEService : IDisposable
    {
        private UDPManager _udpReceiver;

        public int RawX { get; private set; }
        public int RawY { get; private set; }
        public int RawZ { get; private set; }
        public double SR { get; private set; }
        public double AZ { get; private set; }
        public double EL { get; private set; }

        public event EventHandler DataUpdated;

        public TOAMEService() { }

        public void Initialize(int udpPort)
        {
            _udpReceiver = new UDPManager(udpPort);
            _udpReceiver.DataReceived += UdpReceiver_DataReceived;
            _udpReceiver.StartListening();
        }

        private void UdpReceiver_DataReceived(object sender, UDPDataReceivedEventArgs e)
        {
            if (e.Size >= 12)
            {
                RawX = BitConverter.ToInt32(e.Data, 0);
                RawY = BitConverter.ToInt32(e.Data, 4);
                RawZ = BitConverter.ToInt32(e.Data, 8);
                Functions.XYZ2SRAzEl(RawX, RawY, RawZ, out double sr, out double az, out double el);
                SR = sr; AZ = az; EL = el;
                DataUpdated?.Invoke(this, EventArgs.Empty);
            }
        }

        public void Dispose() { _udpReceiver?.Dispose(); }
    }
}
