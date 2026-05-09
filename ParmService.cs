using System;
using System.Runtime.InteropServices;
using System.Text;
using FEP.WPF.Communication;
using FEP.WPF.Constants;
using FEP.WPF.Models;

namespace FEP.WPF.Services
{
    /// <summary>
    /// ParmService - from main.cpp DisplayUDPUDPRead
    /// Sends "get_parmfile" request to port 7002 and receives SYSTEMPARM response.
    /// </summary>
    public class ParmService : IDisposable
    {
        private UDPManager _displayUDP;
        private SYSTEMPARM _systemParm;
        private bool _parmReceived = false;

        public SYSTEMPARM SystemParm => _systemParm;
        public bool IsParmReceived => _parmReceived;

        public event EventHandler<SYSTEMPARM> ParmReceived;
        public event EventHandler<string> StatusChanged;

        public ParmService()
        {
            _displayUDP = new UDPManager(RCCSConstants.DisplayUDPPort);
        }

        public void Initialize()
        {
            _displayUDP.DataReceived += DisplayUDP_DataReceived;
            _displayUDP.StartListening();
            StatusChanged?.Invoke(this, "Listening on port " + RCCSConstants.DisplayUDPPort);
        }

        /// <summary>
        /// Send "get_parmfile" request (original: FormCreate in main.cpp)
        /// </summary>
        public void RequestParmFile()
        {
            var request = new REQUESTPARM
            {
                HostID = 200,
                ClientID = 400,
                pattern = "get_parmfile"
            };

            byte[] data = new byte[Marshal.SizeOf(request)];
            IntPtr ptr = Marshal.AllocHGlobal(data.Length);
            try
            {
                Marshal.StructureToPtr(request, ptr, true);
                Marshal.Copy(ptr, data, 0, data.Length);
            }
            finally { Marshal.FreeHGlobal(ptr); }

            _displayUDP.SendBuffer(RCCSConstants.RCCSBroadcastIP, RCCSConstants.DisplayUDPPort, data);
            StatusChanged?.Invoke(this, "Sent get_parmfile request");
        }

        private void DisplayUDP_DataReceived(object sender, UDPDataReceivedEventArgs e)
        {
            int parmSize = Marshal.SizeOf(typeof(SYSTEMPARM));
            if (e.Size >= parmSize)
            {
                try
                {
                    _systemParm = UDPManager.BytesToStruct<SYSTEMPARM>(e.Data);
                    _parmReceived = true;
                    ParmReceived?.Invoke(this, _systemParm);
                    StatusChanged?.Invoke(this, "SYSTEMPARM received successfully");
                }
                catch (Exception ex)
                {
                    StatusChanged?.Invoke(this, $"Error parsing SYSTEMPARM: {ex.Message}");
                }
            }
        }

        public void Dispose()
        {
            _displayUDP?.Dispose();
        }
    }
}
