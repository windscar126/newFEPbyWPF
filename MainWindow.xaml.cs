using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows;
using System.Windows.Threading;
using FEP.WPF.Services;
using FEP.WPF.Models;
using FEP.WPF.Constants;

namespace FEP.WPF.Views
{
    public partial class MainWindow : Window
    {
        private SystemManager _systemManager;
        private DispatcherTimer _uiTimer;
        private int _udpPacketCount = 0;

        public ObservableCollection<SensorStatusItem> SensorStatusItems { get; set; }

        public MainWindow()
        {
            InitializeComponent();
            SensorStatusItems = new ObservableCollection<SensorStatusItem>();
            dgSensorStatus.ItemsSource = SensorStatusItems;
            InitializeSystem();
        }

        private void InitializeSystem()
        {
            _systemManager = new SystemManager();
            _systemManager.StatusChanged += (s, msg) => Dispatcher.Invoke(() => txtStatus.Text = msg);
            _systemManager.SystemReady += (s, e) => Dispatcher.Invoke(() => txtParmStatus.Text = "RECEIVED");

            _systemManager.IOSendService.PacketReceived += (s, pkt) =>
            {
                _udpPacketCount++;
                Dispatcher.Invoke(() => UpdateSensorDisplay());
            };

            // Start UI update timer
            _uiTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(100) };
            _uiTimer.Tick += UiTimer_Tick;
            _uiTimer.Start();

            // Start system
            try { _systemManager.Start(); }
            catch (Exception ex) { txtStatus.Text = $"Init Error: {ex.Message}"; }
        }

        private void UiTimer_Tick(object sender, EventArgs e)
        {
            txtTime.Text = DateTime.UtcNow.ToString("HH:mm:ss.fff");
            txtSystemTime.Text = _systemManager.TimeCodeService.TimeString;
            txtUdpCount.Text = _udpPacketCount.ToString();
        }

        private void UpdateSensorDisplay()
        {
            SensorStatusItems.Clear();
            // Add sensor status items from IOSendPacket
            var pkt = _systemManager.IOSendService.CurrentPacket;
            if (pkt.TrackSensor != null)
            {
                string[] names = { "TPQ301A", "TPQ301B", "TOAME", "Optic3", "EOTS",
                    "CBand1", "CBand2", "TM1", "TM2", "VEGA1", "VEGA2",
                    "Fire", "BanShee", "U28", "UAT", "LISS", "GPS1", "GPS2",
                    "ShipGPS", "LayTarget", "TowTarget", "IRU1", "IRU2", "Remote" };
                for (int i = 0; i < Math.Min(pkt.TrackSensor.Length, names.Length); i++)
                {
                    var s = pkt.TrackSensor[i];
                    SensorStatusItems.Add(new SensorStatusItem
                    {
                        Name = names[i],
                        Status = s.Avail == 1 ? "LOCK" : s.Avail == 0 ? "UNLOCK" : "N/A",
                        RawX = s.RawX, RawY = s.RawY, RawZ = s.RawZ,
                        SR = Math.Sqrt((double)s.RawX * s.RawX + (double)s.RawY * s.RawY + (double)s.RawZ * s.RawZ),
                        TagTime = s.TagTime.ToString()
                    });
                }
            }
            int active = 0;
            foreach (var item in SensorStatusItems)
                if (item.Status == "LOCK") active++;
            txtActiveSensors.Text = $"{active} / {SensorStatusItems.Count}";
        }

        // Navigation button handlers
        private void BtnGps_Click(object sender, RoutedEventArgs e) { OpenWindow<SensorWindow>("GPS", _systemManager.GpsService); }
        private void BtnTPQA_Click(object sender, RoutedEventArgs e) { OpenWindow<SensorWindow>("TPQA", _systemManager.TPQAService); }
        private void BtnTPQB_Click(object sender, RoutedEventArgs e) { OpenWindow<SensorWindow>("TPQB", _systemManager.TPQBService); }
        private void BtnTOAME_Click(object sender, RoutedEventArgs e) { OpenWindow<SensorWindow>("TOAME", _systemManager.TOAMEService); }
        private void BtnOptic3_Click(object sender, RoutedEventArgs e) { OpenWindow<SensorWindow>("Optic3", _systemManager.Optic3Service); }
        private void BtnCBand1_Click(object sender, RoutedEventArgs e) { OpenWindow<SensorWindow>("CBand1", _systemManager.CBand1Service); }
        private void BtnCBand2_Click(object sender, RoutedEventArgs e) { OpenWindow<SensorWindow>("CBand2", _systemManager.CBand2Service); }
        private void BtnTM1_Click(object sender, RoutedEventArgs e) { OpenWindow<SensorWindow>("TM1", _systemManager.TM1Service); }
        private void BtnTM2_Click(object sender, RoutedEventArgs e) { OpenWindow<SensorWindow>("TM2", _systemManager.TM2Service); }
        private void BtnFire_Click(object sender, RoutedEventArgs e) { OpenWindow<SensorWindow>("Fire Control", _systemManager.FireService); }
        private void BtnIRU1_Click(object sender, RoutedEventArgs e) { OpenWindow<SensorWindow>("IRU1", _systemManager.IRU1Service); }
        private void BtnIRU2_Click(object sender, RoutedEventArgs e) { OpenWindow<SensorWindow>("IRU2", _systemManager.IRU2Service); }
        private void BtnVEGA1_Click(object sender, RoutedEventArgs e) { OpenWindow<SensorWindow>("VEGA1", _systemManager.VEGA1Service); }
        private void BtnVEGA2_Click(object sender, RoutedEventArgs e) { OpenWindow<SensorWindow>("VEGA2", _systemManager.VEGA2Service); }
        private void BtnEOTS_Click(object sender, RoutedEventArgs e) { OpenWindow<SensorWindow>("EOTS", _systemManager.EOTSService); }
        private void BtnBanShee_Click(object sender, RoutedEventArgs e) { OpenWindow<SensorWindow>("BanShee", _systemManager.BanSheeService); }
        private void BtnLiss_Click(object sender, RoutedEventArgs e) { OpenWindow<SensorWindow>("LISS", _systemManager.LissService); }
        private void BtnU28_Click(object sender, RoutedEventArgs e) { OpenWindow<SensorWindow>("U28", _systemManager.U28Service); }
        private void BtnUAT_Click(object sender, RoutedEventArgs e) { OpenWindow<SensorWindow>("UAT", _systemManager.UATService); }
        private void BtnShipGps_Click(object sender, RoutedEventArgs e) { OpenWindow<SensorWindow>("ShipGPS", _systemManager.ShipGpsService); }
        private void BtnLayTarget_Click(object sender, RoutedEventArgs e) { OpenWindow<SensorWindow>("LayTarget", _systemManager.LayTargetService); }
        private void BtnTowTarget_Click(object sender, RoutedEventArgs e) { OpenWindow<SensorWindow>("TowTarget", _systemManager.TowTargetService); }
        private void BtnTimeCode_Click(object sender, RoutedEventArgs e) { OpenWindow<SensorWindow>("TimeCode", _systemManager.TimeCodeService); }
        private void BtnLiftOFF_Click(object sender, RoutedEventArgs e) { OpenWindow<SensorWindow>("LiftOFF", _systemManager.LiftOFFService); }
        private void BtnRemote_Click(object sender, RoutedEventArgs e) { OpenWindow<SensorWindow>("Remote", _systemManager.RemoteService); }

        private void OpenWindow<T>(string title, object service) where T : Window, new()
        {
            var window = new SensorWindow(title, service);
            window.Owner = this;
            window.Show();
        }

        protected override void OnClosing(CancelEventArgs e)
        {
            _uiTimer?.Stop();
            _systemManager?.Dispose();
            base.OnClosing(e);
        }
    }

    public class SensorStatusItem
    {
        public string Name { get; set; }
        public string Status { get; set; }
        public int RawX { get; set; }
        public int RawY { get; set; }
        public int RawZ { get; set; }
        public double SR { get; set; }
        public double AZ { get; set; }
        public double EL { get; set; }
        public string TagTime { get; set; }
    }
}
