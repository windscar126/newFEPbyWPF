using System;
using System.Text;

namespace FEP.WPF.Utilities
{
    /// <summary>
    /// Common Functions - from FUNCTIONS.h / various .cpp files
    /// All function names match original BC6 code exactly.
    /// </summary>
    public static class Functions
    {
        private const double DEG2RAD = Math.PI / 180.0;
        private const double RAD2DEG = 180.0 / Math.PI;

        // WGS84 ellipsoid parameters
        private const double WGS84_A = 6378137.0;
        private const double WGS84_F = 1.0 / 298.257223563;
        private const double WGS84_E2 = 2 * WGS84_F - WGS84_F * WGS84_F;

        // GRS67 ellipsoid parameters
        private const double GRS67_A = 6378160.0;
        private const double GRS67_F = 1.0 / 298.247167427;
        private const double GRS67_E2 = 2 * GRS67_F - GRS67_F * GRS67_F;

        public static int bcd2time(byte[] data)
        {
            if (data == null || data.Length < 4) return 0;
            int hour = ((data[0] >> 4) & 0x0F) * 10 + (data[0] & 0x0F);
            int min = ((data[1] >> 4) & 0x0F) * 10 + (data[1] & 0x0F);
            int sec = ((data[2] >> 4) & 0x0F) * 10 + (data[2] & 0x0F);
            int msec = ((data[3] >> 4) & 0x0F) * 100 + (data[3] & 0x0F) * 10;
            return (hour * 3600 + min * 60 + sec) * 1000 + msec;
        }

        public static void RCCSTimeDecode(int rccsTime, out short hour, out short min, out short sec, out short msec)
        {
            msec = (short)(rccsTime % 1000);
            int totalSec = rccsTime / 1000;
            sec = (short)(totalSec % 60);
            int totalMin = totalSec / 60;
            min = (short)(totalMin % 60);
            hour = (short)(totalMin / 60);
        }

        public static string RCCSTimeToASCII(int rccsTime)
        {
            RCCSTimeDecode(rccsTime, out short h, out short m, out short s, out short ms);
            return $"{h:D2}:{m:D2}:{s:D2}.{ms:D3}";
        }

        public static string MiniTimeToASCII(int miniTime)
        {
            int totalMs = miniTime * 100;
            return RCCSTimeToASCII(totalMs);
        }

        public static void miniSecDecode(uint miniSec, out int hour, out int min, out int sec, out int msec)
        {
            uint totalMs = miniSec * 100;
            msec = (int)(totalMs % 1000);
            int totalSec = (int)(totalMs / 1000);
            sec = totalSec % 60;
            int totalMin = totalSec / 60;
            min = totalMin % 60;
            hour = totalMin / 60;
        }

        public static void XYZ2SRAzEl(double x, double y, double z,
            out double sr, out double az, out double el)
        {
            sr = Math.Sqrt(x * x + y * y + z * z);
            if (sr < 0.001) { az = 0; el = 0; return; }
            az = Math.Atan2(x, y) * RAD2DEG;
            if (az < 0) az += 360.0;
            el = Math.Asin(z / sr) * RAD2DEG;
        }

        public static void SRAzEl2XYZ(double sr, double az, double el,
            out double x, out double y, out double z)
        {
            double azRad = az * DEG2RAD;
            double elRad = el * DEG2RAD;
            x = sr * Math.Cos(elRad) * Math.Sin(azRad);
            y = sr * Math.Cos(elRad) * Math.Cos(azRad);
            z = sr * Math.Sin(elRad);
        }

        public static void XYZ2LatLon(double x, double y, double z,
            double refLat, double refLon, double refH,
            out double lat, out double lon, out double h, int ellipsoid)
        {
            double a, e2;
            if (ellipsoid == 0) { a = WGS84_A; e2 = WGS84_E2; }
            else { a = GRS67_A; e2 = GRS67_E2; }

            double refLatRad = refLat * DEG2RAD;
            double refLonRad = refLon * DEG2RAD;
            double sinLat = Math.Sin(refLatRad);
            double cosLat = Math.Cos(refLatRad);
            double sinLon = Math.Sin(refLonRad);
            double cosLon = Math.Cos(refLonRad);
            double N = a / Math.Sqrt(1 - e2 * sinLat * sinLat);

            double ecefX = (N + refH) * cosLat * cosLon + (-sinLon * x - sinLat * cosLon * y + cosLat * cosLon * z);
            double ecefY = (N + refH) * cosLat * sinLon + (cosLon * x - sinLat * sinLon * y + cosLat * sinLon * z);
            double ecefZ = (N * (1 - e2) + refH) * sinLat + (cosLat * y + sinLat * z);

            double p = Math.Sqrt(ecefX * ecefX + ecefY * ecefY);
            lon = Math.Atan2(ecefY, ecefX) * RAD2DEG;
            lat = Math.Atan2(ecefZ, p * (1 - e2)) * RAD2DEG;

            for (int i = 0; i < 10; i++)
            {
                double latRad = lat * DEG2RAD;
                double sinL = Math.Sin(latRad);
                double Ni = a / Math.Sqrt(1 - e2 * sinL * sinL);
                lat = Math.Atan2(ecefZ + e2 * Ni * sinL, p) * RAD2DEG;
            }
            double finalLatRad = lat * DEG2RAD;
            double sinFinal = Math.Sin(finalLatRad);
            double Nf = a / Math.Sqrt(1 - e2 * sinFinal * sinFinal);
            h = p / Math.Cos(finalLatRad) - Nf;
        }

        public static void LatLon2XYZ(double lat, double lon, double h,
            double refLat, double refLon, double refH,
            out double x, out double y, out double z, int ellipsoid)
        {
            double a, e2;
            if (ellipsoid == 0) { a = WGS84_A; e2 = WGS84_E2; }
            else { a = GRS67_A; e2 = GRS67_E2; }

            double latRad = lat * DEG2RAD;
            double lonRad = lon * DEG2RAD;
            double refLatRad = refLat * DEG2RAD;
            double refLonRad = refLon * DEG2RAD;

            double sinLat = Math.Sin(latRad);
            double cosLat = Math.Cos(latRad);
            double N = a / Math.Sqrt(1 - e2 * sinLat * sinLat);
            double ecefX = (N + h) * cosLat * Math.Cos(lonRad);
            double ecefY = (N + h) * cosLat * Math.Sin(lonRad);
            double ecefZ = (N * (1 - e2) + h) * sinLat;

            double sinRefLat = Math.Sin(refLatRad);
            double cosRefLat = Math.Cos(refLatRad);
            double sinRefLon = Math.Sin(refLonRad);
            double cosRefLon = Math.Cos(refLonRad);
            double Nref = a / Math.Sqrt(1 - e2 * sinRefLat * sinRefLat);
            double refEcefX = (Nref + refH) * cosRefLat * cosRefLon;
            double refEcefY = (Nref + refH) * cosRefLat * sinRefLon;
            double refEcefZ = (Nref * (1 - e2) + refH) * sinRefLat;

            double dx = ecefX - refEcefX;
            double dy = ecefY - refEcefY;
            double dz = ecefZ - refEcefZ;

            x = -sinRefLon * dx + cosRefLon * dy;
            y = -sinRefLat * cosRefLon * dx - sinRefLat * sinRefLon * dy + cosRefLat * dz;
            z = cosRefLat * cosRefLon * dx + cosRefLat * sinRefLon * dy + sinRefLat * dz;
        }

        public static void WGS84ToGRS67(double wgsLat, double wgsLon, double wgsH,
            out double grsLat, out double grsLon, out double grsH)
        {
            // Molodensky transformation WGS84 -> GRS67
            double dX = -752.0, dY = -358.0, dZ = -179.0;
            double da = GRS67_A - WGS84_A;
            double df = GRS67_F - WGS84_F;

            double latRad = wgsLat * DEG2RAD;
            double lonRad = wgsLon * DEG2RAD;
            double sinLat = Math.Sin(latRad);
            double cosLat = Math.Cos(latRad);
            double sinLon = Math.Sin(lonRad);
            double cosLon = Math.Cos(lonRad);

            double Rn = WGS84_A / Math.Sqrt(1 - WGS84_E2 * sinLat * sinLat);
            double Rm = WGS84_A * (1 - WGS84_E2) / Math.Pow(1 - WGS84_E2 * sinLat * sinLat, 1.5);

            double dLat = (-dX * sinLat * cosLon - dY * sinLat * sinLon + dZ * cosLat
                + da * (Rn * WGS84_E2 * sinLat * cosLat) / WGS84_A
                + df * (Rm / (1 - WGS84_F) + Rn * (1 - WGS84_F)) * sinLat * cosLat) / (Rm + wgsH);
            double dLon = (-dX * sinLon + dY * cosLon) / ((Rn + wgsH) * cosLat);
            double dH = dX * cosLat * cosLon + dY * cosLat * sinLon + dZ * sinLat
                - da * WGS84_A / Rn + df * (1 - WGS84_F) * Rn * sinLat * sinLat;

            grsLat = wgsLat + dLat * RAD2DEG;
            grsLon = wgsLon + dLon * RAD2DEG;
            grsH = wgsH + dH;
        }

        public static void GRS67ToWGS84(double grsLat, double grsLon, double grsH,
            out double wgsLat, out double wgsLon, out double wgsH)
        {
            double dX = 752.0, dY = 358.0, dZ = 179.0;
            double da = WGS84_A - GRS67_A;
            double df = WGS84_F - GRS67_F;

            double latRad = grsLat * DEG2RAD;
            double lonRad = grsLon * DEG2RAD;
            double sinLat = Math.Sin(latRad);
            double cosLat = Math.Cos(latRad);
            double sinLon = Math.Sin(lonRad);
            double cosLon = Math.Cos(lonRad);

            double Rn = GRS67_A / Math.Sqrt(1 - GRS67_E2 * sinLat * sinLat);
            double Rm = GRS67_A * (1 - GRS67_E2) / Math.Pow(1 - GRS67_E2 * sinLat * sinLat, 1.5);

            double dLat = (-dX * sinLat * cosLon - dY * sinLat * sinLon + dZ * cosLat
                + da * (Rn * GRS67_E2 * sinLat * cosLat) / GRS67_A
                + df * (Rm / (1 - GRS67_F) + Rn * (1 - GRS67_F)) * sinLat * cosLat) / (Rm + grsH);
            double dLon = (-dX * sinLon + dY * cosLon) / ((Rn + grsH) * cosLat);
            double dH = dX * cosLat * cosLon + dY * cosLat * sinLon + dZ * sinLat
                - da * GRS67_A / Rn + df * (1 - GRS67_F) * Rn * sinLat * sinLat;

            wgsLat = grsLat + dLat * RAD2DEG;
            wgsLon = grsLon + dLon * RAD2DEG;
            wgsH = grsH + dH;
        }

        public static void LLH2ECEF(double lat, double lon, double h,
            out double ecefX, out double ecefY, out double ecefZ, int ellipsoid)
        {
            double a, e2;
            if (ellipsoid == 0) { a = WGS84_A; e2 = WGS84_E2; }
            else { a = GRS67_A; e2 = GRS67_E2; }

            double latRad = lat * DEG2RAD;
            double lonRad = lon * DEG2RAD;
            double sinLat = Math.Sin(latRad);
            double cosLat = Math.Cos(latRad);
            double N = a / Math.Sqrt(1 - e2 * sinLat * sinLat);

            ecefX = (N + h) * cosLat * Math.Cos(lonRad);
            ecefY = (N + h) * cosLat * Math.Sin(lonRad);
            ecefZ = (N * (1 - e2) + h) * sinLat;
        }

        public static void GRS67XYZ2LLH(double ecefX, double ecefY, double ecefZ,
            out double lat, out double lon, out double h)
        {
            ECEF2LLH(ecefX, ecefY, ecefZ, out lat, out lon, out h, 1);
        }

        public static void WGS84XYZ2LLH(double ecefX, double ecefY, double ecefZ,
            out double lat, out double lon, out double h)
        {
            ECEF2LLH(ecefX, ecefY, ecefZ, out lat, out lon, out h, 0);
        }

        private static void ECEF2LLH(double ecefX, double ecefY, double ecefZ,
            out double lat, out double lon, out double h, int ellipsoid)
        {
            double a, e2;
            if (ellipsoid == 0) { a = WGS84_A; e2 = WGS84_E2; }
            else { a = GRS67_A; e2 = GRS67_E2; }

            double p = Math.Sqrt(ecefX * ecefX + ecefY * ecefY);
            lon = Math.Atan2(ecefY, ecefX) * RAD2DEG;
            lat = Math.Atan2(ecefZ, p * (1 - e2)) * RAD2DEG;

            for (int i = 0; i < 10; i++)
            {
                double latRad = lat * DEG2RAD;
                double sinL = Math.Sin(latRad);
                double N = a / Math.Sqrt(1 - e2 * sinL * sinL);
                lat = Math.Atan2(ecefZ + e2 * N * sinL, p) * RAD2DEG;
            }
            double finalLatRad = lat * DEG2RAD;
            double sinFinal = Math.Sin(finalLatRad);
            double Nf = a / Math.Sqrt(1 - e2 * sinFinal * sinFinal);
            h = p / Math.Cos(finalLatRad) - Nf;
        }

        public static void ECEFWGS84ToGRS67(double wgsX, double wgsY, double wgsZ,
            out double grsX, out double grsY, out double grsZ)
        {
            grsX = wgsX - 752.0;
            grsY = wgsY - 358.0;
            grsZ = wgsZ - 179.0;
        }

        public static void ECEF2XYZ(double ecefX, double ecefY, double ecefZ,
            double refLat, double refLon,
            out double x, out double y, out double z)
        {
            double latRad = refLat * DEG2RAD;
            double lonRad = refLon * DEG2RAD;
            double sinLat = Math.Sin(latRad);
            double cosLat = Math.Cos(latRad);
            double sinLon = Math.Sin(lonRad);
            double cosLon = Math.Cos(lonRad);

            x = -sinLon * ecefX + cosLon * ecefY;
            y = -sinLat * cosLon * ecefX - sinLat * sinLon * ecefY + cosLat * ecefZ;
            z = cosLat * cosLon * ecefX + cosLat * sinLon * ecefY + sinLat * ecefZ;
        }

        public static void C3xToSingle(uint raw, out float value, int format)
        {
            // C3x floating point format conversion
            if (raw == 0) { value = 0; return; }
            int sign = (int)((raw >> 23) & 1);
            int exponent = (int)((raw >> 24) & 0xFF) - 127;
            uint mantissa = raw & 0x7FFFFF;
            double fMantissa = 1.0 + (double)mantissa / 8388608.0;
            value = (float)(Math.Pow(-1, sign) * fMantissa * Math.Pow(2, exponent));
        }

        public static void IEEE754(uint raw, out float value, out int status)
        {
            byte[] bytes = BitConverter.GetBytes(raw);
            value = BitConverter.ToSingle(bytes, 0);
            status = float.IsNaN(value) || float.IsInfinity(value) ? -1 : 0;
        }

        public static uint GPSTime2RCCSTime(ushort hour, ushort min, ushort sec, ushort msec)
        {
            return (uint)((hour * 3600 + min * 60 + sec) * 1000 + msec);
        }
    }
}
