using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Unbroken.LaunchBox.Plugins;
using Unbroken.LaunchBox.Plugins.Data;

namespace stigzler.Launchbox.ReloadData.Hooks
{
    internal class SystemEvents : ISystemEventsPlugin
    {
        public void OnEventRaised(string eventType)
        {
            switch (eventType)
            {
                case SystemEventTypes.PluginInitialized:
                    // Update settings from the ini file when LaunchBox starts up
                    Helpers.SettingsHelper.UpdateSettingsFromIniFile();
                    break;
            }
        }
    }
}