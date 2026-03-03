//////////////////////////////////////////////////////////////////////////////////
//                     COPYRIGHT 2010 TRIANZ HOLDINGS PVT LTD
//	   	    	             ALL RIGHTS RESERVED.                       
//
//////////////////////////////////////////////////////////////////////////////////
//   FILE NAME		    : ManageLinksRepository.cs
//   CLASS NAME(S)	    : ManageLinksRepository
//   ORIGINATOR		    : Hari Kishan Yedulla
//   DATE OF ORIGIN	    : 26-Nov-2010
//   Current Version #	: <1.000>
//
/////////////////////////////////////// REVISIONS ////////////////////////////////
//
// Date		     Name			         Version#    Description
// -----------	----------------------- ----------  ------------------------------
// 
//
//////////////////////////////////////////////////////////////////////////////////

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Acceliant.Domain.Epro.Entities;
using System.Configuration;
using System.Data;
using Acceliant.infrastructure.data.epro;
using Acceliant.DataHandler;

namespace Acceliant.infrastructure.data.epro
{
    /// <summary>
    /// This class is used to add, delete and update external links
    /// </summary>
    
    public class ManageLinksRepository
    {
        string strTrialName = string.Empty;
        string strOracle = "ORACLE";
        string strSqlServer = "SQLSERVER";
        //EproDBConnection eproConnection;
        /// <summary>
        /// Publi constructor
        /// </summary>
        /// <param name="TrialName">Trial Name</param>
        public ManageLinksRepository(string pstrTrialName)
        {
            strTrialName = pstrTrialName;
            //eproConnection = EproDBConnection.GetEproConnectionObject(TrialName);
        }

        /// <summary>
        /// This method is used to insert a new link into database.
        /// </summary>
        /// <param name="externalLink">ExternalLink object</param>
        /// <returns>ExternalLink object with link id</returns>
        public ExternalLink AddLink(ExternalLink externalLink)
        {
            DBHelper objDBHelper = new DBHelper(strTrialName,SchemaName.EPRO);
            int lintExecuteResult = 0;
            int lintPID = 0;
            string lstrQuery = string.Empty;
            try
            {
                if (Acceliant.DataHandler.Configuration.DefaultConnection.ToUpper() == strOracle)
                    lstrQuery = "SELECT NVL(MAX(ID),0) + 1 FROM EPRO_EXTERNALLINKS";
                else if (Acceliant.DataHandler.Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    lstrQuery = "SELECT ISNULL(MAX(ID),0) + 1 FROM EPRO_EXTERNALLINKS";
                lintPID = Convert.ToInt32(objDBHelper.ExecuteScalar(lstrQuery));
                lstrQuery = "INSERT INTO EPRO_EXTERNALLINKS (ID,LINKNAME,URL,CREATEDBY,UPDATEDBY, ISDELETED) VALUES(" + lintPID.ToString() + ",'" + externalLink.LinkName + "','" + externalLink.Url + "','" + externalLink.CreatedBy + "','" + externalLink.CreatedBy + "',0)";
                lintExecuteResult = objDBHelper.ExecuteNonQuery(lstrQuery);
                externalLink.ID = lintPID;
            }
            catch
            {
                throw;               
            }
            return externalLink;
        }

        /// <summary>
        /// This method is used to update the existing link.details in database
        /// </summary>
        /// <param name="externalLink">ExternalLink object</param>
        /// <returns>true if success else false.</returns>
        public bool UpdateLink(ExternalLink externalLink)
        {
            DBHelper objDBHelper = new DBHelper(strTrialName, SchemaName.EPRO);
            int lintExecuteResult = 0;
            bool isUpdated = false;
            string lstrQuery = string.Empty;
            try
            {
                lstrQuery = "UPDATE EPRO_EXTERNALLINKS SET LINKNAME = '" + externalLink.LinkName + "', URL = '" + externalLink.Url + "', ";
                if (Acceliant.DataHandler.Configuration.DefaultConnection.ToUpper() == strOracle)
                    lstrQuery = lstrQuery + "UPDATEDDATE = SYSDATE ";
                else if (Acceliant.DataHandler.Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    lstrQuery = lstrQuery + "UPDATEDDATE = GETDATE() ";
                lstrQuery = lstrQuery + ", UPDATEDBY = '" + externalLink.UpdatedBy + "' WHERE ID=" + externalLink.ID.ToString();
                lintExecuteResult = objDBHelper.ExecuteNonQuery(lstrQuery);
                isUpdated = true;
            }
            catch
            {
                throw;
            }
            return isUpdated;
        }

        /// <summary>
        /// This method is used to inactive the active link in database
        /// </summary>
        /// <param name="ID">Link ID</param>
        /// <param name="DeletedBy">The user who are deleting</param>
        /// <returns>true if success else false.</returns>
        public bool DeleteLink(int ID, string DeletedBy)
        {
            DBHelper objDBHelper = new DBHelper(strTrialName, SchemaName.EPRO);
            int lintExecuteResult = 0;
            bool isUpdated = false;
            string lstrQuery = string.Empty;
            try
            {
                lstrQuery = "UPDATE EPRO_EXTERNALLINKS SET ISDELETED = 1, ";
                if (Acceliant.DataHandler.Configuration.DefaultConnection.ToUpper() == strOracle)
                    lstrQuery = lstrQuery + "UPDATEDDATE = SYSDATE ";
                else if (Acceliant.DataHandler.Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    lstrQuery = lstrQuery + "UPDATEDDATE = GETDATE() ";
                lstrQuery = lstrQuery + ", UPDATEDBY = '" + DeletedBy + "' WHERE ID=" + ID.ToString();
                lintExecuteResult = objDBHelper.ExecuteNonQuery(lstrQuery);
                isUpdated = true;
            }
            catch
            {
                throw;
            }
            return isUpdated;
        }

        /// <summary>
        /// This method is used to activate the inactive link in database
        /// </summary>
        /// <param name="ID">Link ID</param>
        /// <param name="ActivatedBy">The user who are activating</param>
        /// <returns>true if success else false.</returns>
        public bool ActivateLink(int ID, string ActivatedBy)
        {
            DBHelper objDBHelper = new DBHelper(strTrialName, SchemaName.EPRO);
            int lintExecuteResult = 0;
            bool isUpdated = false;
            string lstrQuery = string.Empty;
            try
            {
                lstrQuery = "UPDATE EPRO_EXTERNALLINKS SET ISDELETED = 0, ";
                if (Acceliant.DataHandler.Configuration.DefaultConnection.ToUpper() == strOracle)
                    lstrQuery = lstrQuery + "UPDATEDDATE = SYSDATE ";
                else if (Acceliant.DataHandler.Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    lstrQuery = lstrQuery + "UPDATEDDATE = GETDATE() ";
                lstrQuery = lstrQuery + ", UPDATEDBY = '" + ActivatedBy + "' WHERE ID=" + ID.ToString();
                lintExecuteResult = objDBHelper.ExecuteNonQuery(lstrQuery);
                isUpdated = true;
            }
            catch
            {
                throw;
            }
            return isUpdated;
        }

        /// <summary>
        /// This method is used to get the external links from data base based language code
        /// </summary>
        /// <param name="LanguageCode">Language Code</param>
        /// <returns>List Of ExternalLinks</returns>
        public ListOfExternalLinks GetExternalLinks(string LanguageCode)
        {
            DBHelper objDBHelper = new DBHelper(strTrialName, SchemaName.EPRO);
            IDbConnection dconLinks = objDBHelper.GetConnObject();
            IDataReader drdrLinks = null;
            ListOfExternalLinks listOfExternalLinks = new ListOfExternalLinks();
            try
            {
                drdrLinks = objDBHelper.ExecuteDataReader("SELECT LNK.* FROM EPRO_EXTERNALLINKS LNK",dconLinks,CommandType.Text);
                while (drdrLinks.Read())
                {
                    ExternalLink externalLink = null;
                    externalLink = FillLinks(ref drdrLinks);
                    listOfExternalLinks.ExternalLinks.Add(externalLink);
                }
                drdrLinks.Dispose();
                drdrLinks = null;
                dconLinks.Close();
                objDBHelper = null;
            }
            catch
            {
                drdrLinks.Dispose();
                drdrLinks = null;
                dconLinks.Close();
                objDBHelper = null;
                throw;
            }
            return listOfExternalLinks;
        }

        private ExternalLink FillLinks(ref IDataReader drdrLinks)
        {
            ExternalLink externalLink = new ExternalLink();
            try
            {
                if (drdrLinks["ID"] != null && drdrLinks["ID"] != DBNull.Value)
                {
                    externalLink.ID = Convert.ToInt32(drdrLinks["ID"].ToString());
                }

                if (drdrLinks["LINKNAME"] != null && drdrLinks["LINKNAME"] != DBNull.Value)
                {
                    externalLink.LinkName = drdrLinks["LINKNAME"].ToString();
                }

                if (drdrLinks["URL"] != null && drdrLinks["URL"] != DBNull.Value)
                {
                    externalLink.Url = drdrLinks["URL"].ToString();
                }

                if (drdrLinks["ISDELETED"] != null && drdrLinks["ISDELETED"] != DBNull.Value)
                {
                    externalLink.IsDeleted = Convert.ToBoolean(drdrLinks["ISDELETED"]);
                }

                if (drdrLinks["CREATEDBY"] != null && drdrLinks["CREATEDBY"] != DBNull.Value)
                {
                    externalLink.CreatedBy = drdrLinks["CREATEDBY"].ToString();
                }
                if (drdrLinks["UPDATEDBY"] != null && drdrLinks["UPDATEDBY"] != DBNull.Value)
                {
                    externalLink.UpdatedBy = drdrLinks["UPDATEDBY"].ToString();
                }
            }
            catch
            {
                throw;
            }
            return externalLink;
        }
    }
}
