using System;
using System.Runtime.InteropServices;
using FEP.WPF.Communication;
using FEP.WPF.Constants;
using FEP.WPF.Models;

namespace FEP.WPF.Services
{
    /// <summary>
    /// VirtualSensorService - from VirtualSensor.h
    /// Sends VirtualPacket data to RCCS for virtual sensor display.
    /// </summary>
    public class VirtualSensorService : IDisposable
    {
        private UDPManager _virtualUDP;

        public VirtualSensorService()
        {
            _virtualUDP = new UDPManager(0);
        }

        public void SendVirtualPacket(VirtualPacket packet, int port)
        {
            byte[] data = UDPManager.StructToBytes(packet);
            _virtualUDP.SendBuffer(RCCSConstants.RCCSBroadcastIP, port, data);
        }

        public void SendVirtualPacket(double lat, double lon, double height, int channelID, int sensorType, int port)
        {
            var vp = new VirtualPacket
            {
                HostID = 12,
                TagTime = 0,
                ChannelID = channelID,
                SensorType = sensorType,
                latitude = lat,
                longtitude = lon,
                height = height
            };
            SendVirtualPacket(vp, port);
        }

        public void Dispose() { _virtualUDP?.Dispose(); }
    }
}
