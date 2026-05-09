using System;
using System.Timers;
using FEP.WPF.Communication;
using FEP.WPF.Constants;
using FEP.WPF.Models;
using FEP.WPF.Utilities;

namespace FEP.WPF.Services
{
    /// <summary>
    /// LiftOFF Service - from LiftOFF.cpp
    /// Detects lift-off signal via DIO card and broadcasts LIFTOFF packet via UDP.
    /// </summary>
    public class LiftOFFService : IDisposable
    {
        private UDPManager _liftOffUDP;
        private Timer _liftOffTimer;
        private TimeCodeService _timeCodeService;
        private int _startC = 0;
        private bool _malfunction = false;

        public bool IsDetected { get; private set; }
        public bool IsMalfunction => _malfunction;
        public event EventHandler<LiftOffEventArgs> LiftOffDetected;
        public event EventHandler<bool> SignalChanged;

        public LiftOFFService(TimeCodeService timeCodeService)
        {
            _timeCodeService = timeCodeService;
            _liftOffUDP = new UDPManager(0);
        }

        public void Start()
        {
            _liftOffTimer = new Timer(10); // 10ms polling
            _liftOffTimer.Elapsed += LiftOffTimer_Elapsed;
            _liftOffTimer.Start();
        }

        private void LiftOffTimer_Elapsed(object sender, ElapsedEventArgs e)
        {
            // In production, reads DIO card port 3 bit 1
            // Simulated here - in real deployment, replace with actual DIO read
            bool signalLow = ReadDIOBit(3, 1) == 0;

            if (signalLow)
            {
                if (_startC == 0)
                    _startC = Environment.TickCount;
                else
                {
                    int duration = Environment.TickCount - _startC;
                    if (duration >= 250)
                        _malfunction = true;
                }
                SignalChanged?.Invoke(this, true);
            }
            else
            {
                int currentC = Environment.TickCount;
                if (_startC != 0 && (currentC - _startC) >= 50)
                {
                    if (!_malfunction)
                    {
                        _timeCodeService.GetGPSTime(out ushort h, out ushort m, out ushort s, out ushort ms);
                        var lift = new LIFTOFF
                        {
                            HostID = RCCSConstants.LiftOFFUDPPort,
                            Hour = h, Min = m, Sec = s, Msec = ms
                        };
                        byte[] data = UDPManager.StructToBytes(lift);
                        _liftOffUDP.SendBuffer(RCCSConstants.RCCSBroadcastIP, RCCSConstants.LiftOFFUDPPort, data);
                        LiftOffDetected?.Invoke(this, new LiftOffEventArgs(h, m, s, ms));
                        IsDetected = true;
                    }
                    _startC = 0;
                    _malfunction = false;
                }
                SignalChanged?.Invoke(this, false);
            }
        }

        private int ReadDIOBit(int port, int bit)
        {
            // Placeholder for DIO card read - returns 1 (no signal) by default
            return 1;
        }

        public void Stop() { _liftOffTimer?.Stop(); }
        public void Dispose() { Stop(); _liftOffTimer?.Dispose(); _liftOffUDP?.Dispose(); }
    }
}
