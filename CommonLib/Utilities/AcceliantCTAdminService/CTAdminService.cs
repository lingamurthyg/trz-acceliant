using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.ServiceProcess;
using System.Text;
using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;
using System.IO.MemoryMappedFiles;
using Acceliant.DataHandler;

namespace Acceliant.AcceliantCTAdminService
{
    public partial class AccCTAdminService : ServiceBase
    {
        public AccCTAdminService()
        {
            InitializeComponent();
        }

        protected override void OnStart(string[] args)
        {
            try
            {
                DBHelper objDBHelper = new DBHelper();
                DataSet dsDBDetails = new DataSet();

                //Getting data from CTDBDETAILS
                DataTable dtDBDet = new DataTable("CTDBDETAILS");
                dtDBDet = objDBHelper.FillDataTable("SELECT A.TRIALNAME,B.KEYNAME,DECODE(B.KEYNAME,'DBPwd', TRIM(RETPWD(B.KEYVALUE,'56Bitkey')), B.KEYVALUE) KEYVALUE" +
                            " FROM CTTRIALS A, CTDBDETAILS B " +
                            " WHERE A.TRIALID = B.TRIALID ORDER BY A.TRIALNAME,B.KEYNAME");
                dsDBDetails.Tables.Add(dtDBDet);

                //Getting data from CTEPRODBDETAILS
                dtDBDet = new DataTable("CTEPRODBDETAILS");
                dtDBDet = objDBHelper.FillDataTable("SELECT A.TRIALNAME,B.KEYNAME,DECODE(B.KEYNAME,'DBPwd', TRIM(RETPWD(B.KEYVALUE,'56Bitkey')), B.KEYVALUE) KEYVALUE" +
                           " FROM CTTRIALS A, CTEPRODBDETAILS B " +
                           " WHERE A.TRIALID = B.TRIALID ORDER BY A.TRIALNAME,B.KEYNAME");
                dsDBDetails.Tables.Add(dtDBDet);

                //Getting data from CTLOGSERVICES
                dtDBDet = new DataTable("CTLOGSERVICES");
                dtDBDet = objDBHelper.FillDataTable("SELECT A.TRIALNAME,B.KEYNAME,DECODE(B.KEYNAME,'DBPwd', TRIM(RETPWD(B.KEYVALUE,'56Bitkey')), B.KEYVALUE) KEYVALUE" +
                           " FROM CTTRIALS A, CTLOGSERVICES B " +
                           " WHERE A.TRIALID = B.TRIALID ORDER BY A.TRIALNAME,B.KEYNAME");
                dsDBDetails.Tables.Add(dtDBDet);

                MemoryMappedFile mmf = MemoryMappedFile.CreateNew("CTADMIN", 100000);
                using (MemoryMappedViewStream stream = mmf.CreateViewStream())
                {
                    BinaryWriter writer = new BinaryWriter(stream);
                    byte[] barrMemBytes = ObjectToByteArray(dsDBDetails);
                    writer.Write(barrMemBytes);
                }
            }
            catch { }
        }

        protected override void OnStop()
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        private byte[] ObjectToByteArray(Object pDTObject)
        {
            try
            {
                if (pDTObject == null) return null;
                BinaryFormatter bf = new BinaryFormatter();
                MemoryStream ms = new MemoryStream();
                bf.Serialize(ms, pDTObject); 
                return ms.ToArray();
            }
            catch { return null; }
        } 
    }
}
