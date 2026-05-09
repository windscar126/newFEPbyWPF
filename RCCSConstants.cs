using System;

namespace FEP.WPF.Constants
{
    /// <summary>
    /// RCCS System Constants - from rccs.h, iopacket.h, TimeCode.h
    /// </summary>
    public static class RCCSConstants
    {
        // Sensor Indices (rccs.h)
        public const int TPQ301A = 0;
        public const int TPQ301B = 1;
        public const int T107EA = 2;
        public const int T107EB = 3;
        public const int EOTS = 4;
        public const int CBAND1 = 5;
        public const int CBAND2 = 6;
        public const int LISS = 7;
        public const int TRKMT1 = 8;
        public const int VEGA1 = 9;
        public const int VEGA2 = 10;
        public const int OPTIC3 = 11;
        public const int IRU2 = 12;
        public const int TOAMEA = 13;
        public const int TOAMEB = 14;
        public const int GPS1 = 15;
        public const int GPS2 = 16;
        public const int GPS3 = 17;
        public const int EOTS2 = 18;
        public const int TRKMT2 = 19;
        public const int NOM1 = 20;
        public const int NOM2 = 21;
        public const int NOM3 = 22;
        public const int NOM4 = 23;
        public const int UDL1 = 24;
        public const int UDL2 = 25;
        public const int UDL3 = 26;
        public const int UDL4 = 27;
        public const int UDL5 = 28;
        public const int UDL6 = 29;
        public const int UDL7 = 30;
        public const int UDL8 = 31;
        public const int UDL9 = 32;
        public const int UDL10 = 33;
        public const int UDL11 = 34;
        public const int UDL12 = 35;
        public const int UDL = 36;
        public const int C200 = 37;
        public const int JPF = 38;
        public const int MPS601A = 39;

        // Network Constants (iopacket.h)
        public const string RCCSBroadcastIP = "15.27.255.255";
        public const int RCCSTickUDPPort = 9999;
        public const int LiftOFFUDPPort = 9998;
        public const int Tick50msUDPPort = 9990;
        public const int Tick250msUDPPort = 9991;
        public const int Tick500msUDPPort = 9992;

        // Port Definitions (rccs.h) - GEMINI
        public const int RemoteGISPort_GEMINI = 8002;
        public const int LocalGISPort_GEMINI = 7002;
        public const int RemoteDFCMPort_GEMINI = 8012;
        public const int LocalDFCMPort_GEMINI = 7012;
        public const int RemoteFEP1Port_GEMINI = 8022;
        public const int LocalFEP1Port_GEMINI = 7022;
        public const int RemoteFEP2Port_GEMINI = 8032;
        public const int LocalFEP2Port_GEMINI = 7032;
        public const int RemoteUDLPort_GEMINI = 8042;
        public const int LocalUDLPort_GEMINI = 7042;

        // Port Definitions - CASTER
        public const int RemoteGISPort_CASTER = 8003;
        public const int LocalGISPort_CASTER = 7003;
        public const int RemoteDFCMPort_CASTER = 8013;
        public const int LocalDFCMPort_CASTER = 7013;
        public const int RemoteFEP1Port_CASTER = 8022;
        public const int LocalFEP1Port_CASTER = 7022;
        public const int RemoteFEP2Port_CASTER = 8032;
        public const int LocalFEP2Port_CASTER = 7032;
        public const int RemoteUDLPort_CASTER = 8042;
        public const int LocalUDLPort_CASTER = 7042;

        // Port Definitions - LIBERA
        public const int RemoteGISPort_LIBERA = 8004;
        public const int LocalGISPort_LIBERA = 7004;
        public const int RemoteDFCMPort_LIBERA = 8014;
        public const int LocalDFCMPort_LIBERA = 7014;
        public const int RemoteFEP1Port_LIBERA = 8022;
        public const int LocalFEP1Port_LIBERA = 7022;
        public const int RemoteFEP2Port_LIBERA = 8032;
        public const int LocalFEP2Port_LIBERA = 7032;
        public const int RemoteUDLPort_LIBERA = 8042;
        public const int LocalUDLPort_LIBERA = 7042;

        // Ethernet Ports
        public const int LocalEthernetPort_GEMINI = 8500;
        public const int LocalEthernetPort_CASTER = 8501;
        public const int LocalEthernetPort_LIBERA = 8502;

        // FEP Ports
        public const int TimeTickPort_FEP1 = 9999;
        public const int LiftOffPort_FEP1 = 9998;
        public const int TimeTickPort_FEP2 = 9997;
        public const int LiftOffPort_FEP2 = 9996;

        // Virtual Ports
        public const int virtualUDLPort = 10000;
        public const int virtual200CPort = 10001;
        public const int virtualTWSPort = 10002;

        // Sensor Network Ports
        public const int EotsPort = 50001;
        public const int Optic3Port = 50003;

        // Limits
        public const int MaximumTrackingSensorNum = 36;
        public const int OldTrackingSensorNum = 15;
        public const int MaximumTrackingObjectNum = 36;
        public const int MaximumFepSensorNum = 24;

        // EOTS/Optic3 IPs
        public const string EotsIP = "15.27.255.255";
        public const string Optic3IP = "15.27.255.255";
        public const string TMIP = "15.27.255.255";
    }
}
