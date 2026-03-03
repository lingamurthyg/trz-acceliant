//////////////////////////////////////////////////////////////////////////////////
//                     COPYRIGHT 2010 TRIANZ HOLDINGS PVT LTD
//	   	    	             ALL RIGHTS RESERVED.                       
//
//////////////////////////////////////////////////////////////////////////////////
//   FILE NAME		    : LookUpDataRepository.cs
//   CLASS NAME(S)	    : LookUpDataRepository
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
using System.Data;
using System.Configuration;
using Acceliant.Domain.Epro.Entities;
using Acceliant.infrastructure.data.epro;
using Acceliant.DataHandler;
namespace Acceliant.infrastructure.data.epro
{
    /// <summary>
    /// This class is used to fetch the menu items.
    /// </summary>
    public class LookUpDataRepository
    {
        /// <summary>
        /// This class is used to fetch the menu items based on user type.
        /// </summary>
        /// <param name="LanguageId">Language Id</param>
        /// <param name="UserType">User Type</param>
        /// <param name="TrialName">Trial Name</param>
        /// <returns></returns>
        public List<MenuItem> GetMenuItems(string UserType, string pstrTrialName)
        {
            string lstrQuery = string.Empty;
            List<MenuItem> menuItems = new List<MenuItem>();
            DBHelper objDBHelper = new DBHelper(pstrTrialName, SchemaName.EPRO);
            IDbConnection dconLinks = objDBHelper.GetConnObject();
            IDataReader drdrLinks = null;
            try
            {
                if(UserType == string.Empty || UserType==null)
                {
                    lstrQuery = "SELECT EPRO_MENUITEMS.ITEMID, EPRO_MENUITEMS.ITEMNAME AS TEXT, EPRO_MENUITEMS.ITEMURL, EPRO_MENUITEMS.PARENTITEMID, EPRO_MENUITEMS.ORDINAL, ";
                    lstrQuery = lstrQuery + "EPRO_MENUITEMS.ISPUBLICITEM, EPRO_MENUITEMS.ISONMOBILE from EPRO_MENUITEMS WHERE EPRO_MENUITEMS.ISPUBLICITEM = 1 ";
                    lstrQuery = lstrQuery + " ORDER BY EPRO_MENUITEMS.PARENTITEMID DESC";
                }
                else if(UserType == "PATIENT")
                {
                    lstrQuery = "SELECT EPRO_MENUITEMS.ITEMID, EPRO_MENUITEMS.ITEMNAME AS TEXT, EPRO_MENUITEMS.ITEMURL, EPRO_MENUITEMS.PARENTITEMID, EPRO_MENUITEMS.ORDINAL, ";
                    lstrQuery = lstrQuery + "EPRO_MENUITEMS.ISPUBLICITEM, EPRO_MENUITEMS.ISONMOBILE from EPRO_MENUITEMS WHERE EPRO_MENUITEMS.ITEMFORUSER in (0,1) ";
                    lstrQuery = lstrQuery + " ORDER BY EPRO_MENUITEMS.PARENTITEMID DESC";
                }
                else if(UserType == "ADMIN")
                {
                    lstrQuery = "SELECT EPRO_MENUITEMS.ITEMID, EPRO_MENUITEMS.ITEMNAME AS TEXT, EPRO_MENUITEMS.ITEMURL, EPRO_MENUITEMS.PARENTITEMID, EPRO_MENUITEMS.ORDINAL, ";
                    lstrQuery = lstrQuery + "EPRO_MENUITEMS.ISPUBLICITEM, EPRO_MENUITEMS.ISONMOBILE from EPRO_MENUITEMS WHERE EPRO_MENUITEMS.ITEMFORUSER in (0,2) ";
                    lstrQuery = lstrQuery + " ORDER BY EPRO_MENUITEMS.PARENTITEMID DESC";
                }

                drdrLinks = objDBHelper.ExecuteDataReader(lstrQuery, dconLinks, CommandType.Text);

                while (drdrLinks.Read())
                {
                    MenuItem menuItem = new MenuItem();

                    menuItem.ItemId = Convert.ToInt16(drdrLinks["ITEMID"]);
                    if (drdrLinks["Text"] != DBNull.Value)
                    {
                        menuItem.Text = Convert.ToString(drdrLinks["Text"]);
                    }
                    if (drdrLinks["ITEMURL"] != DBNull.Value)
                    {
                        menuItem.ItemUrl = Convert.ToString(drdrLinks["ITEMURL"]);
                    }
                    if (drdrLinks["ParentItemID"] != DBNull.Value)
                    {
                        menuItem.ParentItemId = Convert.ToInt16(drdrLinks["ParentItemID"]);
                    }
                    if (drdrLinks["ORDINAL"] != DBNull.Value)
                    {
                        menuItem.Ordinal = Convert.ToInt16(drdrLinks["ORDINAL"]);
                    }
                    if (drdrLinks["IsPublicItem"].ToString() == "1")
                    {
                        menuItem.IsPublic = true;
                    }
                    if (drdrLinks["IsOnMobile"].ToString() == "1")
                    {
                        menuItem.IsOnMobile = true;
                    }

                    menuItems.Add(menuItem);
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
            return menuItems;
        }
    }
}
