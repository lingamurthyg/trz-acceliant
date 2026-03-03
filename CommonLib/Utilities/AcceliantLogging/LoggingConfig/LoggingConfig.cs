using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Microsoft.Win32;
using System.Xml;
using Acceliant.LogHandler;

namespace Acceliant.LoggingConfig
{
    public partial class LoggingConfig : Form
    {
        private const string strRegPath = "SOFTWARE\\Acceliant\\";

        public LoggingConfig()
        {
            InitializeComponent();
        }


        private void LoggingConfig_Load(object sender, EventArgs e)
        {
            try
            {
               GetDataFromConfig();
               btnSave.Visible = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void GetDataFromConfig()
        {
            XmlDocument objXmlDoc = new XmlDocument();
            try
            {
                objXmlDoc.Load("LogConfig.xml");

                string strLogFilesPath = objXmlDoc.SelectSingleNode("configuration/logfilespath").InnerText;
                txtLogFiles.Text = strLogFilesPath;
            
                XmlNodeList objXmlNodeLst = objXmlDoc.SelectNodes("configuration/component");
                foreach (XmlNode xnode in objXmlNodeLst)
                {
                    dgvComponents.Rows.Add();
                    int RowIndex = dgvComponents.RowCount - 1;
                    DataGridViewRow dgvrow = dgvComponents.Rows[RowIndex];
                    dgvrow.Cells[0].Value = xnode.ChildNodes[0].InnerText;

                    DataGridViewCheckBoxCell dgvCBCell = (DataGridViewCheckBoxCell) dgvrow.Cells[1];
                    if (xnode.ChildNodes[1].InnerText == "1")
                        dgvCBCell.Value = true;
                    else
                        dgvCBCell.Value = false;
                        
                    DataGridViewCheckBoxCell dgvCBCell1 = (DataGridViewCheckBoxCell)dgvrow.Cells[2];
                    if (xnode.ChildNodes[2].InnerText == "1")
                        dgvCBCell1.Value = true;
                    else
                        dgvCBCell1.Value = false;

                }
              
                objXmlDoc = null;
            }
            catch (Exception ex)
            {
                objXmlDoc = null;
                MessageBox.Show(ex.ToString());
            }
        }

        private void FillDataGrid()
        {
            try
            {
             
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }
        private void btnLogFiles_Click(object sender, EventArgs e)
        {
            try
            {
                DialogResult dg = fbDialog.ShowDialog();
                if (dg == System.Windows.Forms.DialogResult.OK)
                {
                    txtLogFiles.Text = fbDialog.SelectedPath;
                }
            }
            catch (Exception ex){
                MessageBox.Show(ex.ToString());
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            XmlDocument objXmlDoc = new XmlDocument();
            try
            {
                objXmlDoc.Load("LogConfig.xml");

                objXmlDoc.SelectSingleNode("configuration/logfilespath").InnerText = txtLogFiles.Text.Trim();

                for (int i = 0; i < dgvComponents.Rows.Count; i++)
                {

                    XmlNode objxmlnode = objXmlDoc.SelectSingleNode("configuration//component[name='"+dgvComponents.Rows[i].Cells[0].Value+"']");
                    DataGridViewCheckBoxCell dgvCBCell = (DataGridViewCheckBoxCell)dgvComponents.Rows[i].Cells[1];
                    if (Convert.ToBoolean(dgvCBCell.Value) == true)
                    {
                        objxmlnode.ChildNodes[1].InnerText = "1";
                    }
                    else
                    {
                        objxmlnode.ChildNodes[1].InnerText = "0";
                    }

                    DataGridViewCheckBoxCell dgvCBCell1 = (DataGridViewCheckBoxCell)dgvComponents.Rows[i].Cells[2];
                    if (Convert.ToBoolean(dgvCBCell1.Value) == true)
                    {
                        objxmlnode.ChildNodes[2].InnerText = "1";
                    }
                    else
                    {
                        objxmlnode.ChildNodes[2].InnerText = "0";
                    }
                }
                objXmlDoc.Save("LogConfig.xml");
                objXmlDoc = null;

                MessageBox.Show("Configuration Saved Successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                objXmlDoc = null;
                MessageBox.Show(ex.ToString());
            }
        }

        private void dgvComponents_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {

        }

    }
}





