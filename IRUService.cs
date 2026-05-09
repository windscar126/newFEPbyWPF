using System;
using System.Timers;
using FEP.WPF.Communication;
using FEP.WPF.Constants;
using FEP.WPF.Models;
using FEP.WPF.Utilities;

namespace FEP.WPF.Services
{
    /// <summary>
    /// IRU Service - from IRU1.cpp
    /// Receives IRU (Inertial Reference Unit) data via serial port.
    /// </summary>
    public class IRUService : IDisposable
    {
        private SerialPortManager _comPort;
        private Timer _timeoutTimer;
        private bool _timeout = true;
        private byte[] _rxBuffer = new byte[4096];
        private int _rxPos = 0;

        public double Azimuth { get; private set; }
        public double Elevation { get; private set; }
        public double Roll { get; private set; }
        public double Pitch { get; private set; }
        public double Yaw { get; private set; }
        public bool IsTimeout => _timeout;

        public event EventHandler DataUpdated;
        public event EventHandler TimeoutOccurred;

        public IRUService()
        {
            _timeoutTimer = new Timer(2000);
            _timeoutTimer.Elapsed += (s, e) => { if (_timeout) TimeoutOccurred?.Invoke(this, EventArgs.Empty); _timeout = true; };
        }

        public void Initialize(int comNumber, int baudRate = 9600)
        {
            _comPort = new SerialPortManager();
            _comPort.DataReceived += ComPort_DataReceived;
            _comPort.Open(comNumber, baudRate);
            _timeoutTimer.Start();
        }

        private void ComPort_DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            _timeout = false;
            Array.Copy(e.Data, 0, _rxBuffer, _rxPos, Math.Min(e.Data.Length, _rxBuffer.Length - _rxPos));
            _rxPos += e.Data.Length;
            ProcessBuffer();
        }

        private void ProcessBuffer()
        {
            for (int i = 0; i < _rxPos - 1; i++)
            {
                if (_rxBuffer[i] == 0xEB && _rxBuffer[i + 1] == 0x90)
                {
                    if (i >= 20)
                    {
                        byte[] packet = new byte[i];
                        Array.Copy(_rxBuffer, 0, packet, 0, i);
                        ProcessPacket(packet);
                    }
                    int rem = _rxPos - i;
                    Array.Copy(_rxBuffer, i, _rxBuffer, 0, rem);
                    _rxPos = rem;
                    return;
                }
            }
        }

        private void ProcessPacket(byte[] packet)
        {
            if (packet.Length >= 20)
            {
                // Decode IRU angles
                Functions.C3xToSingle(BitConverter.ToUInt32(packet, 0), out float az, 0);
                Functions.C3xToSingle(BitConverter.ToUInt32(packet, 4), out float el, 0);
                Functions.C3xToSingle(BitConverter.ToUInt32(packet, 8), out float roll, 0);
                Functions.C3xToSingle(BitConverter.ToUInt32(packet, 12), out float pitch, 0);
                Functions.C3xToSingle(BitConverter.ToUInt32(packet, 16), out float yaw, 0);
                Azimuth = az; Elevation = el; Roll = roll; Pitch = pitch; Yaw = yaw;
            }
            DataUpdated?.Invoke(this, EventArgs.Empty);
        }

        public void Dispose() { _timeoutTimer?.Dispose(); _comPort?.Dispose(); }
    }
}
