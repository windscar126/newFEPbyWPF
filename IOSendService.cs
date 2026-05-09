using System;
using System.Runtime.InteropServices;
using FEP.WPF.Communication;
using FEP.WPF.Constants;
using FEP.WPF.Models;

namespace FEP.WPF.Services
{
    /// <summary>
    /// IOSendService - from main.cpp RxUDPUDPRead
    /// Receives IOSendPacket from RCCS (port 7022), processes and forwards.
    /// </summary>
    public class IOSendService : IDisposable
    {
        private UDPManager _rxUDP;
        private IOSendPacket _currentPacket;
        private bool _packetReceived = false;

        public IOSendPacket CurrentPacket => _currentPacket;
        public bool IsReceiving => _packetReceived;

        public event EventHandler<IOSendPacket> PacketReceived;
        public event EventHandler<string> StatusChanged;

        public IOSendService()
        {
            _rxUDP = new UDPManager(RCCSConstants.RxUDPPort);
        }

        public void Initialize()
        {
            _rxUDP.DataReceived += RxUDP_DataReceived;
            _rxUDP.StartListening();
            StatusChanged?.Invoke(this, "Listening on port " + RCCSConstants.RxUDPPort);
        }

        private void RxUDP_DataReceived(object sender, UDPDataReceivedEventArgs e)
        {
            int packetSize = Marshal.SizeOf(typeof(IOSendPacket));
            if (e.Size >= packetSize)
            {
                try
                {
                    _currentPacket = UDPManager.BytesToStruct<IOSendPacket>(e.Data);
                    _packetReceived = true;

                    // Forward: Change HostID from 10 (RCCS->FEP) to 11 (FEP->RCCS)
                    if (_currentPacket.HostID == 10)
                    {
                        byte[] forwardData = new byte[e.Size];
                        Array.Copy(e.Data, forwardData, e.Size);
                        // Modify HostID to 11
                        forwardData[0] = 11; // Assuming HostID is first byte
                        _rxUDP.SendBuffer(RCCSConstants.RCCSBroadcastIP, RCCSConstants.RemoteFEP1Port, forwardData, e.Size);
                    }

                    PacketReceived?.Invoke(this, _currentPacket);
                }
                catch (Exception ex)
                {
                    StatusChanged?.Invoke(this, $"Error: {ex.Message}");
                }
            }
        }

        /// <summary>
        /// Get sensor data from current IOSendPacket by index
        /// </summary>
        public FEPData GetSensorData(int index)
        {
            if (!_packetReceived || index < 0 || index >= 24) return default;
            return _currentPacket.TrackSensor[index];
        }

        public void Dispose()
        {
            _rxUDP?.Dispose();
        }
    }
}
