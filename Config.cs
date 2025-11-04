using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Configuration;
namespace UDiskManage
{
    public partial class Config : Form
    {
        public Config()
        {
            InitializeComponent(); 
            string PlantArea = ConfigurationManager.AppSettings["PlantArea"];
            comboBox1.SelectedValue = PlantArea;
        }

        private void btnSaveConfig_Click(object sender, EventArgs e)
        {
            var config = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);
            config.AppSettings.Settings["PlantArea"].Value = comboBox1.SelectedValue.ToString();
            config.Save(ConfigurationSaveMode.Modified);
            ConfigurationManager.RefreshSection("PlantArea");
            Close();
        }
    }
}
