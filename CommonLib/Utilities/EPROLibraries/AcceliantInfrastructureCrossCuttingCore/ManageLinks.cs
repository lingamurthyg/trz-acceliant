//////////////////////////////////////////////////////////////////////////////////
//                     COPYRIGHT 2010 TRIANZ HOLDINGS PVT LTD
//	   	    	             ALL RIGHTS RESERVED.                       
//
//////////////////////////////////////////////////////////////////////////////////
//   FILE NAME		    : ManageLinks.cs
//   CLASS NAME(S)	    : ManageLinks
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

using Acceliant.infrastructure.data.epro;
using Acceliant.Domain.Epro.Entities;

namespace Acceliant.Infrastructure.CrossCutting.Core
{
    /// <summary>
    /// This class is used to add. edit and delete the links.
    /// </summary>
    public class ManageLinks
    {
        /// <summary>
        /// This method is used to fetch the external links which are associated to specific trial name.
        /// </summary>
        /// <param name="TrialName">Trial Name</param>
        /// <returns>List Of ExternalLinks</returns>
        public ListOfExternalLinks GetExternalLinks(string TrialName)
        {
            try
            {
                ManageLinksRepository linkRepository =  new ManageLinksRepository(TrialName);
                return linkRepository.GetExternalLinks("");
            }
            catch
            {                
                throw;
            }
        }

        /// <summary>
        /// This method is used to fetch the external links which are associated to specific trial and language.
        /// </summary>
        /// <param name="TrialName">Trial Name</param>
        /// <param name="LanguageCode">Language Code</param>
        /// <returns>List Of ExternalLinks</returns>
        public ListOfExternalLinks GetExternalLinks(string TrialName, string LanguageCode)
        {
            try
            {
                ManageLinksRepository linkRepository =  new ManageLinksRepository(TrialName);
                return linkRepository.GetExternalLinks(LanguageCode);
            }
            catch
            {
                throw;
            }
        }

        /// <summary>
        /// This method is used to add a new link.
        /// </summary>
        /// <param name="TrialName">Trial Name</param>
        /// <param name="externalLink">ExternalLink object</param>
        /// <returns>ExternalLink object with link id</returns>
        public ExternalLink AddLink(string TrialName, ExternalLink externalLink)
        {
            try
            {
                ManageLinksRepository linkRepository =  new ManageLinksRepository(TrialName);
                return linkRepository.AddLink(externalLink);
            }
            catch
            {                
                throw;
            }
        }

        /// <summary>
        /// This method is used to update the existing link.details.
        /// </summary>
        /// <param name="TrialName">Trial Name</param>
        /// <param name="externalLink">ExternalLink object</param>
        /// <returns>true if success else false.</returns>
        public bool UpdateLink(string TrialName, ExternalLink externalLink)
        {
            try
            {
                ManageLinksRepository linkRepository =  new ManageLinksRepository(TrialName);
                return linkRepository.UpdateLink(externalLink);
            }
            catch
            {
                throw;
            }
        }

        /// <summary>
        /// This method is used to inactive the active link.
        /// </summary>
        /// <param name="TrialName">Trial Name</param>
        /// <param name="ID">Link ID</param>
        /// <param name="DeletedBy">The user who are deleting</param>
        /// <returns>true if success else false.</returns>
        public bool DeleteLink(string TrialName, int ID, string DeletedBy)
        {
            try
            {
                ManageLinksRepository linkRepository =  new ManageLinksRepository(TrialName);
                return linkRepository.DeleteLink(ID, DeletedBy);
            }
            catch
            {
                throw;
            }
        }

        /// <summary>
        /// This method is used to activate the inactive link.
        /// </summary>
        /// <param name="TrialName">Trial Name</param>
        /// <param name="ID">Link ID</param>
        /// <param name="ActivatedBy">The user who are activating</param>
        /// <returns>true if success else false.</returns>
        public bool ActivateLink(string TrialName, int ID, string ActivatedBy)
        {
            try
            {
                ManageLinksRepository linkRepository =  new ManageLinksRepository(TrialName);
                return linkRepository.ActivateLink(ID, ActivatedBy);
            }
            catch
            {
                throw;
            }
        }

    }
}
