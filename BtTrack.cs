using System;
using System.Threading;
using Windows.Devices.Bluetooth.Advertisement;

class BtTrack {
    static int prev = -999;
    static void Main(string[] args) {
        string target = args.Length > 0 ? args[0].ToUpper() : "STORMCALL";
        int secs = args.Length > 1 ? int.Parse(args[1]) : 40;
        var w = new BluetoothLEAdvertisementWatcher();
        w.ScanningMode = BluetoothLEScanningMode.Active;
        Console.WriteLine("Locked on target containing: " + target + "   (walk around; " + secs + "s)");
        Console.WriteLine("-30=on top of it   -60=same room   -80=far   -95=very far\n");
        w.Received += delegate(BluetoothLEAdvertisementWatcher s, BluetoothLEAdvertisementReceivedEventArgs e) {
            string name = e.Advertisement.LocalName == null ? "" : e.Advertisement.LocalName.ToUpper();
            string addr = e.BluetoothAddress.ToString("X12");
            if(name.IndexOf(target) < 0 && addr.IndexOf(target) < 0) return;
            int r = e.RawSignalStrengthInDBm;
            int bars = (r + 100) / 3; if(bars < 0) bars = 0; if(bars > 23) bars = 23;
            string bar = new string('#', bars) + new string('.', 23 - bars);
            string trend = prev==-999 ? "  --  " : (r > prev+1 ? " HOTTER" : (r < prev-1 ? " colder" : "  ~~  "));
            prev = r;
            Console.WriteLine(DateTime.Now.ToString("HH:mm:ss") + "  " + r + " dBm  [" + bar + "]" + trend);
        };
        w.Start();
        Thread.Sleep(secs*1000);
        w.Stop();
        Console.WriteLine("\n(done)");
    }
}
