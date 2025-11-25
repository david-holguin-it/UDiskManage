using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using UDiskManage.Model;
using UDiskManage.Model.DTO;
using UDiskManage.Utils;
using static System.Net.Mime.MediaTypeNames;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using Application = System.Windows.Forms.Application;

namespace UDiskManage
{
    public partial class MainForm : Form
    {
        //Local MachineName
        private string _computerName = Environment.MachineName;
        public string _nowLang = "en";
        public string _uDiskID = "";
        public string _ReadUDiskErrormsg = "";

        DataTable dt = new DataTable();
        public MainForm()
        {
            InitializeComponent();
            LogInfo($"System Init Success,PC:{_computerName}");
            timer1.Start();

            dt.Columns.Add("ID");
            dt.Columns.Add("Utag");
            dt.Columns.Add("UdiskSerialNo");
            dt.Columns.Add("Utype");
            dt.Columns.Add("RegisterDate");
            dt.Columns.Add("GetDate");
            dt.Columns.Add("KeepBadge");
            dt.Columns.Add("KeepName");
            dt.Columns.Add("KeepDep");
            dt.Columns.Add("KeepTel");
            //   dt.Columns.Add("Status");
            dt.Columns.Add("StatusName");
            // dt.Columns.Add("DataStatus");
            dt.Columns.Add("Cdt");
            dt.Columns.Add("CreateMachine");
        }
        /// <summary>
        /// Regiester 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnRegister_Click(object sender, EventArgs e)
        {
            this.btnRegister.Enabled = false;//Disable Button 
            if (!string.IsNullOrEmpty(_uDiskID))
            {
                if (string.IsNullOrEmpty(tbUTag.Text))
                {
                    LogInfo("U-Tag Required");
                    this.btnRegister.Enabled = true;//Disable Button
                    return;
                }

                string Plant = "";

                if (_computerName.Contains("IMP"))
                {
                    Plant = "IMP";
                }
                else
                {
                    Plant = "IMX";
                }

                API_UDiskInfoDTO diskInfoDTO = new API_UDiskInfoDTO
                {
                    PlantArea = Plant,//System.Configuration.ConfigurationManager.AppSettings["PlantArea"],
                    UdiskSerialNo = _uDiskID,
                    Utype = rdUdiskType.Text,
                    CreateMachine = _computerName,
                    UTag = tbUTag.Text.Trim().ToUpper()
                };

                string result = "";
                string Status = ApiHelper.RegisterUDiskInfo(diskInfoDTO, ref result);

                LogInfo(result);

                if (Status == "200")
                {
                    lbRegisterResult.Text = "Success";
                    lbRegisterScanResult.Text = "Wait Scan";

                }
            }
            else
            {
                LogInfo("Cannot found USB Disk");
            }
            this.btnRegister.Enabled = true;
        }
        /// <summary>
        ///  Return
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnReturn_Click(object sender, EventArgs e)
        {
            this.btnRegister.Enabled = false;
            if (!string.IsNullOrEmpty(_uDiskID))
            {
                string ScanResult = "Y";

                if (ScanResult == "Y")
                {
                    lbReturnScanResult.Text = ScanResult;
                    API_UDiskReturnDTO diskReturnDTO = new API_UDiskReturnDTO
                    {
                        UdiskSerialNo = _uDiskID,
                        CreateMachine = _computerName
                    };
                    string message = "";
                    string result = ApiHelper.UDiskReturn(diskReturnDTO, ref message);
                    if (result == "200")
                    {
                        LogInfo(message);
                        LogInfo($"Return Success");
                    }
                    else
                    {
                        LogInfo($"Return Failed,{result}");
                    }
                }
                else
                {
                    LogInfo($"Return Failed,Scan Result：{ScanResult}");
                }
            }
            else
            {
                LogInfo("Cannot found USB Disk");
            }
            this.btnRegister.Enabled = true;//按钮禁用

        }
        /// <summary>
        /// Out
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnOut_Click(object sender, EventArgs e)
        {
            this.btnOut.Enabled = false;
            if (string.IsNullOrEmpty(tbOutTel.Text))
            {
                LogInfo("Phone Required");
            }
            else if (string.IsNullOrEmpty(tblqBadge.Text))
            {
                LogInfo("Emp No. Required");
            }
            else if (string.IsNullOrEmpty(lbDepB.Text))
            {
                LogInfo("Dept. Required");
            }
            else if (!string.IsNullOrEmpty(_uDiskID))
            {

                string ScanResult = "Y";
                if (ScanResult == "Y")
                {
                    lbOutScanResult.Text = ScanResult;


                    API_UDiskOutDTO diskOutDTO = new API_UDiskOutDTO
                    {
                        UdiskSerialNo = _uDiskID,
                        CreateMachine = _computerName,
                        NewKeepBadge = tblqBadge.Text,
                        NewKeepDep = lbDepB.Text,
                        NewKeepTel = tbOutTel.Text,

                    };
                    string message = "";
                    string result = ApiHelper.UDiskOut(diskOutDTO, ref message);
                    if (result == "200")
                    {
                        lbOutScanResult.Text = message;
                        LogInfo(message);
                    }
                    else
                    {
                        LogInfo(result);
                    }
                }
                else
                {
                    LogInfo($"Operate Out Failed, Scan Result：{ScanResult}");
                    return;
                }


            }
            else
            {
                LogInfo("Cannot found USB Disk");
            }
            this.btnOut.Enabled = true;//按钮禁用
        }

        /// <summary>
        /// Query
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnSearch_Click(object sender, EventArgs e)
        {
            this.btnSearch.Enabled = false;
            if (!string.IsNullOrEmpty(_uDiskID))
            {
                LogInfo($"Query {_uDiskID}");
                string msg = "";
                ApiUdisk uDiskInfo = ApiHelper.GetUDiskInfoByUDiskSerialNo(_uDiskID, ref msg);
                if (uDiskInfo != null)
                {
                    lbsearchuBadge.Text = uDiskInfo.KeepBadge + "-" + uDiskInfo.KeepName;
                    lbsearchlqdate.Text = uDiskInfo.GetDate.HasValue ? uDiskInfo.GetDate.Value.ToString("yyyy-MM-dd") : "";
                    lbsearchdep.Text = uDiskInfo.KeepDep;
                    lbsearchStatus.Text = uDiskInfo.StatusName;
                    LogInfo(msg);
                }
                else
                {
                    LogInfo(msg);
                }
            }
            else
            {
                LogInfo("Cannot found USB Disk");
            }
            this.btnSearch.Enabled = true;
        }
        private void tblqBadge_Leave(object sender, EventArgs e)
        {
            lbDepB.Text = "";
            lbBadgeName.Text = "";

            if (tblqBadge.Text.Trim().Length == 9)
            {
                string message = "";
                ApiUser user = ApiHelper.GetUserInfo(tblqBadge.Text.Trim(), ref message);
                LogInfo(message);
                if (user != null)
                {
                    lbDepB.Text = user.DepName;
                    lbBadgeName.Text = user.Name;
                }
            }
        }
        public void LogInfo(string log)
        {
            if (!string.IsNullOrEmpty(log))
            {
                string Time = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                rtLog.AppendText(Time + "   " + log + "\n");
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            string errorMsg = "";
            string uDiskID = UdiskHelper.GetUSBHardwareID("UID", ref errorMsg);
            _ReadUDiskErrormsg = errorMsg;

            if (!string.IsNullOrEmpty(_ReadUDiskErrormsg))
            {
                LogInfo($"Read USB Disk Error:{_ReadUDiskErrormsg}");
            }
            if (string.IsNullOrEmpty(uDiskID))
            {
                _uDiskID = uDiskID;
                lbRegisterUDiskID.Text = "xxxxxxxx";
                lbInUDiskID.Text = "xxxxxxxx";
                lbOutUDiskID.Text = "xxxxxxxx";
                lbScanUDiskID.Text = "xxxxxxxx";
                lbSearchUDiskID.Text = "xxxxxxxx";
            }
            else if (_uDiskID != uDiskID)
            {
                _uDiskID = uDiskID;
                LogInfo($"Find New USB Disk:{_uDiskID}");
                if (!string.IsNullOrEmpty(_uDiskID))
                {
                    lbRegisterUDiskID.Text = _uDiskID;
                    lbInUDiskID.Text = _uDiskID;
                    lbOutUDiskID.Text = _uDiskID;
                    lbScanUDiskID.Text = _uDiskID;
                    lbSearchUDiskID.Text = _uDiskID;
                }
            }

        }

        private void btnManScan_Click(object sender, EventArgs e)
        {

            if (_computerName.Contains("IMP"))
            {
                Process.Start(@"C:\ProgramData\Microsoft\Windows\Start Menu\Programs\Trend Micro Apex One Security Agent.exe");
            }
            else
            {
                Process.Start(@"C:\Program Files (x86)\Trend Micro\OfficeScan Client\PccNt.exe");
            }
            


            this.btnManScan.Enabled = false;
            if (!string.IsNullOrEmpty(_uDiskID))
            {
                LogInfo($"Start Add Scan Result {_uDiskID}");

                ScanForm scanForm = new ScanForm(_uDiskID);
                scanForm.ShowDialog();
            }
            else
            {
                LogInfo("Cannot found USB Disk");
            }
            this.btnManScan.Enabled = true;
        }

        private void 退出ExitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void englishToolStripMenuItem_Click(object sender, EventArgs e)
        {
            _nowLang = "en";
            ChangeLang();
        }

        private void 中文简体ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            _nowLang = "zh";
            ChangeLang();
        }

        public void ChangeLang()
        {
            if (_nowLang == "en")
            {
                #region English
                this.Text = "USB Disk Management";
                tabControl1.TabPages[0].Text = "Register";
                tabControl1.TabPages[1].Text = "Return";
                tabControl1.TabPages[2].Text = "Out";
                tabControl1.TabPages[3].Text = "USB Disk Antivirus";
                tabControl1.TabPages[4].Text = "Label Copying";
                tabControl1.TabPages[5].Text = "Query";
                tabControl1.TabPages[6].Text = "UInventory";

                label1.Text = "USB Disk Management-Register";
                label3.Text = "Driver Type：";
                label4.Text = "USB Disk ID：";
                label6.Text = "Register Result：";

                if (lbRegisterResult.Text == "注册结果" || lbRegisterResult.Text == "Registration Result")
                {
                    lbRegisterResult.Text = "Registration Result";
                }

                label5.Text = "Antivirus Result：";
                if (lbRegisterScanResult.Text == "杀毒结果" || lbRegisterScanResult.Text == "Antivirus Result")
                {
                    lbRegisterScanResult.Text = "Antivirus Result";
                }
                rdUdiskType.Text = "General";
                btnRegister.Text = "Register";
                //-----------------------------
                label27.Text = "USB Disk Management-Return Stock";
                btnReturn.Text = "Return";
                label13.Text = "Driver Type：";
                radioButton1.Text = "General";
                label12.Text = "USB Disk ID：";
                label11.Text = "Antivirus Result：";
                if (lbReturnScanResult.Text == "杀毒结果" || lbReturnScanResult.Text == "Antivirus Results")
                {
                    lbReturnScanResult.Text = "杀毒结果";
                }
                //---------------------------
                label28.Text = "USB Disk Management-Out Stock";
                btnOut.Text = "Out";
                label20.Text = "Emp No.：";
                label25.Text = "Dept.：";
                label26.Text = "Phone：";

                if (lbBadgeName.Text == "姓名" || lbBadgeName.Text == "Name")
                {
                    lbBadgeName.Text = "Name";
                }

                if (lbDepB.Text == "部门" || lbDepB.Text == "Dept.")
                {
                    lbDepB.Text = "Dept.";
                }
                label19.Text = "USB Disk ID：";
                label18.Text = "Result：";
                //---------------
                label29.Text = "USB Disk Management-USB Disk Antivirus";

                btnManScan.Text = "Manual Upload";
                label35.Text = "USB Disk ID：";
                label34.Text = "Antivirus Result：";

                //---------------
                label2.Text = "USB Disk Management-Label Copying";

                //----------------
                label36.Text = "USB Disk Management-Query";
                label9.Text = "USB Disk ID：";
                label21.Text = "Custodian：";

                if (lbsearchuBadge.Text == "保管人" || lbsearchuBadge.Text == "Custodian")
                {
                    lbsearchuBadge.Text = "Custodian";
                }

                label23.Text = "Collection Date：";
                label24.Text = "Custodian Dept.：";

                label22.Text = "Status：";

                groupBox1.Text = "USB Disk Information";
                groupBox2.Text = "USB Disk Information";
                groupBox3.Text = "USB Disk Information";
                groupBox5.Text = "USB Disk Information";

                label17.Text = "Tips";
                btnSearch.Text = "Query";
                #endregion
            }
            else
            {
                this.Text = "U盘管理";
                tabControl1.TabPages[0].Text = "注册";
                tabControl1.TabPages[1].Text = "返仓";
                tabControl1.TabPages[2].Text = "出库";
                tabControl1.TabPages[3].Text = "U盘杀毒";
                tabControl1.TabPages[4].Text = "标签复印";
                tabControl1.TabPages[5].Text = "查询";

                label1.Text = "U盘管理-注册";
                label3.Text = "U盘类型：";
                label4.Text = "U盘硬件ID：";
                label6.Text = "注册结果：";

                if (lbRegisterResult.Text == "注册结果" || lbRegisterResult.Text == "Registration Results")
                {
                    lbRegisterResult.Text = "注册结果";
                }

                label5.Text = "杀毒结果：";
                if (lbRegisterScanResult.Text == "杀毒结果" || lbRegisterScanResult.Text == "Antivirus Results")
                {
                    lbRegisterScanResult.Text = "杀毒结果";
                }
                rdUdiskType.Text = "通用";
                btnRegister.Text = "U盘注册";
                //-----------------------------
                label27.Text = "U盘管理-返仓";
                btnReturn.Text = "U盘归还";
                label13.Text = "U盘类型：";
                radioButton1.Text = "通用";
                label12.Text = "U盘硬件ID：";
                label11.Text = "杀毒结果：";
                if (lbReturnScanResult.Text == "杀毒结果" || lbReturnScanResult.Text == "Antivirus Results")
                {
                    lbReturnScanResult.Text = "杀毒结果";
                }
                //---------------------------
                label28.Text = "U盘管理-出库";
                btnOut.Text = "U盘出库";
                label20.Text = "领取人工号：";
                label25.Text = "领取人部门：";
                label26.Text = "领取人电话：";

                if (lbBadgeName.Text == "姓名" || lbBadgeName.Text == "Name")
                {
                    lbBadgeName.Text = "姓名";
                }

                if (lbDepB.Text == "部门" || lbDepB.Text == "Dept.")
                {
                    lbDepB.Text = "部门";
                }
                label19.Text = "U盘硬件ID：";
                label18.Text = "出库结果：";
                //---------------
                label29.Text = "U盘管理-杀毒";

                btnManScan.Text = "手动上传";
                label35.Text = "U盘硬件ID：";
                label34.Text = "杀毒结果：";

                //---------------
                label2.Text = "U盘管理-标签复印";

                //----------------
                label36.Text = "U盘管理-查询";
                label9.Text = "U盘硬件ID：";
                label21.Text = "保管人：";

                if (lbsearchuBadge.Text == "保管人" || lbsearchuBadge.Text == "Custodian")
                {
                    lbsearchuBadge.Text = "保管人";
                }

                label23.Text = "领取日期：";
                label24.Text = "保管人部门：";

                label22.Text = "状态：";

                groupBox1.Text = "U盘信息";
                groupBox2.Text = "U盘信息";
                groupBox3.Text = "U盘信息";
                groupBox5.Text = "U盘信息";

                label17.Text = "提示信息";
                btnSearch.Text = "查询";
            }
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            toolStripStatusLabel1.Text = "Plant (" + System.Configuration.ConfigurationManager.AppSettings["PlantArea"] + ")";
        }

        private void rtLog_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtFilter_TextChanged(object sender, EventArgs e)
        {
            DataView dv = dt.Copy().DefaultView;
            if (dv == null) return;
            if (txtFilter.Text == "")
            {
            }
            else
            {
                dv.RowFilter = $"UdiskSerialNo LIKE '%{txtFilter.Text}%' OR Utag LIKE '%{txtFilter.Text}%' OR StatusName LIKE '%{txtFilter.Text}%'  OR CreateMachine LIKE '%{txtFilter.Text}%' ";

            }
            dataGridView1.DataSource = dv.ToTable();
        }

        private void btnRefreshTable_Click(object sender, EventArgs e)
        {
            fillTable();
        }
        private void fillTable()
        {

            string msg = "";
            dataGridView1.DataSource = null;
            dt.Rows.Clear();
            List<ApiUdisk> uDiskInfo = ApiHelper.GetUDiskList(System.Configuration.ConfigurationManager.AppSettings["PlantArea"], ref msg);
            foreach (ApiUdisk u in uDiskInfo)
            {
                DataRow dr = dt.NewRow();
                dr[dr.Table.Columns["ID"]] = u.Id;
                dr[dr.Table.Columns["UdiskSerialNo"]] = u.UdiskSerialNo;
                dr[dr.Table.Columns["Utype"]] = u.Utype;
                dr[dr.Table.Columns["RegisterDate"]] = u.RegisterDate;
                dr[dr.Table.Columns["GetDate"]] = u.GetDate;
                dr[dr.Table.Columns["KeepBadge"]] = u.KeepBadge;
                dr[dr.Table.Columns["KeepName"]] = u.KeepName;
                dr[dr.Table.Columns["KeepDep"]] = u.KeepDep;
                dr[dr.Table.Columns["KeepTel"]] = u.KeepTel;
                dr[dr.Table.Columns["Utag"]] = u.Utag;
                //   dr[dr.Table.Columns["Status"]] = u.Status;
                dr[dr.Table.Columns["StatusName"]] = u.StatusName;
                //   dr[dr.Table.Columns["DataStatus"]] = u.DataStatus;
                dr[dr.Table.Columns["Cdt"]] = u.Cdt;
                dr[dr.Table.Columns["CreateMachine"]] = u.CreateMachine;
                dt.Rows.Add(dr);
            }
            dataGridView1.DataSource = dt;
        }

        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 1)
            {
                string uDiskID = dataGridView1.SelectedRows[0].Cells["ID"].Value.ToString();
                string uDiskSerial = dataGridView1.SelectedRows[0].Cells["UdiskSerialNo"].Value.ToString();
                if (MessageBox.Show("Are you sure you want to remove this USB?", "Warning!", MessageBoxButtons.OKCancel) != DialogResult.OK) return;
                // Call API to remove
                ApiHelper.DeleteUDisk(System.Configuration.ConfigurationManager.AppSettings["PlantArea"], uDiskSerial);
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                dataGridView1.Rows[e.RowIndex].Selected = true;
            }
            if (e.RowIndex >= 0 && e.RowIndex < dataGridView1.Rows.Count)
            {
                var columnIndex = dataGridView1.Columns["UdiskSerialNo"]?.Index;
                if (columnIndex != null)
                {
                    string uSerial = dataGridView1.Rows[e.RowIndex].Cells["UdiskSerialNo"].Value.ToString();
                    History history = new History();
                    history.GetData(System.Configuration.ConfigurationManager.AppSettings["PlantArea"], uSerial);
                    history.ShowDialog();
                }
            } 
        }

        private void editConfigFileToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //    Config cfgFrm = new Config();
          //   cfgFrm.ShowDialog();
            string rutaConfig = AppDomain.CurrentDomain.SetupInformation.ConfigurationFile;
            Process.Start("explorer.exe", "/select," + rutaConfig);
        }
    }
}
