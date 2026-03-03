using System;

namespace Acceliant.Calendar
{
	/// <summary>
	/// Summary description for Class1.
	/// </summary>
	public class UserInfo
	{
        string mtime24;
		string mtime;
		string mappointments;
		string meventname;
		string mflg;
		string mevntid;
		string mloginid;
		string mtrialnm;
		string mprivacytype;
        string mrepfreq="N";
		public UserInfo()
		{
			//Default constructor			
		}
		//Additional constructor
		public UserInfo(string time,string appointments,string evntname,string flg,string evntid,string logid,string trialnm)
		{
			mtime =  time;
			mappointments= appointments;
			meventname = evntname;
			mflg = flg;
			mevntid = evntid;
			mloginid = logid;
			mtrialnm = trialnm;
		}

        public UserInfo(string time, string appointments, string evntname, string flg, string evntid, string logid, string trialnm, string privacytype)
        {
            mtime = time;
            mappointments = appointments;
            meventname = evntname;
            mflg = flg;
            mevntid = evntid;
            mloginid = logid;
            mtrialnm = trialnm;
            mprivacytype = privacytype;
        }

        public UserInfo(string time24, string time,string appointments,string evntname,string flg,string evntid,string logid,string trialnm,string privacytype)
		{
            mtime24 = time24;
			mtime =  time;
			mappointments= appointments;
			meventname = evntname;
			mflg = flg;
			mevntid = evntid;
			mloginid = logid;
			mtrialnm = trialnm;
			mprivacytype=privacytype;
		}


        public UserInfo(string time24, string time, string appointments, string evntname, string flg, string evntid, string logid, string trialnm, string privacytype, string repfreq)
        {
            mtime24 = time24;
            mtime = time;
            mappointments = appointments;
            meventname = evntname;
            mflg = flg;
            mevntid = evntid;
            mloginid = logid;
            mtrialnm = trialnm;
            mprivacytype = privacytype;
            mrepfreq = repfreq;
        }
        public string apptime24
        {
            get
            {
                return mtime24;
            }
            set
            {
                mtime24 = value;
            }
        }

        public string apptime
		{
			get
			{
				return mtime;
			}
			set
			{
				mtime=value;
			}
		}
		public string meeting
		{
			get
			{
				return mappointments;
			}
			set
			{
				mappointments=value;
			}
		}
		public string eventname
		{
			get
			{
				return meventname;
			}
			set
			{
				meventname=value;
			}
		}
		public string flag
		{
			get
			{
				return mflg;
			}
			set
			{
				mflg=value;
			}
		}
		public string eventid
		{
			get
			{
				return mevntid;
			}
			set
			{
				mevntid=value;
			}
		}

		public string loginid
		{
			get
			{
				return mloginid;
			}
			set
			{
				mloginid=value;
			}
		}
		public string trialname
		{
			get
			{
				return mtrialnm;
			}
			set
			{
				mtrialnm=value;
			}
		}
		public string meetprivacytype
		{
			get
			{
				return mprivacytype;
			}
			set
			{
				mprivacytype=value;
			}
		}
        public string meetrepfreq
		{
			get
			{
				return mrepfreq;
			}
			set
			{
				mrepfreq=value;
			}
		}

	}
}
