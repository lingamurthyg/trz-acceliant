/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : TRZ058
Module Name : Acceliant DataAccessLayer
File Name : DBParamBuilder.cs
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
using System.Data.Common;

namespace Acceliant.DataHandler
{
    public class DBParamBuilder
    {

        private string strProviderName = string.Empty;
        private AssemblyProvider objAssemblyProvider = null;

        public DBParamBuilder(string providerName)
        {
            objAssemblyProvider = new AssemblyProvider(providerName);
            strProviderName = providerName;
        }

        public DbParameter GetParameter(DBParameter parameter)
        {
            DbParameter dbParam = GetParameter();         
            dbParam.ParameterName = parameter.Name;         
            dbParam.Value = parameter.Value;
            dbParam.Direction = parameter.ParamDirection;            
            dbParam.DbType = parameter.Type;

            return dbParam;            
        }

        public List<DbParameter> GetParameterCollection(DBParameterCollection parameterCollection)
        {
            List<DbParameter> dbParamCollection = new List<DbParameter>();
            DbParameter dbParam = null;
            foreach(DBParameter param in parameterCollection.Parameters)
            {
                dbParam = GetParameter(param);
                dbParamCollection.Add(dbParam);
            }
            
            return dbParamCollection;
        }

        #region Private Methods
        private DbParameter GetParameter()
        {
            DbParameter dbParam = objAssemblyProvider.Factory.CreateParameter();
            return dbParam;
        }
        #endregion
    }
}
