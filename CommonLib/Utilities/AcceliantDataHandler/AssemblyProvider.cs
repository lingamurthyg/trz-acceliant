/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : TRZ058
Module Name : Acceliant DataAccessLayer
File Name : AssemblyProvider.cs
Type : DBLayer class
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
using System.Text;
using System.Collections;
using System.Reflection;
using System.Data.Common;

namespace Acceliant.DataHandler
{
    public class AssemblyProvider
    {
      
        private string strProviderName = string.Empty;
        public AssemblyProvider()
        {
            strProviderName = Configuration.GetProviderName(Configuration.DefaultConnection) ;                       
        }

        public AssemblyProvider(string providerName)
        {
            strProviderName = providerName;
        }


        public DbProviderFactory Factory
        {
            get
            {
                DbProviderFactory factory = DbProviderFactories.GetFactory(strProviderName);
                return factory;
            }
        }
    }
}
