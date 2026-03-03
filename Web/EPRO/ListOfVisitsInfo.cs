using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for ListOfVisitsInfo
/// </summary>

public class ListOfVisitsInfo
{
    private string patientStatus;
    private List<VisitInfo> listOfVisits = new List<VisitInfo>();

    public string PatientStatus
    {
        get { return patientStatus; }
        set { patientStatus = value; }
    }

    public List<VisitInfo> ListOfVisits
    {
        get { return listOfVisits; }
        set { listOfVisits = value; }
    }
}
