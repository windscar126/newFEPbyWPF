using System;
using System.Runtime.InteropServices;
using FEP.WPF.Communication;
using FEP.WPF.Constants;
using FEP.WPF.Models;

namespace FEP.WPF.Services
{
    /// <summary>
    /// SlaveDataService - from main.cpp
    /// Forwards slave data to specific UDP ports for each sensor.
    /// CBand1 -> Port 7701, CBand2 -> Port 7801
    /// </summary>
    public class SlaveDataService : IDisposable
    {
        private UDPManager _cband1SlaveUDP;
        private UDPManager _cband2SlaveUDP;

        public event EventHandler<string> StatusChanged;

        public SlaveDataService()
        {
            _cband1SlaveUDP = new UDPManager(0);
            _cband2SlaveUDP = new UDPManager(0);
        }

        public void SendCBand1Slave(TCBandSlave slaveData)
        {
            byte[] data = UDPManager.StructToBytes(slaveData);
            _cband1SlaveUDP.SendBuffer(RCCSConstants.RCCSBroadcastIP, RCCSConstants.CBand1SlavePort, data);
        }

        public void SendCBand2Slave(TCBandSlave slaveData)
        {
            byte[] data = UDPManager.StructToBytes(slaveData);
            _cband2SlaveUDP.SendBuffer(RCCSConstants.RCCSBroadcastIP, RCCSConstants.CBand2SlavePort, data);
        }

        public void SendTPQSlave(TTPQSlave slaveData, int port)
        {
            byte[] data = UDPManager.StructToBytes(slaveData);
            _cband1SlaveUDP.SendBuffer(RCCSConstants.RCCSBroadcastIP, port, data);
        }

        public void Dispose()
        {
            _cband1SlaveUDP?.Dispose();
            _cband2SlaveUDP?.Dispose();
        }
    }
}
