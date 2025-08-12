using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Unbroken.LaunchBox.Plugins;

namespace stigzler.Launchbox.ReloadData.Hooks
{
    internal class ReloadGamesMenuItem : ISystemMenuItemPlugin
    {
        public string Caption => Properties.Settings.Default.Caption;

        public System.Drawing.Image IconImage => Properties.Resources.GamesUpdate;

        public bool ShowInLaunchBox => Properties.Settings.Default.ShowInLaunchBox;

        public bool ShowInBigBox => Properties.Settings.Default.ShowInBigbox;

        public bool AllowInBigBoxWhenLocked => Properties.Settings.Default.AllowInBigBoxWhenLocked;

        public void OnSelected()
        {
            PluginHelper.DataManager.ForceReload();
        }
    }
}