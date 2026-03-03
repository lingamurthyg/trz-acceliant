/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : AcceliantCoreLibrary
File Name : CRFEnum.cs
Type : Business Object 
Description : This class has all the enumerators used in CRF.
Author : Prabhakaran.K 
Copyright : Trianz
Current Version : 0.00
Created on : 10-Jul-2013
Last Modified on :
--------------------------------------------------------------------------------------------------------------------------------
Version     Date            Author              Change Description
--------------------------------------------------------------------------------------------------------------------------------
*/
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;

namespace Acceliant.CoreLibrary
{
    public enum SubmitFlag
    {
        Save = 1,
        Submit = 2,
        ChangeData = 3
    };


    public enum MROperation
    {
        PageLoad = 1,
        AddRow = 2,
        DeleteRow = 3,
        Save = 4,
        Submit = 5
    };

    public enum ShowMRE
    {
        OnlyMRE = 1,
        MREasSRE = 2
    };

    public enum SectionStatus
    {
        Incomplete = 1,
        Submitted = 2,
        Deleted = 3,
        Optional = 4,
        Hidden = 5,
        Locked = 6,
        Monitored = 7,
        SignatureRequired = 8,
        Signed = 9,
        Freeze = 10
    };

    public enum SectionType
    {
        SRE = 1,
        MRE = 2,
        PUREMRE = 3,
    };

    public enum MREType
    {
        Blank = 1,
        DefinedSeries = 2,
        BlankWithDefined = 3
    };

    public enum VisitType
    {
        Screening = 0,
        Scheduled = 1,
        Unscheduled = 2,
        Ongoing = 3,
        Followup = 4
    };

    public enum SiteType
    {
        EDC = 1,  // EDC
        PAPER = 2   // PAPER
    };

    public enum LockStatus
    {
        Locked = 1,
        Unlocked = 2
    }

    public enum FreezeStatus
    {
        Freeze = 1,
        UnFreeze = 2
    }
    public enum VisitStatus
    {
        Cancelled = 1,
        Incomplete = 2,
        Submitted = 3
    }

    public enum PassStatus
    {
        FirstPass = 1,
        SecondPass = 2,
        NoPass = 3
    }

    public enum AuditFlag
    {
        FirstPass = 1,
        SecondPass = 2,
        Submit = 4,
        Resubmit = 5,
        ChangeData = 6,
        UIRuleExecution = 7     
    }

    public enum ResolvePage
    {
        Adjudication = 1,
        ChangeDataWithoutQuery = 2,
        QueryResolve = 3,
        GlobalUpdate = 4,
    }
}
