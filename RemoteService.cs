using System;
using FEP.WPF.Communication;
using FEP.WPF.Constants;
using FEP.WPF.Models;
using FEP.WPF.Utilities;

namespace FEP.WPF.Services
{
    /// <summary>
    /// Remote Service - from Remote1.cpp
    /// Receives remote FEP data via UDP.
    /// </summary>
    public class RemoteService : IDisposable
    {
        private UDPManager _udpReceiver;

        public TRemoteFormat RemoteData { get; private set; }
        public event EventHandler DataUpdated;

        public RemoteService() { }

        public void Initialize(int udpPort)
        {
            _udpReceiver = new UDPManager(udpPort);
            _udpReceiver.DataReceived += UdpReceiver_DataReceived;
            _udpReceiver.StartListening();
        }

        private void UdpReceiver_DataReceived(object sender, UDPDataReceivedEventArgs e)
        {
            if (e.Size >= System.Runtime.InteropServices.Marshal.SizeOf(typeof(TRemoteFormat)))
            {
                RemoteData = UDPManager.BytesToStruct<TRemoteFormat>(e.Data);
                DataUpdated?.Invoke(this, EventArgs.Empty);
            }
        }

        public void Dispose() { _udpReceiver?.Dispose(); }
    }
}
