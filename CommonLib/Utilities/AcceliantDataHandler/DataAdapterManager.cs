/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : TRZ058
Module Name : Acceliant DataAccessLayer
File Name : DataAdapterManager.cs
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
using System.Data.SqlClient;
using System.Data.Common;

namespace Acceliant.DataHandler
{
    public class DataAdapterManager
    {
        private CommandBuilder objCommandBuilder = null;
        private AssemblyProvider objAssemblyProvider = null;
        private string strProviderName = string.Empty;

        public DataAdapterManager()
        {
            this.strProviderName = Configuration.GetProviderName(Configuration.DefaultConnection);
            objCommandBuilder = new CommandBuilder(strProviderName);
            objAssemblyProvider = new AssemblyProvider(strProviderName);
        }

        public DataAdapterManager(string providerName)
        {
            this.strProviderName = providerName;
            objCommandBuilder = new CommandBuilder(providerName);
            objAssemblyProvider = new AssemblyProvider(strProviderName);
        }

        public DbDataAdapter GetDataAdapter(string sqlCommand, IDbConnection connection)
        {
            return GetDataAdapter(sqlCommand, connection, CommandType.Text);
        }


        public DbDataAdapter GetDataAdapter(string sqlCommand, IDbConnection connection, DBParameter param, CommandType commandType)
        {
            DbDataAdapter adapter = null;
            IDbCommand command = objCommandBuilder.GetCommand(sqlCommand, connection, param , commandType);
            adapter = GetDataAdapter(command);
            return adapter;
        }

        public DbDataAdapter GetDataAdapter(string sqlCommand, IDbConnection connection, DBParameterCollection paramCollection, CommandType commandType)
        {
            DbDataAdapter adapter = null;
            IDbCommand command = objCommandBuilder.GetCommand(sqlCommand, connection, paramCollection, commandType);
            adapter = GetDataAdapter(command);            
            return adapter;
        }

        public DbDataAdapter GetDataAdapter(string sqlCommand, IDbConnection connection, CommandType commandType)
        {
            DbDataAdapter adapter = null;
            IDbCommand command = objCommandBuilder.GetCommand(sqlCommand, connection, commandType);
            adapter = GetDataAdapter(command);           
            return adapter;
        } 

        public DataTable GetDataTable(string sqlCommand, DBParameterCollection paramCollection, IDbConnection connection, string tableName, CommandType commandType)
        {
            DataTable table = null;

            if(tableName != string.Empty)
                table = new DataTable(tableName);
            else
                table = new DataTable();

            IDbCommand command = null;
            if (paramCollection != null)
            {
                if(paramCollection.Parameters.Count > 0)
                    command = objCommandBuilder.GetCommand(sqlCommand, connection, paramCollection, commandType);
                else
                    command = objCommandBuilder.GetCommand(sqlCommand, connection, commandType);
            }
            else
                command = objCommandBuilder.GetCommand(sqlCommand, connection, commandType);


            DbDataAdapter adapter = GetDataAdapter(command);          
            ConstructorInfo constructor = adapter.GetType().GetConstructor(new Type[] { command.GetType() });
            adapter = (DbDataAdapter)constructor.Invoke(new object[] { command });
            MethodInfo method = adapter.GetType().GetMethod("Fill", new Type[] { typeof(DataTable) });

            try
            {
                method.Invoke(adapter, new object[] { table });
            }
            catch (Exception objEx)
            {
                throw objEx;
            }
            return table;
        }

        public DataTable GetDataTable(string sqlCommand, DBParameter param, IDbConnection connection, string tableName, CommandType commandType)
        {
            DBParameterCollection paramCollection = new DBParameterCollection();
            paramCollection.Add(param);
            return GetDataTable(sqlCommand, paramCollection , connection, tableName, commandType);
        }

        public DataTable GetDataTable(string sqlCommand, IDbConnection connection, string tableName, CommandType commandType)
        {            
            return GetDataTable(sqlCommand, new DBParameterCollection(), connection, tableName, commandType);
        }

        public DataTable GetDataTable(string sqlCommand, IDbConnection connection, CommandType commandType)
        {
            return GetDataTable(sqlCommand, new DBParameterCollection(), connection, string.Empty, commandType);
        }

        public DataTable GetDataTable(string sqlCommand, IDbConnection connection)
        {
            return GetDataTable(sqlCommand, new DBParameterCollection(), connection, string.Empty, CommandType.Text);
        }
      

        private DbDataAdapter GetDataAdapter(IDbCommand command)
        {                        
            //DbDataAdapter adapter = AssemblyProvider.GetInstance(this.strProviderName).Factory.CreateDataAdapter();
            DbDataAdapter adapter = objAssemblyProvider.Factory.CreateDataAdapter();
            adapter.SelectCommand = (DbCommand)command;            
            return adapter;
        }
    }
}
