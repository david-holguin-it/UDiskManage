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
            //Si lbScanUDiskID.Text no está vacío
            if (!string.IsNullOrEmpty(lbScanUDiskID.Text))
            {
                //Si bScanResult.Text no está vacío
                if (!string.IsNullOrEmpty(cbScanResult.SelectedItem.ToString()))
                {
                    //Enviar los resultados del antivirus a la API
                    string scanresult = cbScanResult.SelectedItem.ToString();
                    
                    APIUDiskScanRecord rs=new APIUDiskScanRecord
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
