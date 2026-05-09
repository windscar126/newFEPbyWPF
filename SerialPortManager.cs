using System;
using System.IO.Ports;
using System.Text;
using System.Threading;

namespace FEP.WPF.Communication
{
    public class SerialPortManager : IDisposable
    {
        private SerialPort _port;
        private byte[] _syncPattern;
        private byte[] _buffer = new byte[4096];
        private int _bufferPos = 0;
        private bool _isOpen;

        public event EventHandler<SerialDataReceivedEventArgs> DataReceived;
        public event EventHandler<string> TriggerDataReceived;
        public bool IsOpen => _isOpen;
        public int ComNumber { get; private set; }
        public int BaudRate { get; private set; }

        public SerialPortManager()
        {
        }

        public void Open(int comNumber, int baudRate, int dataBits = 8,
            Parity parity = Parity.None, StopBits stopBits = StopBits.One)
        {
            if (_isOpen) Close();
            ComNumber = comNumber;
            BaudRate = baudRate;
            _port = new SerialPort($"COM{comNumber}", baudRate, parity, dataBits, stopBits);
            _port.DataReceived += Port_DataReceived;
            _port.ReadTimeout = 1000;
            _port.Open();
            _isOpen = true;
        }

        public void SetSyncPattern(byte[] pattern)
        {
            _syncPattern = pattern;
        }

        public void SetTrigger(string trigger)
        {
            _syncPattern = Encoding.ASCII.GetBytes(trigger);
        }

        private void Port_DataReceived(object sender, System.IO.Ports.SerialDataReceivedEventArgs e)
        {
            try
            {
                int bytesToRead = _port.BytesToRead;
                byte[] data = new byte[bytesToRead];
                _port.Read(data, 0, bytesToRead);

                if (_syncPattern != null && _syncPattern.Length > 0)
                {
                    // Buffer and look for sync pattern
                    Array.Copy(data, 0, _buffer, _bufferPos, Math.Min(data.Length, _buffer.Length - _bufferPos));
                    _bufferPos += data.Length;

                    int syncIdx = FindPattern(_buffer, _bufferPos, _syncPattern);
                    if (syncIdx >= 0)
                    {
                        byte[] packet = new byte[syncIdx];
                        Array.Copy(_buffer, 0, packet, 0, syncIdx);
                        // Shift buffer
                        int remaining = _bufferPos - syncIdx - _syncPattern.Length;
                        if (remaining > 0)
                            Array.Copy(_buffer, syncIdx + _syncPattern.Length, _buffer, 0, remaining);
                        _bufferPos = remaining > 0 ? remaining : 0;

                        string triggerStr = Encoding.ASCII.GetString(packet);
                        TriggerDataReceived?.Invoke(this, triggerStr);
                    }
                }
                else
                {
                    DataReceived?.Invoke(this, new SerialDataReceivedEventArgs(data));
                }
            }
            catch { }
        }

        private int FindPattern(byte[] buffer, int length, byte[] pattern)
        {
            for (int i = 0; i <= length - pattern.Length; i++)
            {
                bool found = true;
                for (int j = 0; j < pattern.Length; j++)
                {
                    if (buffer[i + j] != pattern[j]) { found = false; break; }
                }
                if (found) return i;
            }
            return -1;
        }

        public void Write(byte[] data) { if (_isOpen) _port.Write(data, 0, data.Length); }
        public void Write(string text) { if (_isOpen) _port.Write(text); }

        public void Close()
        {
            if (_port != null && _port.IsOpen)
            {
                _port.DataReceived -= Port_DataReceived;
                _port.Close();
            }
            _isOpen = false;
        }

        public void Dispose() { Close(); _port?.Dispose(); }
    }

    public class SerialDataReceivedEventArgs : EventArgs
    {
        public byte[] Data { get; }
        public int Length => Data?.Length ?? 0;
        public SerialDataReceivedEventArgs(byte[] data) { Data = data; }
    }
}
