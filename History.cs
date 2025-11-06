using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using UDiskManage.Model;
using UDiskManage.Model.DTO;
using UDiskManage.Utils;

namespace UDiskManage
{
    public partial class History : Form
    {
        DataTable dtInOut = new DataTable();
        DataTable dtScan = new DataTable(); 
        public History()
        {
            InitializeComponent();
        }

        private void History_Load(object sender, EventArgs e)
        {

        }
        public void GetData(string plant, string uSerial)
        {
            getInOutHistory(plant, uSerial);
            getScanHistory(plant, uSerial);
        }

        private void getInOutHistory(string plant, string uSerial)
        {
            dtgvInOut.DataSource = null;
            dtInOut.Columns.Clear();
            dtInOut.Columns.Add("ID");
            dtInOut.Columns.Add("PlantArea");
            dtInOut.Columns.Add("UDiskSerialNo");
            dtInOut.Columns.Add("OpType");
            dtInOut.Columns.Add("OldKeepBadge");
            dtInOut.Columns.Add("OldKeepName");
            dtInOut.Columns.Add("OldKeepDep");
            dtInOut.Columns.Add("OldKeepTel");
            dtInOut.Columns.Add("OldStatus");
            dtInOut.Columns.Add("OldStatusName");
            dtInOut.Columns.Add("NewKeepBadge");
            dtInOut.Columns.Add("NewKeepName");
            dtInOut.Columns.Add("NewKeepDep");
            dtInOut.Columns.Add("NewKeepTel");
            dtInOut.Columns.Add("NewStatus");
            dtInOut.Columns.Add("NewStatusName");
            dtInOut.Columns.Add("CreateMachine");
            dtInOut.Columns.Add("Cdt");
            // obtener datos de la base de datos y llenar dtInOut 
            PageResult<APIUDiskInOutRecord> uDiskInOutInfo = ApiHelper.UDiskInOutRegisters(plant, uSerial);
            foreach (var uDiskInfo in uDiskInOutInfo.data)
                if (uDiskInfo != null && uDiskInfo.Id != 0)
                {   
                     DataRow row = dtInOut.NewRow();
                    row["ID"] =             uDiskInfo.Id.ToString() ?? "";
                    row["PlantArea"] =      uDiskInfo.PlantArea ?? "";
                    row["UDiskSerialNo"] =  uDiskInfo.UdiskSerialNo ?? "";
                    row["OpType"] =         uDiskInfo.OpType  ?? "";
                    row["OldKeepBadge"] =   uDiskInfo.OldKeepBadge ??"";
                    row["OldKeepName"] =    uDiskInfo.OldKeepName ??"";
                    row["OldKeepDep"] =     uDiskInfo.OldKeepDep  ?? "";
                    row["OldKeepTel"] =     uDiskInfo.OldKeepTel  ?? "";
                    row["OldStatus"] =      uDiskInfo.OldStatus  ?? ""; ;
                    row["OldStatusName"] =  uDiskInfo.OldStatusName  ?? "";
                    row["NewKeepBadge"] =   uDiskInfo.NewKeepBadge ?? "";
                    row["NewKeepName"] =    uDiskInfo.NewKeepName ?? "";
                    row["NewKeepDep"] =     uDiskInfo.NewKeepDep  ?? "";
                    row["NewKeepTel"] =     uDiskInfo.NewKeepTel  ?? "";
                    row["NewStatus"] =      uDiskInfo.NewStatus  ?? "";
                    row["NewStatusName"] =  uDiskInfo.NewStatusName ?? "";
                    row["CreateMachine"] =  uDiskInfo.CreateMachine ?? "";
                    row["Cdt"] = uDiskInfo.Cdt ?? "";
                    dtInOut.Rows.Add(row);
                }  
                dtgvInOut.DataSource = dtInOut;
        }
        private void getScanHistory(string plant, string uSerial)
        {
            dtgvScanHistory.DataSource = null;
            dtScan.Columns.Clear();
            dtScan.Columns.Add("PlantArea");
            dtScan.Columns.Add("UdiskSerialNo");
            dtScan.Columns.Add("ScanSTime");
            dtScan.Columns.Add("ScanEtime");
            dtScan.Columns.Add("ScanResult");
            dtScan.Columns.Add("ScanDetail");
            dtScan.Columns.Add("CreateMachine");
            dtScan.Columns.Add("Cdt");

            // obtener datos de la base de datos y llenar dtScan
            PageResult<APIUDiskScanRecord> uDiskScanInfo = ApiHelper.UDiskScanRegisters(plant, uSerial);
            if (uDiskScanInfo != null && uDiskScanInfo.data != null)
            {
                foreach (var record in uDiskScanInfo.data)
                {
                    DataRow row = dtScan.NewRow();
                    row["PlantArea"] =      record.PlantArea ?? "";
                    row["UdiskSerialNo"] =  record.UdiskSerialNo ?? "";
                    row["ScanSTime"] =      record.ScanSTime.ToString();
                    row["ScanEtime"] =      record.ScanEtime.ToString();
                    row["ScanResult"] =     record.ScanResult ?? "";
                    row["ScanDetail"] =     record.ScanDetail ?? "";
                    row["CreateMachine"] =  record.CreateMachine ?? "";
                    row["Cdt"] =            record.Cdt ?? "";
                    dtScan.Rows.Add(row);
                }
            }
            dtgvScanHistory.DataSource = dtScan;
        }

        private void dtgvInOut_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
