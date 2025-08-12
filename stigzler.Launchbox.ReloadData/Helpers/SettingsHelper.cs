using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using Unbroken.LaunchBox.Plugins;

namespace stigzler.Launchbox.ReloadData.Helpers
{
    internal static class SettingsHelper
    {
        internal static void UpdateSettingsFromIniFile()
        {
            string iniFilePath = System.IO.Path.Combine(
                Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location), "settings.ini");

            string[] iniLines = File.ReadAllLines(iniFilePath);

            foreach (string line in iniLines)
            {
                if (line.StartsWith(';') || line.StartsWith('#')) continue; // skips any comments

                KeyValuePair<string, string> keyValuePair = new KeyValuePair<string, string>(line.Split('=').First(), line.Split('=').Last());

                switch (keyValuePair.Key)
                {
                    case "Caption": // Caption
                        Properties.Settings.Default.Caption = keyValuePair.Value;
                        break;

                    case "ShowInLaunchbox": // ShowInLaunchBox
                        Properties.Settings.Default.ShowInLaunchBox = bool.TryParse(keyValuePair.Value, out var showInLaunchBox) && showInLaunchBox;
                        break;

                    case "ShowInBigbox": // ShowInBigBox
                        Properties.Settings.Default.ShowInBigbox = bool.TryParse(keyValuePair.Value, out var showInBigbox) && showInBigbox;
                        break;

                    case "AllowInBigBoxWhenLocked": // AllowInBigBoxWhenLocked
                        Properties.Settings.Default.AllowInBigBoxWhenLocked = bool.TryParse(keyValuePair.Value, out var allowInBigBoxWhenLocked) && allowInBigBoxWhenLocked;
                        break;
                }
            }
        }
    }
}