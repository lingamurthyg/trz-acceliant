/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : TRZ058
Module Name : Acceliant DataAccessLayer
File Name : DBParameter.cs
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

namespace Acceliant.DataHandler
{
    public class DBParameter
    {
        private string strName = string.Empty;
        private object strValue = null;
        private DbType strType = DbType.String;
        private ParameterDirection paramDirection = ParameterDirection.Input;

        #region "Constructors"
        /// <summary>
        /// Defaule constructor. Paramete name, vale, type and direction needs to be assigned explicitly by using the public properties exposed.
        /// </summary>
        public DBParameter()
        {
        }


        /// <summary>
        /// Creates a parameter with the name and value specified. Default data type and direction is String and Input respectively.
        /// </summary>
        /// <param name="name">Parameter name</param>
        /// <param name="value">Value associated with the parameter</param>
        public DBParameter(string name, object value)
        {
            strName = name;
            strValue = value;
        }

        /// <summary>
        /// Creates a parameter with the name, value and direction specified. Default data type is String.
        /// </summary>
        /// <param name="name">Parameter name</param>
        /// <param name="value">Value associated with the parameter</param>
        /// <param name="paramDirection">Parameter direction</param>
        public DBParameter(string name, object value, ParameterDirection paramDirection)
        {
            strName = name;
            strValue = value;
            paramDirection = paramDirection;
        }

        /// <summary>
        /// Creates a parameter with the name, value and Data type specified. Default direction is Input. 
        /// </summary>
        /// <param name="name">Parameter name</param>
        /// <param name="value">Value associated with the parameter</param>
        /// <param name="dbType">Data type</param>
        public DBParameter(string name, object value, DbType dbType)
        {
            strName = name;
            strValue = value;
            strType = dbType;
        }

        /// <summary>
        /// Creates a parameter with the name, value, data type and direction specified. 
        /// </summary>
        /// <param name="name">Parameter name</param>
        /// <param name="value">Value associated with the parameter</param>
        /// <param name="dbType">Data type</param>
        /// <param name="paramDirection">Parameter direction</param>
        public DBParameter(string name, object value, DbType dbType, ParameterDirection paramDirection)
        {
            strName = name;
            strValue = value;
            strType = dbType;
            paramDirection = paramDirection;
        }
        #endregion

        #region "public Properties"
        /// <summary>
        /// Gets or sets the name of the parameter.
        /// </summary>
        public string Name
        {
            get { return strName; }
            set { strName = value; }
        }
        
        /// <summary>
        /// Gets or sets the value associated with the parameter.
        /// </summary>
        public object Value
        {
            get { return strValue; }
            set { strValue = value; }
        }
        
        /// <summary>
        /// Gets or sets the type of the parameter.
        /// </summary>
        public DbType Type
        {
            get {return strType ;}
            set { strType = value; }
            
        }
        
        /// <summary>
        /// Gets or sets the direction of the parameter.
        /// </summary>
        public ParameterDirection ParamDirection
        {
            get
            {
                return paramDirection;
            }
            set
            {
                paramDirection = value;
            }
        }
        #endregion
    }
}
