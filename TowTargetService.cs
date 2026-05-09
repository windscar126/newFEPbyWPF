using System;
using FEP.WPF.Communication;
using FEP.WPF.Constants;
using FEP.WPF.Models;
using FEP.WPF.Utilities;

namespace FEP.WPF.Services
{
    /// <summary>
    /// TowTarget Service - from TowTarget.cpp
    /// Calculates tow target position based on ship position and tow parameters.
    /// </summary>
    public class TowTargetService : IDisposable
    {
        private UDPManager _virtualUDP;

        // Tow parameters
        public double TowLength { get; set; } = 1000; // meters
        public double TowAngle { get; set; } = 180; // degrees (behind ship)
        public double TowHeight { get; set; } = 100; // meters

        // Calculated position
        public double Latitude { get; private set; }
        public double Longitude { get; private set; }
        public double Height { get; private set; }
        public int RawX { get; private set; }
        public int RawY { get; private set; }
        public int RawZ { get; private set; }

        public double RefLat { get; set; }
        public double RefLon { get; set; }
        public double RefH { get; set; }

        public event EventHandler DataUpdated;

        public TowTargetService()
        {
            _virtualUDP = new UDPManager(0);
        }

        public void CalculateFromShip(double shipLat, double shipLon, double shipH, double shipCourse)
        {
            // Calculate tow target position behind ship
            double courseRad = (shipCourse + TowAngle) * Math.PI / 180.0;
            double dLat = TowLength * Math.Cos(courseRad) / 111320.0;
            double dLon = TowLength * Math.Sin(courseRad) / (111320.0 * Math.Cos(shipLat * Math.PI / 180.0));

            Latitude = shipLat + dLat;
            Longitude = shipLon + dLon;
            Height = TowHeight;

            Functions.LatLon2XYZ(Latitude, Longitude, Height, RefLat, RefLon, RefH,
                out double x, out double y, out double z, 0);
            RawX = (int)x; RawY = (int)y; RawZ = (int)z;

            // Send VirtualPacket
            var vp = new VirtualPacket
            {
                HostID = 12,
                TagTime = 0,
                ChannelID = RCCSConstants.UDL,
                SensorType = 3,
                latitude = Latitude,
                longtitude = Longitude,
                height = Height
            };
            byte[] vpData = UDPManager.StructToBytes(vp);
            _virtualUDP.SendBuffer(RCCSConstants.RCCSBroadcastIP, RCCSConstants.LocalUDLPort_GEMINI, vpData);

            DataUpdated?.Invoke(this, EventArgs.Empty);
        }

        public void Dispose() { _virtualUDP?.Dispose(); }
    }
}
