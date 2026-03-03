//////////////////////////////////////////////////////////////////////////////////
//                     COPYRIGHT 2010 TRIANZ HOLDINGS PVT LTD
//	   	    	             ALL RIGHTS RESERVED.                       
//
//////////////////////////////////////////////////////////////////////////////////
//   FILE NAME		    : EproWinServiceInstaller.cs
//   CLASS NAME(S)	    : EproWinServiceInstaller
//   ORIGINATOR		    : Hari Kishan Yedulla
//   DATE OF ORIGIN	    : 17-Jan-2011
//   Current Version #	: <1.000>
//
/////////////////////////////////////// REVISIONS ////////////////////////////////
//
// Date		     Name			         Version#    Description
// -----------	----------------------- ----------  ------------------------------
// 
//
//////////////////////////////////////////////////////////////////////////////////
using System.ComponentModel;
using System.Configuration.Install;


namespace EproWinService
{
    [RunInstaller(true)]
    public partial class EproWinServiceInstaller : Installer
    {
        public EproWinServiceInstaller()
        {
            InitializeComponent();
        }
    }
}
