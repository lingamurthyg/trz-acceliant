using System;
using System.Xml;
using System.Data;

namespace Acceliant.Spider
{
	/// <summary>
	/// Summary description for RolesComp.
	/// </summary>
	public sealed class RolesComp
	{
		
		public static DataTable getAllRoles(string sFilePath)
		{
			XmlDocument oXMLDoc = new XmlDocument();
			oXMLDoc.Load(sFilePath);
			DataTable oTable = new DataTable();
			oTable.Columns.Add(new DataColumn("RoleName"));
			oTable.Columns.Add(new DataColumn("Identity"));
			XmlNodeList oNL = oXMLDoc.SelectNodes("//Role");
			string sIdentity;
			string sRoleName;
			DataRow oDr;
			foreach(XmlNode oXMLNode in oNL)
			{
				oDr = oTable.NewRow();
				sRoleName = oXMLNode.Attributes["Name"].Value.ToString();
				sIdentity = oXMLNode.Attributes["identity"].Value.ToString();
				oDr["RoleName"] = sRoleName;
				oDr["Identity"] = sIdentity;
				oTable.Rows.Add(oDr);
			}
			return oTable;
		}
		public static bool HasAccessGraphically(string sIdentity, string sAction, string sFilePath)
		{	
			XmlDocument oXMLDoc = new XmlDocument();
			oXMLDoc.Load("Roles.xml");
			XmlNode oNode = oXMLDoc.SelectSingleNode("/Role[identity='" + sIdentity + "']");
			if (oNode.Attributes[sAction].ToString() == "1")
				return true;
			return false;
			
		}
		public static bool HasAccessManually(string sIdentity, string sStartWith, string sFilePath)
		{
			XmlDocument oXMLDoc = new XmlDocument();
			oXMLDoc.Load(sFilePath);
			XmlNode oNode = oXMLDoc.SelectSingleNode("//Role[@identity='" + sIdentity + "']");
			foreach(XmlNode oChildNode in oNode.ChildNodes)
			{
				if (oChildNode.InnerText.ToUpper() == sStartWith.ToUpper())
				{
					return true;
				}
			}
			return false;
		}
	}
}
