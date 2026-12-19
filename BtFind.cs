using System;
using System.Threading;
using System.Collections.Generic;
using Windows.Devices.Bluetooth.Advertisement;
using Windows.Foundation;

class BtFind {
    static Dictionary<ulong,int> best = new Dictionary<ulong,int>();
    static Dictionary<ulong,int> last = new Dictionary<ulong,int>();
    static Dictionary<ulong,string> names = new Dictionary<ulong,string>();

    static void Main(string[] args) {
        int secs = args.Length > 0 ? int.Parse(args[0]) : 15;
        var w = new BluetoothLEAdvertisementWatcher();
        w.ScanningMode = BluetoothLEScanningMode.Active;
        w.Received += delegate(BluetoothLEAdvertisementWatcher s, BluetoothLEAdvertisementReceivedEventArgs e) {
            ulong a = e.BluetoothAddress;
            int r = e.RawSignalStrengthInDBm;
            last[a] = r;
            if(!best.ContainsKey(a) || r > best[a]) best[a] = r;
            if(!string.IsNullOrEmpty(e.Advertisement.LocalName)) names[a]=e.Advertisement.LocalName;
        };
        w.Start();
        Console.WriteLine("Scanning " + secs + "s (BLE)...");
        Thread.Sleep(secs*1000);
        w.Stop();
        Console.WriteLine("ADDR          BEST  LAST  NAME");
        var keys = new List<ulong>(last.Keys);
        keys.Sort((x,y)=> last[y].CompareTo(last[x]));
        foreach(var a in keys){
            string n = names.ContainsKey(a)?names[a]:"(no name)";
            Console.WriteLine(a.ToString("X12")+"  "+best[a]+"   "+last[a]+"   "+n);
        }
        Console.WriteLine("TOTAL="+last.Count);
    }
}
