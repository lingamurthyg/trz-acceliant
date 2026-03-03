using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace AcceliantAPI
{    
        public class ValidateUser
        {
            public string Status;
            public string Message;
            public string strflag;
            public int intLoginAttempts;
            public int intPwdWarningDays;
            public int intSession;
            public string strRedirectUrl;
            public string SessionId;
        }

        public class UserInfo
        {
            public string FirstName;
            public string LastName;
            public string RoleId;
            public string RoleName;
        }

        public class VersionInfo
        {
            public string Version;
            public string ReleaseDate;
        }

        public class QueryStatus
        {
            public string QueryReview;
            public string QueryToAnswer;
            public string QueryToApprove;
            public string QueryToCommit;
            public string QueryToPrint;
            public string QueryToQC;
        }

        public class SiteStatus
        {
            public string SiteActive;
            public string SiteClosed;
            public string SiteEnrollment;
            public string SiteOpen;
        }

        public class SubjectStatus
        {
            public string SubjectEdcScreening;
            public string SubjectEdcScreenFailure;
            public string SubjectEdcEnrolled;
            public string SubjectEDCCompletedSubject;
            public string SubjectEdcSignatureRequired;
            public string SubjectEdcSigned;
            public string SubjectEdcVisitReminder;

            public string SubjectPaperEnrolled;
            public string SubjectPaperCompleted;
        }

        public class MessagaCount
        {
            public string UnreadMessage;
        }

        public class DashBoardAllProcess
        {
            public List<QueryStatus> QueryStatus;
            public List<SiteStatus> SiteStatus;
            public List<SubjectStatus> SubjectStatus;
            public List<MessagaCount> MessagaCount;
        }

        public class Site
        {
            public string SiteId;
            public string SiteIdentifier;
            public string Version;
            public string Status;
            public string InvestigatorName;
            public string RANK;
        }

        public class SecretQuestion
        {
            public string Status;
            public string Message;
            public string FirstSecretQuestion;
            public string SecondSecretQuestion;
        }

        public class ValidateStatusMessage
        {
            public string Status;
            public string Message;
        }

        public class OptionalSites
        {
            public string SECTIONID;
            public string SECTIONNAME;
            public string SECTIONLABEL;
            public string RANK;
        }

        public class SiteInfo
        {
            public string SiteId;
            public string SiteName;
            public string SiteTrailExp;
            public string SiteStatus;
            public string SiteIdentifier;
            public string SiteInvName;
            public string SiteCity;
            public string SiteState;
            public string SiteCountry;
            public string SiteZipCode;
            public string SitePhone;
            public string SiteFaxNo;
            public string SiteOtherPhone;
            public string SiteCpFirstName;
            public string SiteCpLastName;
            public string SiteCpOtherPhone;
            public string SiteCpWorkPhone;
            public string SiteCpMobile;
            public string SiteCpFaxNo;
            public string SiteCpEMail;
            public string SiteCpTitle;
            public string SiteType;
            public string SiteAddress1;
            public string SiteAddress2;
            public int SubjectSiteCount = 0;
            public string OptionalSectionText;
            public string OptionalSectionsValue;
        }
        public class UserDetails
        {
            public string NewUserLoginId;
            public string UserFirstName;
            public string UserLastName;
            public string Title;
            public string Email;
            public string UserMobile;
            public string UserFax;
            public string UserWorkPhone;
            public string Password;
            public string UserStatus;
            public string AssignRoleID;
            public string AssignRoleName;
            public string AssignSiteType;
            public string AssignSiteName;
            public string AssignSiteId;
            public string ExcludeSiteName;
            public string ExcludeSiteId;
            public string TimeZone;
            public string LMSStatus;
            public string UserType;
            public string SelectedSubject;
            public string SelectedSubjectId;
        }
        public class clsStatus
        {
            public string Status;
        }
        public class strSingleOutput
        {
            public string strOutput;
        }
        public class Role
        {
            public string RoleID;
            public string RoleName;
        }
        public class Group
        {
            public string GroupID;
            public string GroupName;
            public string SiteList;
            public string Rank;
        }

        public class TimeZone
        {
            public string TimeZoneText;
            public string TimeZoneValue;
           
        }
        public class UserData
        {
            public string NewUserLoginId;
            public string FirstName;
            public string LastName;
            public string RoleName;
            public string Status;
        }

        public class ListSecretQuestion
        {
            public string SecretQuestion1;
            public string SecretQuestion2;
            public string SecQuesNumber;
        }
        public class AccessRights
        {
            public string PRIVILEGEID;
            public string PERMISSION;
        }
        public class Mail
        {
            public string FromId;
            public string ToId;
            public string DateTime;
            public string MsgSubject;
            public string Rank;
            public string MessageID;
            public string TotalRecord;
        }
        public class TransformSRE
        {
            public string FieldID;
            public string FieldName;
            public string HTMLOutput;
            public string SecStatus;
        }
        public class ShowMail
        {
            public string ToUserId;
            public string CCUserId;
            public string DateSent;
            public string MsgSubj;
            public string MsgBody;
            public string FromLoginID;
            public string AttachmentName1;
            public string AttachmentId1;
            public string AttachmentName2;
            public string AttachmentId2;
            public string AttachemtSerialNo;
            public string DataFilePath;
        }


        public class Section
        {
            public string SectionId;
            public string SectionName;
            public string SectionLabel;           
        }

        public class SubjectList
        {
            public string Site;
            public string SubjectID;
            public string Initials;
            public string Status;
            public string CRFObjectID;
            public string SITETYPE;
            public string TotalRecord;
        }
  
            public class VisitSectionList
        {
            public string VISITID;
            public string VISITNAME;
            public string VISITTYPE;            
            public string VISITSTATUS;
            public string VISITLOCKSTATUS;
            public string VISITFREEZESTATUS;
            public string SECTIONID;
            public string SECTIONNAME;
            public string SECTIONLABEL;
            public string STATUS;
            public string ISCURRENT;
            public string CRFTRACKPAGESTATUS;
            public string PASSSTATUS;
            public string LOCKSTATUS;
            public string ESIGSTATUS;
            public string MONITORSTATUS;
            public string VISITORDER;
            public string TABORDER;
            public string FREEZESTATUS;
            public bool QUERYSTATUS;
        }

            public class CrfObject
            {
                public string CRFOBJECTID;
                public string SCREENINGID;
                public string ISSCREENIDREADONLY;
                public string SITESSEQCOUNT;
                public string  AllowUserToChangeSubjectId ;
                public string  GenerateUniqueSeqForSite ;
                public string AppendSiteId ;
                public string  FixedSubjectIdLength ;
                public string  AppendText;
                public string  AppendTextDelimiter;
            }


            public class SubjectSiteList
            {
                public string SITEID;
                public string SITEIDENTIFIER;
                public string COMBINEDNAME;
                public string COMBINEDVALUE;
                public string SITETYPE;
            }
            public class VisitSectionListOffline
            {
                public string VisitId;
                public string VisitName;
                public string SectionId;
                public string SectionName;
            }
            public class ArrayClass
            {
                public string[] StrSingleOp;
            }
            public class AuditTrialList
            {
                public string LoginID;
                public string FirstName;
                public string LastName;
                public string DateTime;
                public string NewValue;
                public string OldValue;
                public string Section;
                public string Visit;
                public string Field;
                public string Status;
                public string Comments;
                public string TotalCount;
            }
            public class NotesList
            {
                public string FirstName;
                public string LastName;
                public string DateTime;
                public string Notes;
            }
            public class MonitorNotesList
            {
                public string FirstName;
                public string LastName;
                public string DateTime;
                public string Notes;
                public string Action;
            }
            public class LockNotesList
            {
                public string FirstName;
                public string LastName;
                public string DateTime;
                public string Notes;
                public string Action;
            }

            public class FreezeNotesList
            {
                public string FirstName;
                public string LastName;
                public string DateTime;
                public string Notes;
                public string Action;
            }
            public class EsignSectionInfoList
            {
                public string SignerName;
                public string Context;
                public string SignedAt;
            }

}
