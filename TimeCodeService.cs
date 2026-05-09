using System;
using System.Timers;
using FEP.WPF.Communication;
using FEP.WPF.Constants;
using FEP.WPF.Models;
using FEP.WPF.Utilities;

namespace FEP.WPF.Services
{
    /// <summary>
    /// TimeCode Service - from TimeCode.cpp / GPSTime.cpp
    /// Reads GPS time from DIO card or external ComPort, broadcasts time ticks via UDP.
    /// </summary>
    public class TimeCodeService : IDisposable
    {
        private UDPManager _rccsTickUDP;
        private UDPManager _tick50msUDP;
        private UDPManager _tick250msUDP;
        private UDPManager _tick500msUDP;
        private Timer _interruptTimer;
        private int _intCount = 0;
        private int _cnt100ms = 0;
        private int _cnt250ms = 0;
        private int _cnt500ms = 0;

        // Time data
        public ushort Hour { get; private set; }
        public ushort Min { get; private set; }
        public ushort Sec { get; private set; }
        public ushort MSec { get; private set; }
        public string TimeString => $"{Hour:D2}:{Min:D2}:{Sec:D2}.{MSec:D3}";

        // Settings
        public bool Enable50ms { get; set; } = true;
        public bool Enable250ms { get; set; } = false;
        public bool Enable500ms { get; set; } = false;
        public int VegaModeIndex { get; set; } = 0; // 0=500ms mode, other=250ms mode

        public event EventHandler<TimeTickEventArgs> TimeTickSent;
        public event EventHandler<TimeTickEventArgs> Tick50msSent;

        public TimeCodeService()
        {
            _rccsTickUDP = new UDPManager(0);
            _tick50msUDP = new UDPManager(0);
            _tick250msUDP = new UDPManager(0);
            _tick500msUDP = new UDPManager(0);
        }

        public void Start()
        {
            // Simulate DIO interrupt at ~50ms interval (20Hz)
            _interruptTimer = new Timer(50);
            _interruptTimer.Elapsed += InterruptTimer_Elapsed;
            _interruptTimer.Start();
        }

        private void InterruptTimer_Elapsed(object sender, ElapsedEventArgs e)
        {
            // Simulate InstantDiCtrl1Interrupt behavior
            if (_intCount++ == 24) // ~50ms * 25 = 1.25s cycle (matching original)
            {
                GetGPSTime(out ushort h, out ushort m, out ushort s, out ushort ms);
                Hour = h; Min = m; Sec = s; MSec = ms;

                // 50ms tick
                if (Enable50ms)
                {
                    var tick50 = new TTick50ms { Hour = h, Min = m, Sec = s, mSec = ms };
                    byte[] data = UDPManager.StructToBytes(tick50);
                    _tick50msUDP.SendBuffer(RCCSConstants.RCCSBroadcastIP, RCCSConstants.Tick50msUDPPort, data);
                    Tick50msSent?.Invoke(this, new TimeTickEventArgs(h, m, s, ms));
                }

                // 100ms tick (every 2nd cycle)
                if (_cnt100ms++ == 1)
                {
                    var tick = new TTimeTick { Hour = h, Min = m, Sec = s, mSec = ms };
                    byte[] data = UDPManager.StructToBytes(tick);
                    _rccsTickUDP.SendBuffer(RCCSConstants.RCCSBroadcastIP, RCCSConstants.RCCSTickUDPPort, data);
                    TimeTickSent?.Invoke(this, new TimeTickEventArgs(h, m, s, ms));
                    _cnt100ms = 0;
                }

                // 250ms tick (every 5th cycle, when VEGA mode != 0)
                if (Enable250ms && VegaModeIndex != 0)
                {
                    if (_cnt250ms++ == 4)
                    {
                        var tick250 = new TTick250ms { Hour = h, Min = m, Sec = s, mSec = ms };
                        byte[] data = UDPManager.StructToBytes(tick250);
                        _tick250msUDP.SendBuffer(RCCSConstants.RCCSBroadcastIP, RCCSConstants.Tick250msUDPPort, data);
                        _cnt250ms = 0;
                    }
                }

                // 500ms tick (every 10th cycle, when VEGA mode == 0)
                if (Enable500ms && VegaModeIndex == 0)
                {
                    if (_cnt500ms++ == 9)
                    {
                        var tick500 = new TTick500ms { Hour = h, Min = m, Sec = s, mSec = ms };
                        byte[] data = UDPManager.StructToBytes(tick500);
                        _tick500msUDP.SendBuffer(RCCSConstants.RCCSBroadcastIP, RCCSConstants.Tick500msUDPPort, data);
                        _cnt500ms = 0;
                    }
                }

                _intCount = 0;
            }
        }

        /// <summary>
        /// Read GPS time from DIO card ports (original: GetGPSTime in TimeCode.cpp/GPSTime.cpp)
        /// In WPF version, uses system time as fallback when DIO card is not available.
        /// </summary>
        public void GetGPSTime(out ushort hour, out ushort min, out ushort sec, out ushort msec)
        {
            // In production, this reads from DIO card ports 0-5
            // For WPF version without DIO hardware, use system time
            var now = DateTime.UtcNow;
            hour = (ushort)now.Hour;
            min = (ushort)now.Minute;
            sec = (ushort)now.Second;
            msec = (ushort)now.Millisecond;
        }

        /// <summary>
        /// Convert GPS time to RCCS time (milliseconds since midnight)
        /// Original: GPSTime2RCCSTime
        /// </summary>
        public uint GPSTime2RCCSTime(ushort hour, ushort min, ushort sec, ushort msec)
        {
            return (uint)((hour * 3600 + min * 60 + sec) * 1000 + msec);
        }

        /// <summary>
        /// Update time from external ComPort (NMEA time source)
        /// </summary>
        public void UpdateTimeFromNMEA(string nmea)
        {
            if (nmea.Length >= 6)
            {
                if (ushort.TryParse(nmea.Substring(0, 2), out ushort h) &&
                    ushort.TryParse(nmea.Substring(2, 2), out ushort m) &&
                    ushort.TryParse(nmea.Substring(4, 2), out ushort s))
                {
                    Hour = h; Min = m; Sec = s; MSec = 0;
                }
            }
        }

        public void Stop()
        {
            _interruptTimer?.Stop();
        }

        public void Dispose()
        {
            Stop();
            _interruptTimer?.Dispose();
            _rccsTickUDP?.Dispose();
            _tick50msUDP?.Dispose();
            _tick250msUDP?.Dispose();
            _tick500msUDP?.Dispose();
        }
    }
}
