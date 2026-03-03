using System;
using System.Data;
using System.Data.OleDb;
using System.Data.Odbc;
using System.Data.SqlClient;
using System.Collections ;
using Acceliant.LogHandler;
using Acceliant.DataHandler;
namespace Acceliant.Spider
{
	public class DataLayer 
	{
		protected IDbConnection	conn;
		public IDbDataAdapter Adapter; 
		public bool bEditable;
        string strTrialName = string.Empty;
        string strOracle = "ORACLE";
        string strSqlServer = "SQLSERVER";
        public DataLayer()
        {
        }
        public DataLayer(string pstrTrialName)
        {
            strTrialName = pstrTrialName;
        }

        public Hashtable localizedTable = new Hashtable();

		// This executes Select Commands
        public DataSet Select(string sSelectStatement)
		{
            DBHelper objDBHelper = new DBHelper(strTrialName);
			//Add Success with No. Of Rows Selected
			//Add the Result DataTable
			DataSet oDSResult = new DataSet();
			DataSet oTemp = new DataSet();
			sSelectStatement = 	sSelectStatement.Replace("\n"," ").Replace("\r"," ");
			sSelectStatement = sSelectStatement.TrimEnd(';');
            oTemp = objDBHelper.FillDataSet(sSelectStatement);
			DataTable dt = oTemp.Tables[0];
			//Session["mydataadapter"] = Adapter;
			oDSResult.Tables.Add(SuccessDataTable(oTemp.Tables[0].Rows.Count, ""));
			oDSResult.Merge(oTemp.Tables[0]);
			return oDSResult;
		}

		// This executes command other DML & DDL Statements
		public  DataSet Other(string sStatement)
		{
			//Add Success with No. Of Rows Selected
			//Add the Result DataTable
			DataSet oDSResult = new DataSet();
			DataSet oTemp = new DataSet();
            DBHelper objDBHelper = new DBHelper(strTrialName);
            oTemp = objDBHelper.FillDataSet(sStatement);
			if (oTemp.Tables.Count > 0)
			{
				
				if (oTemp.Tables[0].Rows.Count > 0)
				{
					oDSResult.Tables.Add(SuccessDataTable(oTemp.Tables[0].Rows.Count, "Executed Sucessfully"));
					oDSResult.Merge(oTemp.Tables[0]);
					bEditable = false;
				}
				else
				{
                    //oDSResult.Tables.Add(SuccessDataTable(0, "Executed Sucessfully"));
                    oDSResult.Tables.Add(SuccessDataTable(0, GetLocalizedString("Executed Sucessfully")));
                    
				}
			}
			else
			{
				oDSResult.Tables.Add(SuccessDataTable(0, GetLocalizedString("Executed Sucessfully")));
			}
			return oDSResult;
		}

		//This executes delete command
		public  DataSet Delete(string sDeleteStatement)
		{
			//Add Success with No. Of Rows Deleted
			return fnExecuteNonQuery(sDeleteStatement,GetLocalizedString("Rows are Deleted Sucessfully"));
		}

		// This executes insert command
		public  DataSet Insert(string sInsertStatement)
		{
			//Add Success with No. Of Rows Inserted
			return fnExecuteNonQuery(sInsertStatement,GetLocalizedString("Rows are Inserted Sucessfully"));
		}

		//This executes update command
		public  DataSet Update(string sUpdateStatement)
		{
			//Add Success with No. Of Rows Updated
			return fnExecuteNonQuery(sUpdateStatement,GetLocalizedString("Rows are Updated Sucessfully"));
		}

		//This executes all Non Query Statements
		private DataSet fnExecuteNonQuery(string sCommandText,string sSuccessMsg)
		{
            DBHelper objDBHelper = new DBHelper(strTrialName);
			DataSet oDSResult = new DataSet();
			int iRows = 0;
            iRows = objDBHelper.ExecuteNonQuery(sCommandText);
			oDSResult.Tables.Add(SuccessDataTable(iRows, sSuccessMsg));
			return oDSResult;
		}

		// Returns the Type of Action
		public string getAction(string sStatement)
		{
			string sAction = "";
			for(int i=0; i < sStatement.Length; i++)
			{
				if (sStatement[i] == ' ')
				{
					return sAction;
				}
				else
				{
					sAction = sAction + sStatement[i];
				}
			}
			return "";
		}

		//Returns the Type of Query
		protected string getQueryType(string sStatement)
		{
			string sAction = "";
			int iNoOfOccurence = 0;
			for(int i=0; i < sStatement.Length; i++)
			{
				if (sStatement[i] == ' ')
				{
					iNoOfOccurence++;
					if (iNoOfOccurence == 2)
						return sAction;
				}
				else
				{
					if (iNoOfOccurence == 1)
					{
						sAction = sAction + sStatement[i];
					}
				}
			}
			return "";
		}

		//Prepares and Returns the Error DataTable
		public DataTable ErrorDataTable(string sErrorMsg)
		{
			DataTable oDtFailure = new DataTable();
			oDtFailure.Columns.Add(new DataColumn("Success", System.Type.GetType("System.Boolean")));
			oDtFailure.Columns.Add(new DataColumn("SuccessMsg",System.Type.GetType("System.String")));
			DataRow oDrFailure = oDtFailure.NewRow();
			oDrFailure["Success"] = false;
			oDrFailure["SuccessMsg"] = sErrorMsg;
			oDtFailure.Rows.Add(oDrFailure);
			return oDtFailure; 
		}

		//Prepares and Returns the Success DataTable
		public DataTable SuccessDataTable(int iNoOfRows, string sSuccessMsg)
		{
			DataTable oDtSuccess = new DataTable();
			oDtSuccess.Columns.Add(new DataColumn("Success", System.Type.GetType("System.Boolean")));
			oDtSuccess.Columns.Add(new DataColumn("SuccessMsg",System.Type.GetType("System.String")));
			DataRow oDrSuccess = oDtSuccess.NewRow();
			oDrSuccess["Success"] = true;
			oDrSuccess["SuccessMsg"] = GetLocalizedString("The Number of Rows Affected") + " : " + iNoOfRows.ToString() + sSuccessMsg;
			
            oDtSuccess.Rows.Add(oDrSuccess);
			return oDtSuccess; 
		}

		//Returns a DataTable which contains table Objects

		public DataSet getColumnsFromTable(string sTableName)
		{
            DataSet dsReturn = new DataSet();
            if (Configuration.DefaultConnection.ToUpper() == strOracle)
            {
                dsReturn = Select("SELECT A.table_name AS Name, " +
                    " B.column_name AS ColumnName FROM user_tables A INNER JOIN user_tab_columns B " +
                    " ON B.table_name = A.table_name " +
                    " AND A.table_name IN ('" + sTableName.Replace(",", "','") + "')" +
                    " ORDER BY A.table_name");
            }
            else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
            {
                dsReturn = Select("SELECT A.Name , " +
                    " ColumnName = B.Name " +
                    " FROM " +
                    " Sysobjects A, " +
                    " SysColumns B " +
                    " WHERE B.ID= A.ID" +
                    " AND A.Name IN ('" + sTableName.Replace(",", "','") + "')" +
                    " AND A.XTYPE='U' ORDER BY A.Name");
            }
            return dsReturn;
		}

        public DataSet getTableObjects()
		{
            DataSet dsReturn = new DataSet();
            if (Configuration.DefaultConnection.ToUpper() == strOracle)
            {
					dsReturn = Select("SELECT A.table_name AS Name " + 
						" FROM user_tables A WHERE A.Dropped = 'NO' ORDER BY A.table_name"); // Do not Display Dropped tables - for oracle10g version
            }
            else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
            {
					dsReturn = Select("SELECT Name  " +
						" FROM Sysobjects " + 
						" WHERE " +
						" XTYPE='U' ORDER BY Name");
            }
            return dsReturn;
		}

		
		//Audlin for Executing scalar Queries
		public string fnExecuteScalar(string sCommandText)
		{
            DBHelper objDBHelper = new DBHelper(strTrialName);
			string retVal = "";
            object obj = objDBHelper.ExecuteScalar(sCommandText);
			if (obj == null)
				retVal = "";
			else
				retVal = obj.ToString();
			return retVal;
		}

        public string GetLocalizedString(string tobeLocalized)
        {
            string result = "";
            foreach (string strText in localizedTable.Keys)
            {
                if (strText == tobeLocalized)
                {
                    result = localizedTable[strText].ToString();
                }
            }
            return result;
        }
	}
}
