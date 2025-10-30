using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using UDiskManage.Model.DTO;
using UDiskManage.Utils;

namespace UDiskManage
{
    public partial class ScanForm : Form
    {
        public ScanForm(string uDiskID)
        {
            InitializeComponent();
            this.lbScanUDiskID.Text = "";
            this.lbScanUDiskID.Text = uDiskID;
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            //如果lbScanUDiskID.Text 不为空
            if (!string.IsNullOrEmpty(lbScanUDiskID.Text))
            {
                //如果bScanResult.Text 不为空
                if (!string.IsNullOrEmpty(cbScanResult.SelectedItem.ToString()))
                {
                    //将杀毒结果提交到API
                    string scanresult = cbScanResult.SelectedItem.ToString();
                    
                    API_UDiskScanRecordDTO rs=new API_UDiskScanRecordDTO
                    {
                        UdiskSerialNo = lbScanUDiskID.Text,
                        ScanResult = scanresult,
                        ScanSTime = DateTime.Now,
                        ScanEtime = DateTime.Now,
                        CreateMachine = Environment.MachineName,
                        ScanDetail = tbScanDetail.Text

                    };
                    string message = ""; 
                    string result = ApiHelper.UDiskScanRecord(rs, ref message);
                    if (result == "200")
                    {
                        MessageBox.Show("Submit Success！");
                    }
                    else
                    {
                        MessageBox.Show("Failed ！"+ result); 
                    } 
                }
                else
                {
                    MessageBox.Show("Please Select Scan Result！");
                }
            }
        }
    }
}
