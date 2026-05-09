using System;
using System.Net;
using System.Net.Sockets;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using FEP.WPF.Constants;

namespace FEP.WPF.Communication
{
    public class UDPManager : IDisposable
    {
        private UdpClient _client;
        private CancellationTokenSource _cts;
        private readonly int _localPort;
        private bool _isListening;

        public event EventHandler<UDPDataReceivedEventArgs> DataReceived;
        public bool IsListening => _isListening;
        public int LocalPort => _localPort;

        public UDPManager(int localPort)
        {
            _localPort = localPort;
        }

        public void StartListening()
        {
            if (_isListening) return;
            _client = new UdpClient(_localPort);
            _client.EnableBroadcast = true;
            _cts = new CancellationTokenSource();
            _isListening = true;
            Task.Run(() => ReceiveLoop(_cts.Token));
        }

        public void StopListening()
        {
            _isListening = false;
            _cts?.Cancel();
            _client?.Close();
            _client = null;
        }

        private async Task ReceiveLoop(CancellationToken token)
        {
            while (!token.IsCancellationRequested && _isListening)
            {
                try
                {
                    var result = await _client.ReceiveAsync();
                    DataReceived?.Invoke(this, new UDPDataReceivedEventArgs(result.Buffer, result.RemoteEndPoint));
                }
                catch (ObjectDisposedException) { break; }
                catch (SocketException) { if (token.IsCancellationRequested) break; }
            }
        }

        public void SendBuffer(string ip, int port, byte[] data)
        {
            using (var sender = new UdpClient())
            {
                sender.EnableBroadcast = true;
                sender.Send(data, data.Length, new IPEndPoint(IPAddress.Parse(ip), port));
            }
        }

        public void SendBuffer(string ip, int port, byte[] data, int length)
        {
            using (var sender = new UdpClient())
            {
                sender.EnableBroadcast = true;
                sender.Send(data, length, new IPEndPoint(IPAddress.Parse(ip), port));
            }
        }

        public static byte[] StructToBytes<T>(T structure) where T : struct
        {
            int size = Marshal.SizeOf(structure);
            byte[] arr = new byte[size];
            IntPtr ptr = Marshal.AllocHGlobal(size);
            try
            {
                Marshal.StructureToPtr(structure, ptr, true);
                Marshal.Copy(ptr, arr, 0, size);
            }
            finally { Marshal.FreeHGlobal(ptr); }
            return arr;
        }

        public static T BytesToStruct<T>(byte[] data) where T : struct
        {
            int size = Marshal.SizeOf(typeof(T));
            if (data.Length < size) throw new ArgumentException("Data too short");
            IntPtr ptr = Marshal.AllocHGlobal(size);
            try
            {
                Marshal.Copy(data, 0, ptr, size);
                return Marshal.PtrToStructure<T>(ptr);
            }
            finally { Marshal.FreeHGlobal(ptr); }
        }

        public void Dispose()
        {
            StopListening();
            _cts?.Dispose();
        }
    }

    public class UDPDataReceivedEventArgs : EventArgs
    {
        public byte[] Data { get; }
        public IPEndPoint RemoteEndPoint { get; }
        public int Size => Data?.Length ?? 0;
        public UDPDataReceivedEventArgs(byte[] data, IPEndPoint ep) { Data = data; RemoteEndPoint = ep; }
    }
}
