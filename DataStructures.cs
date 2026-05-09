using System;
using System.Runtime.InteropServices;

namespace FEP.WPF.Models
{
    #region iopacket.h Structures

    /// <summary>
    /// FEP Sensor Data (original: struct FEP in iopacket.h)
    /// Note: renamed to FEPData to avoid namespace conflict
    /// </summary>
    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct FEPData
    {
        public int Avail;    // 0:unlock, 1:lock, 2:coast, 3:comm error
        public int RecvTime; // Unit Millisecond
        public int TagTime;  // unit 0.1Sec
        public int RawX, RawY, RawZ;
    }

    /// <summary>
    /// Remote Data (original: struct Remote in iopacket.h)
    /// </summary>
    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct Remote
    {
        public int TagTime;
        public int Avail1; // 0:unlock, 1:lock, 2:coast, 3:comm error
        public int RawX1, RawY1, RawZ1;
        public int Avail2;
        public int RawX2, RawY2, RawZ2;
        public int Avail3;
        public int RawX3, RawY3, RawZ3;
    }

    /// <summary>
    /// IO Send Packet (original: IOSendPacket in iopacket.h)
    /// </summary>
    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct IOSendPacket
    {
        public int HostID;  // 10:RCCS->FEP, 11:FEP->RCCS
        public int SysTime; // unit: 1 Millisecond
        public int FepID;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 24)]
        public FEPData[] TrackSensor;
        public Remote RemoteObject;
    }

    #endregion

    #region main.h Slave Structures

    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct TTPQSlave
    {
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 24)]
        public byte[] SlaveData;
    }

    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct TFireSlave
    {
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 24)]
        public byte[] SlaveData;
    }

    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct TCBandSlave
    {
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 28)]
        public byte[] SlaveData;
    }

    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct TCBandSlaveNew
    {
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 20)]
        public byte[] SlaveData;
    }

    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct TEOTSSlave
    {
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 17)]
        public byte[] SlaveData;
    }

    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct TTM10Slave
    {
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 10)]
        public byte[] SlaveData;
    }

    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct TTM24Slave
    {
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 24)]
        public byte[] SlaveData;
    }

    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct TTMEOTSSlave
    {
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 17)]
        public byte[] SlaveData;
    }

    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct TRemoteSlave
    {
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 34)]
        public byte[] SlaveData;
    }

    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct TRemoteFormat
    {
        public int TagTime;
        public int Avail1;
        public int RawX1, RawY1, RawZ1;
        public int Avail2;
        public int RawX2, RawY2, RawZ2;
        public int Avail3;
        public int RawX3, RawY3, RawZ3;
    }

    #endregion

    #region TimeCode.h Structures

    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct TTimeTick
    {
        public ushort Hour, Min, Sec;
        public ushort mSec;
    }

    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct TTick50ms
    {
        public ushort Hour, Min, Sec;
        public ushort mSec;
    }

    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct TTick250ms
    {
        public ushort Hour, Min, Sec;
        public ushort mSec;
    }

    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct TTick500ms
    {
        public ushort Hour, Min, Sec;
        public ushort mSec;
    }

    #endregion

    #region parm.h Structures

    /// <summary>
    /// Sensor Parameter (original: struct PARM in parm.h)
    /// </summary>
    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct PARM
    {
        public float InputTransDelay;
        public float InputDataValidityBias;
        public float PointingDataExtrapTime;
        public int MaxPointsInFilter;
        public int MaxConsecutiveCoastedPoints;
        public int MaxConsecutiveRejectedPoints;
        public float PositionEditingLimit;
        public float InitialNoiseValue;
        public double InputGeodeticLatitude;
        public double InputEastLongitude;
        public double InputHeightAboveEllipsoid;
        public double OutputGeodeticLatitude;
        public double OutputEastLongitude;
        public double OutputHeightAboveEllipsoid;
        public int CommunicationBaudRate;
        public int DataRate;
        public int RawDataSize;
        public int DataType;
        public float DisplaceAngle;
        public int ComPort;
        public int Parity;
        public int DataBits;
        public int Stop;
        public int used;
    }

    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct PARM_WGS84_GRS67
    {
        public double Xm, Ym, Zm;
        public double Dx, Dy, Dz;
        public double deltax, deltay, deltaz;
        public double S;
    }

    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct REQUESTPARM
    {
        public int HostID;    // 200:Gemini, 201:Caster, 202:Libra
        public int ClientID;  // display:400, DFCM:401, UDL:402, 3D:403
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 12)]
        public byte[] pattern; // "get_parmfile"
    }

    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct SYSTEMPARM
    {
        public int HostID;
        public int FEPID;
        public double SystemGeodeticLatitude;
        public double SystemEastLongitude;
        public double SystemHeightAboveEllipsoid;
        public double SemiMajorAxis;
        public double MajorEccentricitySquared;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 40)]
        public PARM[] SensorParm;
        public PARM_WGS84_GRS67 WGS84_GRS67;
        public double GISGeodeticLatitude;
        public double GISEastLongitude;
        public double GISHeightAboveEllipsoid;
        public double GISGridGeodeticLatitude;
        public double GISGridEastLongitude;
        public double GISGridHeightAboveEllipsoid;
        public double Remote1GeodeticLatitude;
        public double Remote1EastLongitude;
        public double Remote1HeightAboveEllipsoid;
        public double Remote2GeodeticLatitude;
        public double Remote2EastLongitude;
        public double Remote2HeightAboveEllipsoid;
        public double Remote3GeodeticLatitude;
        public double Remote3EastLongitude;
        public double Remote3HeightAboveEllipsoid;
        public int Nom1LiftoffAt;
        public int Nom2LiftoffAt;
        public int Nom3LiftoffAt;
        public int Nom4LiftoffAt;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 48)]
        public byte[] MissionID;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1728)]
        public byte[] ObjectName; // 36 * 48
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 1920)]
        public byte[] SensorName; // 40 * 48
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 24)]
        public byte[] GeminiIP;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 24)]
        public byte[] CastorIP;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 24)]
        public byte[] LiberaIP;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 24)]
        public byte[] Fep1IP;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 24)]
        public byte[] Fep2IP;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 216)]
        public byte[] spare;
    }

    #endregion

    #region rccs_display_packet.h Structures

    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct Sensors
    {
        public int Avail;
        public int TagTime;
        public int RawX, RawY, RawZ;
        public int AlignedX, AlignedY, AlignedZ;
        public int Height;
        public int Velocity;
    }

    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct UDPSendPacket
    {
        public int SysTime;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 36)]
        public Sensors[] TrackSensor;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 36)]
        public byte[] Object;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 36)]
        public byte[] Sensor;
    }

    #endregion

    #region VirtualSensor.h Structures

    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct VirtualPacket
    {
        public int HostID;       // 12
        public int TagTime;      // unit: 0.1 sec
        public int ChannelID;    // 35
        public int SensorType;   // 3
        public double latitude, longtitude, height;
    }

    #endregion

    #region LiftSignal.h Structures

    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct LIFTOFF
    {
        public int HostID;       // host id = 9998
        public ushort Hour, Min, Sec;
        public ushort Msec;      // unit: 1 ms
    }

    #endregion

    #region PARMPacket.h Structures

    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct SensorPARM
    {
        public int Select;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 48)]
        public byte[] SensorName;
        public int ComPort;
        public double SensorLon;
        public double SensorLat;
        public double SensorH;
    }

    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct PARMPacket
    {
        public int PacketID;
        public int ServerID;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 24)]
        public byte[] HostIP;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 48)]
        public byte[] MissionName;
        public double SystemLon;
        public double SystemLat;
        public double SystemH;
        public double GisLon;
        public double GisLat;
        public double DataDateTime;
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 2016)]
        public byte[] ObjectName; // 42 * 48
        [MarshalAs(UnmanagedType.ByValArray, SizeConst = 42)]
        public SensorPARM[] ParmOfSensor;
    }

    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct PARMRequest
    {
        public int PacketID;
    }

    #endregion

    #region Event Args

    public class TimeTickEventArgs : EventArgs
    {
        public ushort Hour { get; }
        public ushort Min { get; }
        public ushort Sec { get; }
        public ushort MSec { get; }
        public string TimeString => $"{Hour:D2}:{Min:D2}:{Sec:D2}.{MSec:D3}";

        public TimeTickEventArgs(ushort hour, ushort min, ushort sec, ushort msec)
        {
            Hour = hour; Min = min; Sec = sec; MSec = msec;
        }
    }

    public class LiftOffEventArgs : EventArgs
    {
        public ushort Hour { get; }
        public ushort Min { get; }
        public ushort Sec { get; }
        public ushort MSec { get; }
        public string TimeString => $"{Hour:D2}:{Min:D2}:{Sec:D2}.{MSec:D3}";

        public LiftOffEventArgs(ushort hour, ushort min, ushort sec, ushort msec)
        {
            Hour = hour; Min = min; Sec = sec; MSec = msec;
        }
    }

    public class SensorDataEventArgs : EventArgs
    {
        public int SensorIndex { get; }
        public FEPData Data { get; }
        public SensorDataEventArgs(int index, FEPData data) { SensorIndex = index; Data = data; }
    }

    #endregion
}
