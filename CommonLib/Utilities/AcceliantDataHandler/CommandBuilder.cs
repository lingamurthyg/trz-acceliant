/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : TRZ058
Module Name : Acceliant DataAccessLayer
File Name : CommandBuilder.cs
Type : DBLayer Object
Description : 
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
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Data.Common;

namespace Acceliant.DataHandler
{
    public class CommandBuilder
    {
        private string strProviderName = string.Empty;
        private DBParamBuilder objParamBuilder = null;
        private AssemblyProvider objAssemblyProvider = null;

        public CommandBuilder()
        {
            this.strProviderName = Configuration.GetProviderName(Configuration.DefaultConnection);
            objParamBuilder = new DBParamBuilder(this.strProviderName);
            objAssemblyProvider = new AssemblyProvider(this.strProviderName);
        }

        public CommandBuilder(string providerName)
        {
            this.strProviderName = providerName;
            objParamBuilder = new DBParamBuilder(providerName);
            objAssemblyProvider = new AssemblyProvider(this.strProviderName);
        }
               

        #region Inrernal Methods
        public IDbCommand GetCommand(string commandText, IDbConnection connection)
        {
            return GetCommand(commandText, connection, CommandType.Text);
        }


        public IDbCommand GetCommand(string commandText, IDbConnection connection, CommandType commandType)
        {
            IDbCommand command = GetCommand();
            command.CommandText = commandText;
            command.Connection = connection;
            command.CommandType = commandType;
            return command;
        }


        public IDbCommand GetCommand(string commandText, IDbConnection connection, DBParameter parameter)
        {
            return GetCommand(commandText, connection, parameter, CommandType.Text);
        }

        public IDbCommand GetCommand(string commandText, IDbConnection connection, DBParameter parameter, CommandType commandType)
        {
            IDataParameter param = objParamBuilder.GetParameter(parameter);
            IDbCommand command = GetCommand(commandText, connection, commandType);
            command.Parameters.Add(param);
            return command;
        }

        public IDbCommand GetCommand(string commandText, IDbConnection connection, DBParameterCollection parameterCollection)
        {
            return GetCommand(commandText, connection, parameterCollection, CommandType.Text);
        }

        public IDbCommand GetCommand(string commandText, IDbConnection connection, DBParameterCollection parameterCollection, CommandType commandType)
        {
            List<DbParameter> paramArray = objParamBuilder.GetParameterCollection(parameterCollection);
            IDbCommand command = GetCommand(commandText, connection, commandType);

            foreach (IDataParameter param in paramArray)            
                command.Parameters.Add(param);
            
            return command;
        }


        #endregion

        #region Private Methods"

        private IDbCommand GetCommand()
        {                        
            //IDbCommand command = AssemblyProvider.GetInstance(strProviderName).Factory.CreateCommand();            
            IDbCommand command = objAssemblyProvider.Factory.CreateCommand();            
            return command;
        }

        #endregion
    }
}
