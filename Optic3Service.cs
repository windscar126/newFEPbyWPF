using System;
using FEP.WPF.Communication;
using FEP.WPF.Constants;
using FEP.WPF.Models;
using FEP.WPF.Utilities;

namespace FEP.WPF.Services
{
    /// <summary>
    /// Optic3 Service - from optic3.cpp
    /// Receives Optic3 data via UDP.
    /// </summary>
    public class Optic3Service : IDisposable
    {
        private UDPManager _udpReceiver;
        private UDPManager _udpSender;

        public int RawX { get; private set; }
        public int RawY { get; private set; }
        public int RawZ { get; private set; }
        public int LockStatus { get; private set; }
        public double SR { get; private set; }
        public double AZ { get; private set; }
        public double EL { get; private set; }

        public event EventHandler DataUpdated;

        public Optic3Service() { }

        public void Initialize(int rxPort)
        {
            _udpReceiver = new UDPManager(rxPort);
            _udpReceiver.DataReceived += UdpReceiver_DataReceived;
            _udpReceiver.StartListening();
            _udpSender = new UDPManager(0);
        }

        private void UdpReceiver_DataReceived(object sender, UDPDataReceivedEventArgs e)
        {
            if (e.Size >= 13)
            {
                RawX = BitConverter.ToInt32(e.Data, 0);
                RawY = BitConverter.ToInt32(e.Data, 4);
                RawZ = BitConverter.ToInt32(e.Data, 8);
                LockStatus = e.Data[12];
                Functions.XYZ2SRAzEl(RawX, RawY, RawZ, out double sr, out double az, out double el);
                SR = sr; AZ = az; EL = el;
                // Forward to port 50003
                _udpSender.SendBuffer(RCCSConstants.Optic3IP, RCCSConstants.Optic3Port, e.Data);
                DataUpdated?.Invoke(this, EventArgs.Empty);
            }
        }

        public void Dispose() { _udpReceiver?.Dispose(); _udpSender?.Dispose(); }
    }
}
