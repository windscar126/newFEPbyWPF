using System;
using System.Collections.Generic;
using FEP.WPF.Communication;
using FEP.WPF.Constants;
using FEP.WPF.Models;

namespace FEP.WPF.Services
{
    /// <summary>
    /// SystemManager - coordinates all services (from main.cpp FormCreate)
    /// Initializes all services, manages system lifecycle.
    /// </summary>
    public class SystemManager : IDisposable
    {
        // Core services
        public ParmService ParmService { get; private set; }
        public IOSendService IOSendService { get; private set; }
        public TimeCodeService TimeCodeService { get; private set; }
        public SlaveDataService SlaveDataService { get; private set; }
        public VirtualSensorService VirtualSensorService { get; private set; }

        // Sensor services
        public GpsService GpsService { get; private set; }
        public GpsService Gps2Service { get; private set; }
        public TPQAService TPQAService { get; private set; }
        public TPQAService TPQBService { get; private set; }
        public CBandService CBand1Service { get; private set; }
        public CBandService CBand2Service { get; private set; }
        public TMService TM1Service { get; private set; }
        public TMService TM2Service { get; private set; }
        public VEGAService VEGA1Service { get; private set; }
        public VEGAService VEGA2Service { get; private set; }
        public FireService FireService { get; private set; }
        public EOTSService EOTSService { get; private set; }
        public BanSheeService BanSheeService { get; private set; }
        public U28Service U28Service { get; private set; }
        public UATService UATService { get; private set; }
        public LissService LissService { get; private set; }
        public ShipGpsService ShipGpsService { get; private set; }
        public RemoteService RemoteService { get; private set; }
        public Optic3Service Optic3Service { get; private set; }
        public TOAMEService TOAMEService { get; private set; }
        public IRUService IRU1Service { get; private set; }
        public IRUService IRU2Service { get; private set; }
        public LayTargetService LayTargetService { get; private set; }
        public TowTargetService TowTargetService { get; private set; }
        public LiftOFFService LiftOFFService { get; private set; }

        // System state
        public bool IsInitialized { get; private set; }
        public SYSTEMPARM SystemParm { get; private set; }

        public event EventHandler<string> StatusChanged;
        public event EventHandler SystemReady;

        public SystemManager()
        {
            InitializeServices();
        }

        private void InitializeServices()
        {
            // Core services
            ParmService = new ParmService();
            IOSendService = new IOSendService();
            TimeCodeService = new TimeCodeService();
            SlaveDataService = new SlaveDataService();
            VirtualSensorService = new VirtualSensorService();

            // Sensor services
            GpsService = new GpsService();
            Gps2Service = new GpsService();
            TPQAService = new TPQAService();
            TPQBService = new TPQAService();
            CBand1Service = new CBandService();
            CBand2Service = new CBandService();
            TM1Service = new TMService();
            TM2Service = new TMService();
            VEGA1Service = new VEGAService();
            VEGA2Service = new VEGAService();
            FireService = new FireService();
            EOTSService = new EOTSService();
            BanSheeService = new BanSheeService();
            U28Service = new U28Service();
            UATService = new UATService();
            LissService = new LissService();
            ShipGpsService = new ShipGpsService();
            RemoteService = new RemoteService();
            Optic3Service = new Optic3Service();
            TOAMEService = new TOAMEService();
            IRU1Service = new IRUService();
            IRU2Service = new IRUService();
            LayTargetService = new LayTargetService();
            TowTargetService = new TowTargetService();
            LiftOFFService = new LiftOFFService(TimeCodeService);

            // Wire up ParmService
            ParmService.ParmReceived += OnParmReceived;
        }

        /// <summary>
        /// Start system (equivalent to FormCreate in main.cpp)
        /// </summary>
        public void Start()
        {
            StatusChanged?.Invoke(this, "Starting system...");

            // 1. Initialize core UDP services
            ParmService.Initialize();
            IOSendService.Initialize();

            // 2. Request system parameters
            ParmService.RequestParmFile();
            StatusChanged?.Invoke(this, "Sent get_parmfile request");

            // 3. Start TimeCode service
            TimeCodeService.Start();
            StatusChanged?.Invoke(this, "TimeCode service started");

            // 4. Start LiftOFF detection
            LiftOFFService.Start();
            StatusChanged?.Invoke(this, "LiftOFF detection started");

            // 5. Wire IOSendPacket to sensor services
            IOSendService.PacketReceived += OnIOSendPacketReceived;

            IsInitialized = true;
            StatusChanged?.Invoke(this, "System initialized, waiting for SYSTEMPARM...");
        }

        private void OnParmReceived(object sender, SYSTEMPARM parm)
        {
            SystemParm = parm;
            StatusChanged?.Invoke(this, "SYSTEMPARM received - system ready");
            SystemReady?.Invoke(this, EventArgs.Empty);
        }

        private void OnIOSendPacketReceived(object sender, IOSendPacket packet)
        {
            // Update all sensor services with IOSendPacket data
            // This mirrors the RxUDPUDPRead function in main.cpp
            if (packet.TrackSensor != null && packet.TrackSensor.Length >= 24)
            {
                TPQAService.UpdateFromIOSendPacket(packet.TrackSensor[RCCSConstants.TPQ301A], packet.SysTime);
                TPQBService.UpdateFromIOSendPacket(packet.TrackSensor[RCCSConstants.TPQ301B], packet.SysTime);
                // Fire control data comes from its own dedicated UDP port, not from IOSendPacket
            }
        }

        public void Stop()
        {
            TimeCodeService?.Stop();
            LiftOFFService?.Stop();
            StatusChanged?.Invoke(this, "System stopped");
        }

        public void Dispose()
        {
            Stop();
            ParmService?.Dispose();
            IOSendService?.Dispose();
            TimeCodeService?.Dispose();
            SlaveDataService?.Dispose();
            VirtualSensorService?.Dispose();
            GpsService?.Dispose();
            Gps2Service?.Dispose();
            TPQAService?.Dispose();
            TPQBService?.Dispose();
            CBand1Service?.Dispose();
            CBand2Service?.Dispose();
            TM1Service?.Dispose();
            TM2Service?.Dispose();
            VEGA1Service?.Dispose();
            VEGA2Service?.Dispose();
            FireService?.Dispose();
            EOTSService?.Dispose();
            BanSheeService?.Dispose();
            U28Service?.Dispose();
            UATService?.Dispose();
            LissService?.Dispose();
            ShipGpsService?.Dispose();
            RemoteService?.Dispose();
            Optic3Service?.Dispose();
            TOAMEService?.Dispose();
            IRU1Service?.Dispose();
            IRU2Service?.Dispose();
            LayTargetService?.Dispose();
            TowTargetService?.Dispose();
            LiftOFFService?.Dispose();
        }
    }
}
