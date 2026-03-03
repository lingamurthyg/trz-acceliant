/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : TRZ058
Module Name : Acceliant DataAccessLayer
File Name : ConnectionManager.cs
Type : DBLayer Object
Description : 
Author : Trianz
Copyright : Trianz
Current Version : 1.0
Created on : 11-Jul-2012
Last Modified on : 
--------------------------------------------------------------------------------------------------------------------------------
Version     Date            Author          Change Description
1.0         11-Jul-2012     Trianz     Initial version     
-------------------------------------------------------------------------------------------------------------------------------
 */

using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Reflection;
using System.Data.Common;
using System.IO.MemoryMappedFiles;
using System.Threading;
using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;
using System.Data.SqlClient;
using System.Xml;
using System.Web;
using System.Security.Cryptography;

namespace Acceliant.DataHandler
{
    /// <summary>
    /// ConnectionManager takes care of establishing the connection to the database parameters specified into web.config or app.config file.
    /// </summary>
    public class ConnectionManager
    {

        private string strConnectionName = string.Empty;
        public string strConnectionString = string.Empty;
        private string strProviderName = string.Empty;
        private AssemblyProvider objAssemblyProvider = null;
        string lstrPswdEncryptStatus = string.Empty;
        const string EncryptionKey = "560A18CD-6346-4CF0-A2E8-671F9B6B9EA9";
        public ConnectionManager(string strTrialName, string strSchemaName)
        {
            try
            {
                string lstrPassword = string.Empty;
                strConnectionName = Configuration.DefaultConnection;
                strConnectionString = Configuration.ConnectionString;
                strProviderName = Configuration.ProviderName;
                objAssemblyProvider = new AssemblyProvider(strProviderName);                     
                lstrPswdEncryptStatus = Configuration.GetPasswordEncryptionStatus; 
                if (lstrPswdEncryptStatus == "YES") {
                    SqlConnectionStringBuilder builder = new SqlConnectionStringBuilder(strConnectionString);
                    lstrPassword = builder.Password;
                    if (lstrPassword != string.Empty)
                        Decrypt(lstrPassword);
                }     
             
                if (!strSchemaName.ToUpper().Equals("CTADMIN"))
                {
                    strConnectionString = GetDBDetailsFromCTAdmin(strTrialName, strSchemaName);
                }
            }
            catch (Exception objEx) { throw objEx; }
        }

      

        private string GetDBDetailsFromCTAdmin(string strTrialName, string strSchemaName)
        {
            string strDBLoginID = string.Empty;
            string strDBPwd = string.Empty;

            try
            {
                string strTableName = string.Empty;
                switch (strSchemaName.ToUpper())
                {
                    case "CTTRIAL":
                        strTableName = "CTDBDETAILS";
                        break;
                    case "CTLOG":
                        strTableName = "CTLOGSERVICES";
                        break;
                    case "CTEPRO":
                        strTableName = "CTEPRODBDETAILS";
                        break;
                    default:
                        break;

                }

                DBHelper objDBHelper = new DBHelper(strTrialName, SchemaName.ADMIN);
                DataTable dtDBDetails = new DataTable();
                switch (strProviderName.ToUpper())
                {
                    case "SYSTEM.DATA.ORACLECLIENT":
                            dtDBDetails = objDBHelper.FillDataTable("SELECT B.KEYNAME,DECODE(B.KEYNAME,'DBPwd', TRIM(RETPWD(B.KEYVALUE,'56Bitkey')), B.KEYVALUE) KEYVALUE" +
                                " FROM CTTRIALS A, " + strTableName + " B " +
                                " WHERE A.TRIALNAME = '" + strTrialName + "' " +
                                " AND A.TRIALID = B.TRIALID ");
                        break;
                    case "SYSTEM.DATA.SQLCLIENT":
                            dtDBDetails = objDBHelper.FillDataTable("SELECT B.KEYNAME,B.KEYVALUE " +
                                " FROM CTTRIALS A, " + strTableName + " B " +
                                " WHERE A.TRIALNAME = '" + strTrialName + "' " +
                                " AND A.TRIALID = B.TRIALID ");
                        break;
                    default:
                        break;

                }
                foreach (DataRow drow in dtDBDetails.Rows)
                {
                    if (drow[0].ToString() == "DBLoginID")
                        strDBLoginID = drow["KEYVALUE"].ToString();
                    if (drow[0].ToString() == "DBPwd")
                        strDBPwd = drow["KEYVALUE"].ToString();

                }
                return GetDBConnectionString(strDBLoginID, strDBPwd); ;
            }
            catch (Exception objEx) { throw objEx; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private string GetDBConnectionString(string strUserID, string strPWD)
        {
            try
            {
                string strTempConnectionString = string.Empty;
                string[] arrConnectionString = strConnectionString.Split(';');
                foreach (string strTemp in arrConnectionString)
                {
                    if (strTemp.ToUpper().IndexOf("DATA SOURCE") > -1)
                                strTempConnectionString += strTemp + ";";
                    
                    switch (strProviderName.ToUpper())
                    {
                        case "SYSTEM.DATA.ORACLECLIENT":
                            if (strTemp.ToUpper().IndexOf("PASSWORD") > -1)
                                strTempConnectionString += "Password=" + strPWD + ";";

                            if (strTemp.ToUpper().IndexOf("USER ID") > -1)
                                strTempConnectionString += "User ID=" + strUserID + ";";
                            
                            break;
                        
                        case "SYSTEM.DATA.SQLCLIENT":
                            if (strTemp.ToUpper().IndexOf("PASSWORD") > -1)
                                strTempConnectionString += "Password=" + strPWD + ";";

                            if (strTemp.ToUpper().IndexOf("USER ID") > -1)
                                strTempConnectionString += "User ID=" + strUserID + ";";

                            if (strTemp.ToUpper().IndexOf("INITIAL CATALOG") > -1)
                                strTempConnectionString += "Initial Catalog=" + strUserID + ";";
                            break;

                        default:
                            break;
                    }
                    switch (strProviderName.ToUpper())
                    {
                        case "SYSTEM.DATA.ORACLECLIENT":
                            strTempConnectionString += "Unicode=True;";
                            break;

                        case "SYSTEM.DATA.SQLCLIENT":
                            break;

                        default:
                            break;
                    }
                }
                return strTempConnectionString;
            }
            catch (Exception objEx){ throw objEx; }
        }

        public string ConnectionString
        {
            get
            {
                return strConnectionString;
            }
        }

        public string ProviderName
        {
            get
            {
                return strProviderName;
            }
        }


        /// <summary>
        /// Establish Connection to the database and Return an open connection.
        /// </summary>
        /// <returns>Open connection to the database</returns>
        public IDbConnection GetConnection()
        {   
            IDbConnection dcon = objAssemblyProvider.Factory.CreateConnection();
            dcon.ConnectionString = strConnectionString;

            try
            {
                dcon.Open();
            }
            catch (Exception objEx)
            {
                throw objEx;
            }

            return dcon;
        }

        private Object ByteArrayToObject(byte[] arrBytes)
        {
            try
            {
                MemoryStream memStream = new MemoryStream();
                BinaryFormatter binForm = new BinaryFormatter();
                memStream.Write(arrBytes, 0, arrBytes.Length);
                memStream.Seek(0, SeekOrigin.Begin); Object obj = (Object)
                binForm.Deserialize(memStream);
                return obj;
            }
            catch { return null; }
        }

        public void Decrypt(string cipherText)
        {
            try
            {
                byte[] cipherBytes = Convert.FromBase64String(cipherText);
                string lstrDecryptedPswd = string.Empty;
                using (Aes encryptor = Aes.Create())
                {
                    Rfc2898DeriveBytes pdb = new Rfc2898DeriveBytes(EncryptionKey, new byte[] { 0x49, 0x76, 0x61, 0x6e, 0x20, 0x4d, 0x65, 0x64, 0x76, 0x65, 0x64, 0x65, 0x76 });
                    encryptor.Key = pdb.GetBytes(32);
                    encryptor.IV = pdb.GetBytes(16);
                    using (MemoryStream ms = new MemoryStream())
                    {
                        using (CryptoStream cs = new CryptoStream(ms, encryptor.CreateDecryptor(), CryptoStreamMode.Write))
                        {
                            cs.Write(cipherBytes, 0, cipherBytes.Length);
                            cs.Close();
                        }
                        lstrDecryptedPswd = Encoding.Unicode.GetString(ms.ToArray());
                    }
                    strConnectionString = strConnectionString.Replace(cipherText, lstrDecryptedPswd);
                }
            }
            catch (Exception ex) { }
        }

        //private string Encrypt(string clearText)
        //{
        //    try
        //    {

        //        byte[] clearBytes = Encoding.Unicode.GetBytes(clearText);
        //        using (Aes encryptor = Aes.Create())
        //        {
        //            Rfc2898DeriveBytes pdb = new Rfc2898DeriveBytes(EncryptionKey, new byte[] { 0x49, 0x76, 0x61, 0x6e, 0x20, 0x4d, 0x65, 0x64, 0x76, 0x65, 0x64, 0x65, 0x76 });
        //            encryptor.Key = pdb.GetBytes(32);
        //            encryptor.IV = pdb.GetBytes(16);
        //            using (MemoryStream ms = new MemoryStream())
        //            {
        //                using (CryptoStream cs = new CryptoStream(ms, encryptor.CreateEncryptor(), CryptoStreamMode.Write))
        //                {
        //                    cs.Write(clearBytes, 0, clearBytes.Length);
        //                    cs.Close();
        //                }
        //                clearText = Convert.ToBase64String(ms.ToArray());
        //            }
        //        }
        //        return clearText;
        //    }
        //    catch (Exception ex)
        //    { return clearText; }
        //}
    }
}
