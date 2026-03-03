/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : TRZ058
Module Name : Acceliant DataAccessLayer
File Name : DBParameterCollection.cs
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
using System.Text;

namespace Acceliant.DataHandler
{
    public class DBParameterCollection
    {
        private List<DBParameter> lstParameterCollection = new List<DBParameter>();

        /// <summary>
        /// Adds a DBParameter to the ParameterCollection
        /// </summary>
        /// <param name="parameter">Parameter to be added</param>
        public void Add(DBParameter parameter)
        {
            lstParameterCollection.Add(parameter);
        }

        /// <summary>
        /// Removes parameter from the Parameter Collection
        /// </summary>
        /// <param name="parameter">Parameter to be removed</param>
        public void Remove(DBParameter parameter)
        {
            lstParameterCollection.Remove(parameter);
        }
        
        /// <summary>
        /// Removes all the parameters from the Parameter Collection
        /// </summary>
        public void RemoveAll()
        {
            lstParameterCollection.RemoveRange(0, lstParameterCollection.Count - 1);
        }

        /// <summary>
        /// Removes parameter from the specified index.
        /// </summary>
        /// <param name="index">Index from which parameter is supposed to be removed</param>
        public void RemoveAt(int index)
        {
            lstParameterCollection.RemoveAt(index);
        }

        /// <summary>
        /// Gets list of parameters
        /// </summary>
        public List<DBParameter> Parameters
        {
            get
            {
                return lstParameterCollection;
            }
        }
    }
}
