using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.IO.MemoryMappedFiles;
using Microsoft.Win32;
using System.Runtime.InteropServices;
using Trianz.Acceliant.LogHandler;

namespace Trianz.Acceliant.Logging
{
    public partial class tempform : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
             //using (var mmf = MemoryMappedFile.OpenExisting("ACCLOGGING"))
             //{
             //    using (var accessor = mmf.CreateViewAccessor(4000000, 2000000))
             //    {
             //        int structSize = Marshal.SizeOf(typeof(MapStructure));
             //        MapStructure mapStruct;
             //        for (int i = 0; i < 1500000; i += structSize)
             //        {
             //            accessor.Read(i, out mapStruct);
             //        }
             //    }
             //}
            //AccLogHandler.LogMessage("st");
            
        }

        public struct MapStructure
        {
            public int AppSeq;
            public bool EnableLogging;
            public bool LogExp;
            public bool LogSQL;
            public bool LogCustom;
            public bool LogTimeStamp;
            public bool LogLineNumber;
            public bool LogFilename;
            public bool LogClassname;
        }
    }
}