using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for VisitInfo
/// </summary>
public class VisitInfo
{
    private string visitDate;
    private string visitName;
    private string crfFormName;
    private string crfFormStatus;
    private string patientStatus;
    
  

    public string VisitDate
    {
        get { return visitDate; }
        set { visitDate = value; }
    }

    public string VisitName
    {
        get { return visitName; }
        set { visitName = value; }
    }

    public string CRFFormName
    {
        get { return crfFormName; }
        set { crfFormName = value; }
    }

    public string CRFFormStatus
    {
        get { return crfFormStatus; }
        set { crfFormStatus = value; }
    }

    public string PatientStatus
    {
        get { return patientStatus; }
        set { patientStatus = value; }
    }

}

