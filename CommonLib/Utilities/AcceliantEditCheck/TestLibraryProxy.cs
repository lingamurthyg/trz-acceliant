using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using Acceliant.DataHandler;
using Acceliant.LogHandler;

namespace Acceliant.EditChecks
{
    class TestLibraryProxy : AcceliantConsts
    {
        public TestLibraryProxy() { }
        public TestLibraryProxy(IDbConnection p_ConnectionPtr) { }
        ~TestLibraryProxy() { }

        static void Main(string[] args)
        {
#if DEBUG
            ProcessRule obj = new ProcessRule();
            obj.ProcessRuleForSREMRE(29/*SubID*/, 0/*ViID*/, 3/*SecID*/, "TrialD", "0.1.201,0.1.202,0.1.203,0.1.204"/*FldIDs*/, SUBMIT_SECTION/*Flag*/, 11/*PrevQID*/); //secid = 3
            //obj.ProcessRuleForSREMRE(9/*SubID*/, 0/*ViID*/, 3/*SecID*/, "Trial5", "0.1.201,0.1.202,0.1.203,0.1.204"/*FldIDs*/, SUBMIT_SECTION/*Flag*/, 11/*PrevQID*/); //secid = 3
#endif
        }
    };
}

