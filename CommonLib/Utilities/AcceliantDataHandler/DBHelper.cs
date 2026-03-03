/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : TRZ058
Module Name : Acceliant DataAccessLayer
File Name : DBHelper.cs
Type : DBLayer Object
Description : This class helps to communicate business layer with Database.
Author : Trianz
Copyright : Trianz
Current Version : 1.0
Created on : 11-Jul-2012
Last Modified on : 
--------------------------------------------------------------------------------------------------------------------------------
Version     Date            Author          Change Description
1.0         11-Jul-2012     Trianz          Initial version     
-------------------------------------------------------------------------------------------------------------------------------
 */
using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using System.Data;
using Acceliant.LogHandler;
using System.IO;
namespace Acceliant.DataHandler
{
    /// <summary>
    /// DBHelper class enables to execute Sql Objects for the pConnection pParameters specified into web.config or App.config file.
    /// </summary>
    public class DBHelper
    {
        #region "Private Variables"
        private ConnectionManager objConnectionManager = null;
        private CommandBuilder objCommandBuilder = null;
        private DataAdapterManager objDBAdapterManager = null;
        private IDbConnection objConnection = null;
        private string strProviderName = string.Empty;
        private AssemblyProvider objAssemblyProvider = null;
        private string strSchemaName = string.Empty;
        private string strTrialName = string.Empty;
        private string strConnectionName = string.Empty;
        #endregion

        #region "Constructor Methods"

        /// <summary>
        /// This Constructor creates instance of the class for defaultConnection 
        /// </summary>
        public DBHelper(string pstrTrialName)
        {
            strTrialName = pstrTrialName;
            strSchemaName = "CTTRIAL";
            objConnectionManager = new ConnectionManager(pstrTrialName,strSchemaName);
            objCommandBuilder = new CommandBuilder();
            objDBAdapterManager = new DataAdapterManager();
            //objConnection = objConnectionManager.GetConnection();
            //strProviderName = objConnectionManager.ProviderName;
            //objAssemblyProvider = new AssemblyProvider(strProviderName);
            strConnectionName = Configuration.DefaultConnection;
        }

        /// <summary>
        /// Establishes pConnection with CTADMIN
        /// </summary>
        public DBHelper()
        {
            try
            {
                strSchemaName = "CTADMIN";
                objConnectionManager = new ConnectionManager("NA",strSchemaName);
                objCommandBuilder = new CommandBuilder();
                objDBAdapterManager = new DataAdapterManager();
            }
            catch (Exception objEx)
            {
                AccLogHandler.LogException("CTADMIN",objEx);
            }
        }

        public DBHelper(string pstrTrialName, SchemaName pSchName)
        {
            try
            {
                strTrialName = pstrTrialName;
                if (pSchName == SchemaName.ADMIN)
                    strSchemaName = "CTADMIN";
                else if (pSchName == SchemaName.TRIAL)
                    strSchemaName = "CTTRIAL";
                else if (pSchName == SchemaName.EPRO)
                    strSchemaName = "CTEPRO";
                else if (pSchName == SchemaName.LOG)
                    strSchemaName = "CTLOG";
                objConnectionManager = new ConnectionManager(strTrialName, strSchemaName);
                objCommandBuilder = new CommandBuilder();
                objDBAdapterManager = new DataAdapterManager();
                strConnectionName = Configuration.DefaultConnection;
            }
            catch (Exception objEx)
            {
                AccLogHandler.LogException(pstrTrialName,objEx);
            }
        }
        #endregion
  
        #region "Transaction Methods"        

        /// <summary>
        /// Gets the database pITransaction
        /// After successful execution of pCommand call CommitTransaction(pITransaction)
        /// In case of failure call RollbackTransaction(pITransaction)
        /// </summary>
        public IDbTransaction BeginTransaction()
        {
            try
            {
                return GetConnObject().BeginTransaction();
            }
            catch (Exception objEx)
            {
                throw objEx;
            }
        }


        /// <summary>
        /// Commits changes to the database
        /// </summary>
        /// <param name="pITransaction">Database Transcation to be committed</param>
        public void CommitTransaction(IDbTransaction pITransaction)
        {
            try
            {
                pITransaction.Commit();
            }
            catch (Exception objEx)
            {
                throw objEx;
            }           
        }


        /// <summary>
        /// Rollback changes to the database
        /// </summary>
        /// <param name="pITransaction">Database Transaction to be rolled back</param>
        public void RollbackTransaction(IDbTransaction pITransaction)
        {
            try
            {
                pITransaction.Rollback();
            }
            catch (Exception objEx)
            {
                throw objEx;
            }           
        }


        /// <summary>
        /// Gets Connection String
        /// </summary>
        public string ConnectionString
        {
            get
            {
                return objConnectionManager.ConnectionString;
            }
        }

        public string Database
        {
            get
            {
                IDbConnection pConnection = objAssemblyProvider.Factory.CreateConnection();
                pConnection.ConnectionString = ConnectionString;
                return pConnection.Database;
            }
        }


        /// <summary>
        /// Gets Provider Name
        /// </summary>
        public string Provider
        {
            get
            {
                return strProviderName;
            }
        }



        #endregion

       #region "Connection"
        /* /// <summary>
        /// 
        /// </summary>
        private void OpenConnection()
        {
            try
            {
                if (objConnectionManager != null)
                    return;
                objConnectionManager = new ConnectionManager(strTrialName,strSchemaName);
                objConnection = objConnectionManager.GetConnection();
            }
            catch( Exception objEx)
            {
                AccLogHandler.LogException(strTrialName,objEx);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        private void CloseConnection()
        {
            try
            {
                if (objConnectionManager != null)
                    objConnectionManager.GetConnection().Close();
            }
            catch { }
        }*/
        #endregion

        #region "Execute Scalar"
        /// <summary>
        /// Executes the Sql Command or Stored Procedure and returns result.
        /// </summary>
        /// <param name="pstrCommandText">Sql Command or Stored Procedure name</param>
        /// <param name="pCommandType">Type of pCommand (i.e. Sql Command/ Stored Procedure name/ Table Direct)</param>
        /// <returns>A single value. (First row's first cell value, if more than one row and column is returned.)</returns>
        public object ExecuteScalar(string pstrCommandText, CommandType pCommandType)
        {    
            try
            {
                
                object objResult = ExecuteScalar(pstrCommandText, (IDbTransaction)null, pCommandType);  
                
                return objResult;
            }
            catch (Exception objEx)
            {
                
                throw objEx;
            }
        }

        /// <summary>
        /// Executes the Sql Command or Stored Procedure and returns result.
        /// </summary>
        /// <param name="pstrCommandText">Sql Command or Stored Procedure name</param>
        /// <param name="pITransaction">Current Database Transaction (Use Helper.Transaction to get pITransaction)</param>
        /// <param name="pCommandType">Text or Stored Procedure</param>
        /// <returns>A single value. (First row's first cell value, if more than one row and column is returned.)</returns>
        public object ExecuteScalar(string pstrCommandText, IDbTransaction pITransaction, CommandType pCommandType)
        {
            try
            {
                
                object objResult = ExecuteScalar(pstrCommandText, new DBParameterCollection(), pITransaction, pCommandType);
                
                return objResult;
            }
            catch (Exception objEx)
            {
                
                throw objEx;
            }
        }

        /// <summary>
        /// Executes the Sql Command or Stored Procedure and returns result.
        /// </summary>
        /// <param name="pstrCommandText">Sql Command or Stored Procedure name</param>
        /// <param name="pParamCollection">Parameter collection to be associated</param>
        /// <param name="pCommandType">Type of pCommand (i.e. Sql Command/ Stored Procedure name/ Table Direct)</param>
        /// <returns>A single value. (First row's first cell value, if more than one row and column is returned.)</returns>
        public object ExecuteScalar(string pstrCommandText, DBParameterCollection pParamCollection, CommandType pCommandType)
        {
            try
            {
                
                object objResult = ExecuteScalar(pstrCommandText, pParamCollection, (IDbTransaction)null, pCommandType);
                
                return objResult;
            }
            catch (Exception objEx)
            {
                
                throw objEx;
            }

        }      


        /// <summary>
        /// Executes the Sql Command or Stored Procedure and returns result.
        /// </summary>
        /// <param name="pstrCommandText">Sql Command or Stored Procedure name</param>
        /// <param name="pParamCollection">Database pParameter Collection</param>
        /// <param name="pITransaction">Current Database Transaction (Use Helper.Transaction to get pITransaction)</param>
        /// <param name="pCommandType">Text or Stored Procedure</param>
        /// <returns>A single value. (First row's first cell value, if more than one row and column is returned.)</returns>
        public object ExecuteScalar(string pstrCommandText, DBParameterCollection pParamCollection, IDbTransaction pITransaction, CommandType pCommandType)
        {
            if (strConnectionName == "SQLSERVER")
            {
                //if (!pstrCommandText.Contains("N'"))
                if (!pstrCommandText.Contains("'N'") || pstrCommandText.Contains("N'"))
                    pstrCommandText = IsMatch(pstrCommandText, '\'', '\'');
            }
            object objScalar = null;
            IDbConnection pConnection = pITransaction != null ? pITransaction.Connection : objConnectionManager.GetConnection();
            IDbCommand pCommand = objCommandBuilder.GetCommand(pstrCommandText, pConnection, pParamCollection, pCommandType);            
            pCommand.Transaction = pITransaction;
            try
            {
                objScalar = pCommand.ExecuteScalar();
            }
            catch (Exception ex)
            {
                AccLogHandler.LogMessage(strTrialName + " : " + pstrCommandText, ex.ToString());
                throw ex;
            }
            finally
            {
                if (pITransaction == null)
                {
                    if (pConnection != null)
                    {
                        pConnection.Close();
                        pConnection.Dispose();
                    }
                }

                if (pCommand != null)
                    pCommand.Dispose();
            }
            return objScalar;
        }

        /*
         --------------------------------------------------------------------------------------------------------------------------------
         Function Name :ExecuteScalar
         Description :Executes the Sql Command and returns result.
         Author :Trianz
         Arguments :CommandText
         Returns :A single value. (First row's first cell value, if more than one row and column is returned.)
         --------------------------------------------------------------------------------------------------------------------------------
        */
        public object ExecuteScalar(string strCommandText)
        {
            try
            {
                
                object objResult = ExecuteScalar(strCommandText, (IDbTransaction)null);
                
                return objResult;
            }
            catch (Exception objEx)
            {
                
                throw objEx;
            }

        }

        /// <summary>
        /// Executes the Sql Command and returns result.
        /// </summary>
        /// <param name="pstrCommandText">Sql Command </param>
        /// <param name="pITransaction">Current Database Transaction (Use Helper.Transaction to get pITransaction)</param>
        /// <returns>A single value. (First row's first cell value, if more than one row and column is returned.)</returns>
        public object ExecuteScalar(string pstrCommandText, IDbTransaction pITransaction)
        {
            try
            {
                
                object objResult =  ExecuteScalar(pstrCommandText, pITransaction, CommandType.Text);
                
                return objResult;
            }
            catch (Exception objEx)
            {
                
                throw objEx;
            }

        }

        /// <summary>
        /// Executes the Sql Command and returns result.
        /// </summary>
        /// <param name="pstrCommandText">Sql Command</param>
        /// <param name="pParamCollection">Parameter collection to be associated.</param>
        /// <returns>A single value. (First row's first cell value, if more than one row and column is returned.)</returns>
        public object ExecuteScalar(string pstrCommandText, DBParameterCollection pParamCollection)
        {
            try
            {
                
                object objResult = ExecuteScalar(pstrCommandText, pParamCollection, null);
                
                return objResult;
            }
            catch (Exception objEx)
            {
                
                throw objEx;
            }

        }

        /// <summary>
        ///  Executes the Sql Command and returns result.
        /// </summary>
        /// <param name="pstrCommandText">Sql Command</param>
        /// <param name="pParamCollection">Database  Parameter Collection</param>
        /// <param name="pITransaction">Database Transacion (Use DBHelper.Transaction property.)</param>
        /// <returns></returns>
        public object ExecuteScalar(string pstrCommandText, DBParameterCollection pParamCollection, IDbTransaction pITransaction)
        {
            try
            {
                
                object objResult = ExecuteScalar(pstrCommandText, pParamCollection, pITransaction, CommandType.Text);
                
                return objResult;
            }
            catch (Exception objEx)
            {
                
                throw objEx;
            }

        }
        #endregion ExecuteScalar

        #region ExecuteNonQuery

        /// <summary>
        /// Executes Sql Command or Stored procedure and returns number of rows affected.
        /// </summary>
        /// <param name="pstrCommandText">Sql Command or Stored Procedure name</param>
        /// <param name="pCommandType">Type of pCommand (i.e. Sql Command/ Stored Procedure name/ Table Direct)</param>
        /// <returns>Number of rows affected.</returns>
        public int ExecuteNonQuery(string pstrCommandText, CommandType pCommandType)
        {
            try
            {
                int result = ExecuteNonQuery(pstrCommandText, (IDbTransaction)null, pCommandType);
                
                return result;
            }
            catch (Exception objEx)
            {
                throw objEx;
            }

        }


        /// <summary>
        /// Executes Sql Command or Stored procedure and returns number of rows affected.
        /// </summary>
        /// <param name="pstrCommandText">Sql Command or Stored Procedure name</param>
        /// <param name="pITransaction">Current Database Transaction (Use Helper.Transaction to get pITransaction)</param>
        /// <param name="pCommandType">Type of pCommand (i.e. Sql Command/ Stored Procedure name/ Table Direct)</param>
        /// <returns>Number of rows affected.</returns>
        public int ExecuteNonQuery(string pstrCommandText, IDbTransaction pITransaction, CommandType pCommandType)
        {
            try
            {
                int result = ExecuteNonQuery(pstrCommandText, new DBParameterCollection(), pITransaction, pCommandType);
                
                return result;
            }
            catch (Exception objEx)
            {
                throw objEx;
            }

        }

        /// <summary>
        /// Executes Sql Command or Stored procedure and returns number of rows effected.
        /// </summary>
        /// <param name="pstrCommandText">Sql Command or Stored Procedure name</param>
        /// <param name="pParamCollection">Parameter collection to be associated with the pCommand</param>
        /// <param name="pCommandType">Type of pCommand (i.e. Sql Command/ Stored Procedure name/ Table Direct)</param>
        /// <returns>Number of rows effected.</returns>
        public int ExecuteNonQuery(string pstrCommandText, DBParameterCollection pParamCollection, CommandType pCommandType)
        {
            try
            {

                int result = ExecuteNonQuery(pstrCommandText, pParamCollection, (IDbTransaction)null, pCommandType);
                
                return result;
            }
            catch (Exception objEx)
            {
                throw objEx;
            }

        }

        /// <summary>
        /// Executes Sql Command or Stored procedure and returns number of rows affected.
        /// </summary>
        /// <param name="pstrCommandText">Sql Command or Stored Procedure Name</param>
        /// <param name="pParamCollection">Parameter Collection to be associated with the comman</param>
        /// <param name="pITransaction">Current Database Transaction (Use Helper.Transaction to get pITransaction)</param>
        /// <param name="pCommandType">Type of pCommand (i.e. Sql Command/ Stored Procedure name/ Table Direct)</param>
        /// <returns>Number of rows affected.</returns>
        public int ExecuteNonQuery(string pstrCommandText, DBParameterCollection pParamCollection, IDbTransaction pITransaction, CommandType pCommandType)
        {
            int rowsAffected = 0;
            if (strConnectionName == "SQLSERVER")
            {
                //if (!pstrCommandText.Contains("N'"))
                if (!pstrCommandText.Contains("'N'") || pstrCommandText.Contains("N'"))
                    pstrCommandText = IsMatch(pstrCommandText, '\'', '\'');
            }
            IDbConnection pConnection = pITransaction != null ? pITransaction.Connection :  objConnectionManager.GetConnection();
            IDbCommand pCommand = objCommandBuilder.GetCommand(pstrCommandText, pConnection, pParamCollection, pCommandType);
            pCommand.Transaction = pITransaction;

            try
            {
                rowsAffected = pCommand.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                AccLogHandler.LogMessage(strTrialName + " : " + pstrCommandText, ex.ToString());
                throw ex;
            }
            finally
            {
                if (pITransaction == null)
                {
                    if (pConnection != null)
                    {
                        pConnection.Close();
                        pConnection.Dispose();
                    }
                }
                if (pCommand != null)
                    pCommand.Dispose();
            }
            return rowsAffected;
        }

        /// <summary>
        /// Executes Sql Command and returns number of rows effected.
        /// </summary>
        /// <param name="pstrCommandText">Sql Command</param>
        /// <returns>Number of rows effected.</returns>
        public int ExecuteNonQuery(string pstrCommandText)
        {
            try
            {
                int result = ExecuteNonQuery(pstrCommandText, (IDbTransaction)null);
                
                return result;
            }
            catch (Exception objEx)
            {
                throw objEx;
            }
        }


        /// <summary>
        /// Executes Sql Command and returns number of rows affected.
        /// </summary>
        /// <param name="pstrCommandText">Sql Command</param>
        /// <param name="pITransaction">Current Database Transaction (Use Helper.Transaction to get pITransaction)</param>
        /// <returns>Number of rows affected.</returns>
        public int ExecuteNonQuery(string pstrCommandText, IDbTransaction pITransaction)
        {
            try
            {
                
                int result = ExecuteNonQuery(pstrCommandText, pITransaction, CommandType.Text);
                
                return result;
            }
            catch (Exception objEx)
            {
                throw objEx;
            }
        }

        /// <summary>
        /// Executes Sql Command and returns number of rows effected.
        /// </summary>
        /// <param name="pstrCommandText">Sql Command</param>
        /// <param name="pParamCollection">Parameter Collection to be associated with the pCommand</param>
        /// <returns>Number of rows effected.</returns>
        public int ExecuteNonQuery(string pstrCommandText, DBParameterCollection pParamCollection)
        {
            try
            {
                int result = ExecuteNonQuery(pstrCommandText, pParamCollection, (IDbTransaction)null);
                
                return result;
            }
            catch (Exception objEx)
            {
                throw objEx;
            }
        }


        /// <summary>
        /// Executes Sql Command and returns number of rows affected.
        /// </summary>
        /// <param name="pstrCommandText">Sql Command</param>
        /// <param name="pParamCollection">Parameter Collection to be associated with the pCommand</param>
        /// <param name="pITransaction">Current Database Transaction (Use Helper.Transaction to get pITransaction)</param>
        /// <returns>Number of rows affected.</returns>
        public int ExecuteNonQuery(string pstrCommandText, DBParameterCollection pParamCollection, IDbTransaction pITransaction)
        {
            try
            {
                
                int result = ExecuteNonQuery(pstrCommandText, pParamCollection, pITransaction, CommandType.Text);
                
                return result;
            }
            catch (Exception objEx)
            {
                throw objEx;
            }
        }
        #endregion

        #region GetDataSet   

        /// <summary>
        /// Executes the Sql Command or Stored Procedure and return resultset in the form of DataSet.
        /// </summary>
        /// <param name="pstrCommandText">Sql Command or Stored Procedure name</param>
        /// <param name="pParamCollection">Parameter collection to be associated with the pCommand</param>
        /// <param name="pCommandType">Type of pCommand (i.e. Sql Command/ Stored Procedure name/ Table Direct)</param>
        /// <returns>Result in the form of DataSet</returns>
        public DataSet FillDataSet(string pstrCommandText, DBParameterCollection pParamCollection, CommandType pCommandType)
        {
            if (strConnectionName == "SQLSERVER")
            {
                if (!pstrCommandText.Contains("'N'") || pstrCommandText.Contains("N'"))
                    pstrCommandText = IsMatch(pstrCommandText, '\'', '\'');
            }
            DataSet dataSet = new DataSet();
            IDbConnection pConnection =  objConnectionManager.GetConnection();
            IDataAdapter adapter = objDBAdapterManager.GetDataAdapter(pstrCommandText, pConnection, pParamCollection, pCommandType);
           
            try
            {
                adapter.Fill(dataSet);
            }
            catch (Exception ex)
            {
                AccLogHandler.LogMessage(strTrialName + " : " + pstrCommandText, ex.ToString());
                throw ex;
            }
            finally
            {              
                if (pConnection != null)
                {
                    pConnection.Close();
                    pConnection.Dispose();
                }
              
            }
            return dataSet;
        }

        /// <summary>
        /// Executes the Sql Command or Stored Procedure and return resultset in the form of DataSet.
        /// </summary>
        /// <param name="pstrCommandText">Sql Command or Stored Procedure name</param>
        /// <param name="pCommandType">Type of pCommand (i.e. Sql Command/ Stored Procedure name/ Table Direct)</param>
        /// <returns>Result in the form of DataSet</returns>
        public DataSet FillDataSet(string pstrCommandText, CommandType pCommandType)
        {
            try
            {
                
                DataSet dsResult = FillDataSet(pstrCommandText, new DBParameterCollection(), pCommandType);
                
                return dsResult;
            }
            catch (Exception objEx)
            {
                throw objEx;
            }
        }

      
        /// <summary>
        /// Executes the Sql Command and return resultset in the form of DataSet.
        /// </summary>
        /// <param name="pstrCommandText">Sql Command </param>
        /// <returns>Result in the form of DataSet</returns>
        public DataSet FillDataSet(string pstrCommandText)
        {
            try
            {
                
                DataSet dsResult = FillDataSet(pstrCommandText, new DBParameterCollection(), CommandType.Text);
                
                return dsResult;
            }
            catch (Exception objEx)
            {
                throw objEx;
            }
        }
     
        /// <summary>
        /// Executes the Sql Command and return resultset in the form of DataSet.
        /// </summary>
        /// <param name="pstrCommandText">Sql Command </param>
        /// <param name="pParamCollection">Parameter collection to be associated with the pCommand</param>
        /// <returns>Result in the form of DataSet</returns>
        public DataSet FillDataSet(string pstrCommandText, DBParameterCollection pParamCollection)
        {
            try
            {
                
                DataSet dsResult = FillDataSet(pstrCommandText, pParamCollection, CommandType.Text);
                
                return dsResult;
            }
            catch (Exception objEx)
            {
                throw objEx;
            }
        }
        #endregion

        #region "FillDataTable"
        /// <summary>
        /// Executes the Sql Command or Stored Procedure and return resultset in the form of DataTable.
        /// </summary>
        /// <param name="pstrCommandText">Sql Command or Stored Procedure name</param>
        /// <param name="pstrTableName">Table name</param>
        /// <param name="pParamCollection">Parameter collection to be associated with the Command or Stored Procedure.</param>
        /// <param name="pCommandType">Type of pCommand (i.e. Sql Command/ Stored Procedure name/ Table Direct)</param>
        /// <returns>Result in the form of DataTable</returns>
        public DataTable FillDataTable(string pstrCommandText, string pstrTableName, DBParameterCollection pParamCollection, CommandType pCommandType)
        {
            if (strConnectionName == "SQLSERVER")
            {
                //if (!pstrCommandText.Contains("N'"))
                if (!pstrCommandText.Contains("'N'") || pstrCommandText.Contains("N'"))
                    pstrCommandText = IsMatch(pstrCommandText, '\'', '\'');
            }
            DataTable dtReturn = new DataTable();
            IDbConnection pConnection = null;
            try
            {
                pConnection = objConnectionManager.GetConnection();
                dtReturn = objDBAdapterManager.GetDataTable(pstrCommandText, pParamCollection, pConnection, pstrTableName, pCommandType);
            }
            catch (Exception ex)
            {
                AccLogHandler.LogMessage(strTrialName + " : " + pstrCommandText, ex.ToString());
                throw ex;
            }
            finally
            {
                if (pConnection != null)
                {
                    pConnection.Close();
                    pConnection.Dispose();
                }

            }
            return dtReturn;
        }

        /// <summary>
        /// Executes the Sql Command or Stored Procedure and return resultset in the form of DataTable.
        /// </summary>
        /// <param name="pstrCommandText">Sql Command8 or Stored Procedure name</param>
        /// <param name="pParamCollection">Parameter collection to be associated with the Command or Stored Procedure.</param>
        /// <param name="pCommandType">Type of pCommand (i.e. Sql Command/ Stored Procedure name/ Table Direct)</param>
        /// <returns>Result in the form of DataTable</returns>
        public DataTable FillDataTable(string pstrCommandText, DBParameterCollection pParamCollection, CommandType pCommandType)
        {
            try
            {
                
                DataTable dtResult = FillDataTable(pstrCommandText, string.Empty, pParamCollection, pCommandType);
                
                return dtResult;
            }
            catch (Exception objEx)
            {
                throw objEx;
            }

        }

        /// <summary>
        /// Executes the Sql Command and return resultset in the form of DataTable.
        /// </summary>
        /// <param name="pstrCommandText">Sql Command</param>
        /// <param name="pstrTableName">Table name</param>
        /// <param name="pParamCollection">Parameter collection to be associated with the Command.</param>
        /// <returns>Result in the form of DataTable</returns>
        public DataTable FillDataTable(string pstrCommandText, string pstrTableName, DBParameterCollection pParamCollection)
        {
            try
            {
                
                DataTable dtResult = FillDataTable(pstrCommandText, pstrTableName, pParamCollection, CommandType.Text);
                
                return dtResult;
            }
            catch (Exception objEx)
            {
                throw objEx;
            }

        }

        /// <summary>
        /// Executes the Sql Command and return resultset in the form of DataTable.
        /// </summary>
        /// <param name="pstrCommandText">Sql Command</param>
        /// <param name="pParamCollection">Parameter collection to be associated with the Command.</param>
        /// <returns>Result in the form of DataTable</returns>
        public DataTable FillDataTable(string pstrCommandText, DBParameterCollection pParamCollection)
        {
            try
            {
                
                DataTable dtResult = FillDataTable(pstrCommandText, string.Empty, pParamCollection, CommandType.Text);
                
                return dtResult;
            }
            catch (Exception objEx)
            {
                throw objEx;
            }

        }


        /// <summary>
        /// Executes the Sql Command or Stored Procedure and return resultset in the form of DataTable.
        /// </summary>
        /// <param name="pstrCommandText">Sql Command or Stored Procedure Name</param>        
        /// <param name="pstrTableName">Table name</param>
        /// <param name="pCommandType">Type of pCommand (i.e. Sql Command/ Stored Procedure name/ Table Direct)</param>
        /// <returns>Result in the form of DataTable</returns>
        public DataTable FillDataTable(string pstrCommandText, string pstrTableName, CommandType pCommandType)
        {
            try
            {
                
                DataTable dtResult = FillDataTable(pstrCommandText, pstrTableName, new DBParameterCollection(), pCommandType);
                
                return dtResult;
            }
            catch (Exception objEx)
            {
                throw objEx;
            }

        }

        /// <summary>
        /// Executes the Sql Command or Stored Procedure and return resultset in the form of DataTable.
        /// </summary>
        /// <param name="pstrCommandText">Sql Command or Stored Procedure Name</param>        
        /// <param name="pCommandType">Type of pCommand (i.e. Sql Command/ Stored Procedure name/ Table Direct)</param>
        /// <returns>Result in the form of DataTable</returns>
        public DataTable FillDataTable(string pstrCommandText, CommandType pCommandType)
        {
            try
            {
                
                DataTable dtResult = FillDataTable(pstrCommandText, string.Empty, pCommandType);
                
                return dtResult;
            }
            catch (Exception objEx)
            {
                throw objEx;
            }
        }

        /// <summary>
        /// Executes the Sql Command and return resultset in the form of DataTable.
        /// </summary>
        /// <param name="pstrCommandText">Sql Command</param>        
        /// <param name="pstrTableName">Table name</param>
        /// <returns>Result in the form of DataTable</returns>
        public DataTable FillDataTable(string strCommandText, string strTableName)
        {
            try
            {
                
                DataTable dtResult = FillDataTable(strCommandText, strTableName, CommandType.Text);
                
                return dtResult;
            }
            catch (Exception objEx)
            {
                throw objEx;
            }
        }

        /// <summary>
        /// Executes the Sql Command and return resultset in the form of DataTable.
        /// </summary>
        /// <param name="pstrCommandText">Sql Command</param>   
        /// <returns>Result in the form of DataTable</returns>
        public DataTable FillDataTable(string pstrCommandText)
        {
            try
            {
                
                DataTable dtResult = FillDataTable(pstrCommandText, string.Empty, CommandType.Text);
                
                return dtResult;
            }
            catch (Exception objEx)
            {
                
                throw objEx;
            }

        }
        #endregion

        #region "ExecuteReader"
        /// <summary>
        /// Executes the Sql Command or Stored Procedure and returns the DataReader.
        /// </summary>
        /// <param name="pstrCommandText">Sql Command or Stored Procedure Name</param>        
        /// <param name="con">Database Connection object (DBHelper.GetConnObject() may be used)</param>
        /// <param name="pCommandType">Type of pCommand (i.e. Sql Command/ Stored Procedure name/ Table Direct)</param>
        /// <returns>DataReader</returns>
        public IDataReader ExecuteDataReader(string pstrCommandText, IDbConnection pConnection, CommandType pCommandType)
        {
            try
            {
                return ExecuteDataReader(pstrCommandText, pConnection, new DBParameterCollection(), pCommandType);
            }
            catch (Exception objEx)
            {
                throw objEx;
            }

        }

        /// <summary>
        /// Executes the Sql Command and returns the DataReader.
        /// </summary>
        /// <param name="pstrCommandText">Sql Command</param>        
        /// <param name="con">Database Connection object (DBHelper.GetConnObject() may be used)</param>
        /// <returns>DataReader</returns>
        public IDataReader ExecuteDataReader(string pstrCommandText, IDbConnection pConnection)
        {
            try
            {
                return ExecuteDataReader(pstrCommandText, pConnection, CommandType.Text);
            }
            catch (Exception objEx)
            {
                throw objEx;
            }

        }

  

 
        /// <summary>
        /// Executes the Sql Command and returns the DataReader.
        /// </summary>
        /// <param name="pstrCommandText">Sql Command</param>        
        /// <param name="con">Database Connection object (DBHelper.GetConnObject() may be used)</param>
        /// <param name="pParamCollection">Parameter to be associated with the Sql Command or Stored Procedure.</param>
        /// <returns>DataReader</returns>
        public IDataReader ExecuteDataReader(string pstrCommandText, IDbConnection pConnection, DBParameterCollection pParamCollection)
        {
            try
            {
                return ExecuteDataReader(pstrCommandText, pConnection, pParamCollection, CommandType.Text);
            }
            catch (Exception objEx)
            {
                throw objEx;
            }
        }


        /// <summary>
        /// Executes the Sql Command or Stored Procedure and returns the DataReader.
        /// </summary>
        /// <param name="pstrCommandText">Sql Command or Stored Procedure Name</param>        
        /// <param name="con">Database Connection object (DBHelper.GetConnObject() may be used)</param>
        /// <param name="pParamCollection">Parameter to be associated with the Sql Command or Stored Procedure.</param>
        /// <param name="pCommandType">Type of pCommand (i.e. Sql Command/ Stored Procedure name/ Table Direct)</param>
        /// <returns>DataReader</returns>
        public IDataReader ExecuteDataReader(string pstrCommandText, IDbConnection pConnection, DBParameterCollection pParamCollection, CommandType pCommandType)
        {
            try
            {
                if (strConnectionName == "SQLSERVER")
                {
                    //if (!pstrCommandText.Contains("N'"))
                    if (!pstrCommandText.Contains("'N'") || pstrCommandText.Contains("N'"))
                        pstrCommandText = IsMatch(pstrCommandText, '\'', '\'');
                }
                IDataReader dataReader = null;
                IDbCommand pCommand = objCommandBuilder.GetCommand(pstrCommandText, pConnection, pParamCollection, pCommandType);
                dataReader = pCommand.ExecuteReader();
                pCommand.Dispose();
                return dataReader;
            }
            catch (Exception objEx)
            {
                AccLogHandler.LogMessage(strTrialName + " : " + pstrCommandText, objEx.ToString());
                throw objEx;
            }

        }

        /// <summary>
        /// Executes the Sql Command and returns the IDataReader. Do remember to Commit or Rollback the pITransaction
        /// </summary>
        /// <param name="pstrCommandText">Sql Command </param>
        /// <param name="pParamCollection">Database Parameter Collection</param>
        /// <param name="pITransaction">Database Transaction (Use DBHelper.Transaction property for getting the pITransaction.)</param>
        /// <returns>IDataReader</returns>
        public IDataReader ExecuteDataReader(string pstrCommandText, DBParameterCollection pParamCollection, IDbTransaction pITransaction)
        {
            try
            {
                return ExecuteDataReader(pstrCommandText, pParamCollection, pITransaction, CommandType.Text);
            }
            catch (Exception objEx)
            {
                throw objEx;
            }

        }


        /// <summary>
        /// Executes the Sql Command or Stored Procedure and returns the IDataReader. Do remember to Commit or Rollback the pITransaction
        /// </summary>
        /// <param name="pstrCommandText">Sql Command or Stored Proc name</param>
        /// <param name="pParamCollection">Database Parameter Collection</param>
        /// <param name="pITransaction">Database Transaction (Use DBHelper.Transaction property for getting the pITransaction.)</param>
        /// <param name="pCommandType">Text/ Stored Procedure</param>
        /// <returns>IDataReader</returns>
        public IDataReader ExecuteDataReader(string pstrCommandText, DBParameterCollection pParamCollection, IDbTransaction pITransaction, CommandType pCommandType)
        {
            try
            {
                if (strConnectionName == "SQLSERVER")
                {
                    //if (!pstrCommandText.Contains("N'"))
                    if (!pstrCommandText.Contains("'N'") || pstrCommandText.Contains("N'"))
                        pstrCommandText = IsMatch(pstrCommandText, '\'', '\'');
                }
                IDataReader dataReader = null;
                IDbConnection pConnection = pITransaction.Connection;
                IDbCommand pCommand = objCommandBuilder.GetCommand(pstrCommandText, pConnection, pParamCollection, pCommandType);
                pCommand.Transaction = pITransaction;
                dataReader = pCommand.ExecuteReader();
                pCommand.Dispose();
                return dataReader;
            }
            catch (Exception objEx)
            {
                throw objEx;
            }

        }

        #endregion

        #region "Methods to Prepare the Commands"

        /// <summary>
        /// Prepares pCommand for the passed SQL Command Or Stored Procedure. 
        /// Use DisposeCommand method after use of the pCommand.
        /// </summary>
        /// <param name="pstrCommandText">SQL Command or Stored Procedure name</param>
        /// <param name="pCommandType">Type of Command i.e. Text or Stored Procedure</param>
        /// <returns>Command ready for execute</returns>
        public IDbCommand GetCommand(string pstrCommandText, CommandType pCommandType)
        {
            if (strConnectionName == "SQLSERVER")
            {
                //if (!pstrCommandText.Contains("N'"))
                if (!pstrCommandText.Contains("'N'") || pstrCommandText.Contains("N'"))
                    pstrCommandText = IsMatch(pstrCommandText, '\'', '\'');
            }
            IDbConnection pConnection = objConnectionManager.GetConnection();
            IDbCommand pCommand = objCommandBuilder.GetCommand(pstrCommandText, pConnection, pCommandType);
            return pCommand;
        }


        public IDbCommand GetCommand(string pstrCommandText, IDbTransaction pITransaction, CommandType pCommandType)
        {
            if (strConnectionName == "SQLSERVER")
            {
                //if (!pstrCommandText.Contains("N'"))
                if (!pstrCommandText.Contains("'N'") || pstrCommandText.Contains("N'"))
                    pstrCommandText = IsMatch(pstrCommandText, '\'', '\'');
            }
            IDbConnection pConnection = pITransaction != null ? pITransaction.Connection : objConnectionManager.GetConnection();
            IDbCommand pCommand = objCommandBuilder.GetCommand(pstrCommandText, pConnection, pCommandType);
            return pCommand;
        }
        /// <summary>
        /// Prepares pCommand for the passed SQL Command.
        /// Command is prepared for SQL Command only not for the stored procedures.
        /// Use DisposeCommand method after use of the pCommand.
        /// </summary>
        /// <param name="pstrCommandText">SQL Command</param>        
        /// <returns>Command ready for execute</returns>
        public IDbCommand GetCommand(string pstrCommandText)
        {
            return GetCommand(pstrCommandText, CommandType.Text);
        }

        public IDbCommand GetCommand(string pstrCommandText, IDbTransaction pITransaction)
        {
            return GetCommand(pstrCommandText, pITransaction, CommandType.Text);
        }

        /// <summary>
        /// Prepares pCommand for the passed SQL Command or Stored Procedure.
        /// Command is prepared for SQL Command only not for the stored procedures.
        /// Use DisposeCommand method after use of the pCommand.
        /// </summary>
        /// <param name="pstrCommandText">SQL Command or Stored Procedure name</param>
        /// <param name="pParameter">Database pParameter</param>
        /// <param name="pCommandType">Type of Command i.e. Text or Stored Procedure</param>
        /// <returns>Command ready for execute</returns>
        public IDbCommand GetCommand(string pstrCommandText, DBParameter pParameter, CommandType pCommandType)
        {
            if (strConnectionName == "SQLSERVER")
            {
                //if (!pstrCommandText.Contains("N'"))
                if (!pstrCommandText.Contains("'N'") || pstrCommandText.Contains("N'"))
                    pstrCommandText = IsMatch(pstrCommandText, '\'', '\'');
            }
            IDbConnection pConnection = objConnectionManager.GetConnection();
            IDbCommand pCommand = objCommandBuilder.GetCommand(pstrCommandText, pConnection, pParameter, pCommandType);
            return pCommand;
        }

        /// <summary>
        /// Prepares pCommand for the passed SQL Command.
        /// Command is prepared for SQL Command only not for the stored procedures.
        /// Use DisposeCommand method after use of the pCommand.
        /// </summary>
        /// <param name="pstrCommandText">SQL Command</param>
        /// <param name="pParameter">Database pParameter</param>
        /// <returns>Command ready for execute</returns>
        public IDbCommand GetCommand(string pstrCommandText, DBParameter pParameter)
        {
            return GetCommand(pstrCommandText, pParameter, CommandType.Text);
        }


        public IDbCommand GetCommand(string pstrCommandText, DBParameter pParameter, IDbTransaction pITransaction)
        {
            DBParameterCollection pParamCollection = new DBParameterCollection();
            pParamCollection.Add(pParameter);
            return GetCommand(pstrCommandText, pParamCollection, pITransaction, CommandType.Text);
        }

        /// <summary>
        /// Prepares pCommand for the passed SQL Command or Stored Procedure.
        /// Command is prepared for SQL Command only not for the stored procedures. 
        /// Use DisposeCommand method after use of the pCommand.
        /// </summary>
        /// <param name="pstrCommandText">SQL Command or Stored Procedure name</param>
        /// <param name="pParameterCollection">Database pParameter collection</param>
        /// <param name="pCommandType">Type of Command i.e. Text or Stored Procedure</param>
        /// <returns>Command ready for execute</returns>
        public IDbCommand GetCommand(string pstrCommandText, DBParameterCollection pParameterCollection, CommandType pCommandType)
        {
            if (strConnectionName == "SQLSERVER")
            {
                //if (!pstrCommandText.Contains("N'"))
                if (!pstrCommandText.Contains("'N'") || pstrCommandText.Contains("N'"))
                    pstrCommandText = IsMatch(pstrCommandText, '\'', '\'');
            }
            IDbConnection pConnection = objConnectionManager.GetConnection();
            IDbCommand pCommand = objCommandBuilder.GetCommand(pstrCommandText, pConnection, pParameterCollection, pCommandType);
            return pCommand;
        }

        /// <summary>
        /// Prepares pCommand for the passed SQL Command or Stored Procedure.        
        /// Use DisposeCommand method after use of the pCommand.
        /// </summary>
        /// <param name="pstrCommandText"></param>
        /// <param name="pParameterCollection"></param>
        /// <param name="pITransaction"></param>
        /// <param name="pCommandType"></param>
        /// <returns></returns>
        public IDbCommand GetCommand(string pstrCommandText, DBParameterCollection pParameterCollection, IDbTransaction pITransaction, CommandType pCommandType)
        {
            if (strConnectionName == "SQLSERVER")
            {
                //if (!pstrCommandText.Contains("N'"))
                if (!pstrCommandText.Contains("'N'") || pstrCommandText.Contains("N'"))
                    pstrCommandText = IsMatch(pstrCommandText, '\'', '\'');
            }
            IDbConnection pConnection = pITransaction != null ? pITransaction.Connection : objConnectionManager.GetConnection();
            IDbCommand pCommand = objCommandBuilder.GetCommand(pstrCommandText, pConnection, pParameterCollection, pCommandType);
            return pCommand;
        }

        /// <summary>
        /// Prepares pCommand for the passed SQL Command.
        /// Command is prepared for SQL Command only not for the stored procedures.
        /// Use DisposeCommand method after use of the pCommand.
        /// </summary>
        /// <param name="pstrCommandText">SQL Command</param>
        /// <param name="pParameterCollection">Database pParameter collection</param>
        /// <returns>Command ready for execute</returns>
        public IDbCommand GetCommand(string pstrCommandText, DBParameterCollection pParameterCollection)
        {
            return GetCommand(pstrCommandText, pParameterCollection, CommandType.Text);
        }

        public IDbCommand GetCommand(string pstrCommandText, DBParameterCollection pParameterCollection, IDbTransaction pITransaction)
        {
            return GetCommand(pstrCommandText, pParameterCollection, pITransaction, CommandType.Text);
        }

        #endregion

        #region "Methods To Retrieve the Parameter Values"

        /// <summary>
        /// Returns the database pParameter value from the specified pCommand
        /// </summary>
        /// <param name="pParameterName">Name of the pParameter</param>
        /// <param name="pCommand">Command from which value to be retrieved</param>
        /// <returns>Parameter value</returns>
        public object GetParameterValue(string pParameterName, IDbCommand pCommand)
        {
            object retValue = null;
            IDataParameter param = (IDataParameter)pCommand.Parameters[pParameterName];
            retValue = param.Value;
            return retValue;
        }

        /// <summary>
        /// Returns the database pParameter value from the specified pCommand
        /// </summary>
        /// <param name="index">Index of the pParameter</param>
        /// <param name="pCommand">Command from which value to be retrieved</param>
        /// <returns>Parameter value</returns>
        public object GetParameterValue(int index, IDbCommand pCommand)
        {
            object retValue = null;
            IDataParameter param = (IDataParameter)pCommand.Parameters[index];
            retValue = param.Value;
            return retValue;
        }

        #endregion

        #region "Methods to Dispose the Command"

        /// <summary>
        /// Closes and Disposes the Connection associated and then disposes the pCommand.
        /// </summary>
        /// <param name="pCommand">Command which needs to be closed</param>
        public void DisposeCommand(IDbCommand pCommand)
        {
            if (pCommand == null)
                return;

            if (pCommand.Connection != null)
            {
                pCommand.Connection.Close();
                pCommand.Connection.Dispose();
            }

            pCommand.Dispose();
        }

        #endregion
       
        /// <summary>
        /// Creates and opens the database pConnection for the pConnection pParameters specified into web.config or App.config file.
        /// </summary>
        /// <returns>Database pConnection object in the opened state. </returns>
        public IDbConnection GetConnObject()
        {
            if (objConnectionManager == null)
                objConnectionManager = new ConnectionManager(strTrialName, strSchemaName);
            return objConnectionManager.GetConnection();
        }

        private string IsMatch(string strSQLText, char Opt1, char Opt2)
        {
            if (strSQLText.Length < 1)
                return strSQLText;
            StringBuilder strOutPut = new StringBuilder();

            char[] lChrbuffer = strSQLText.ToCharArray();
            int idx = 0;
            char lchrLastOpt = (char)0;
            int action = 0;
            //char chSQLSepChar = '"';
            int iStartIdx = 0;
            int iEndIdx = 0;
            bool bFlagAppendN = false;
            while (idx < lChrbuffer.Length)
            {   //current char
                char cc = lChrbuffer[idx];
                if (action == 10) //String
                {
                    if (cc == Opt2) //met closing separator char
                    {
                        iEndIdx = idx;
                        action = 11;
                    }
                    //else skip all other chars that are there in between starting '  and ending '
                }
                else
                {
                    if (cc == Opt1) // met starting separator char
                    {
                        strOutPut.Append(lChrbuffer, iStartIdx, idx - iStartIdx);//Append the string from starting to till '.
                        iStartIdx = idx;
                        action = 10;
                        bFlagAppendN = false;
                        if (lchrLastOpt != Opt2)//to handle string like '"Tar''la''na'" separator within spearators
                            bFlagAppendN = true;
                    }
                    else
                    {
                        //skip all other chars.
                        action = 0;
                    }
                }

                if (action == 11) //1. met separator char or 11. string end: string token
                {
                    if (bFlagAppendN == true)
                        strOutPut.Append('N');

                    strOutPut.Append(lChrbuffer, iStartIdx, iEndIdx - iStartIdx + 1);
                    iStartIdx = idx + 1;
                    action = 0;
                }

                lchrLastOpt = cc;
                idx++;
            }

            if (iEndIdx == 0)// no separator met
                return strSQLText;
            else
                strOutPut.Append(lChrbuffer, iStartIdx, idx - iStartIdx);
            string strTest = strOutPut.ToString();
            WriteToLog(strTest);
            return strOutPut.ToString();
        }

        public void WriteToLog(string logMessage)
        {

            StreamWriter logStreamWriter = null;
            try
            {
                logStreamWriter = File.AppendText("D:\\SMS.txt");
                logStreamWriter.WriteLine("{0}:{1} : {2}", DateTime.Now.ToLongTimeString(), DateTime.Now.ToLongDateString(), logMessage);
                logStreamWriter.Close();
            }
            catch (Exception)
            {
                if (logStreamWriter != null)
                    logStreamWriter.Close();
            }

        }

       
    } 
    public enum SchemaName
        {
            ADMIN = 0,
            TRIAL = 1,
            EPRO = 2,
            LOG = 3
        };
}
