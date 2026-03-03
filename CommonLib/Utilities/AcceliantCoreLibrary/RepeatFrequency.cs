using System;
using System.IO;
using System.Data.Odbc;
using System.Text;

namespace Acceliant.CoreLibrary
{
	/// <summary>
	/// Summary description for RepeatFrequency.
	/// </summary>
	public class RepeatFrequency
	{
		public RepeatFrequency()
		{
			//
			// TODO: Add constructor logic here
			//
		}

		public int getRepeatFrequencyTimeUnitsBP(string repeatFrequency, string repeatFrequencyTimeUnits, DateTime SelectedDate1, DateTime StartEventDate1)
		{
			int i = 1;
			try
			{
				DateTime SelectedDate = Convert.ToDateTime(SelectedDate1.ToShortDateString());
				DateTime StartEventDate = Convert.ToDateTime(StartEventDate1.ToShortDateString());
				if(repeatFrequencyTimeUnits.Equals("day"))
				{
					i = repeatDayEvent(repeatFrequency,SelectedDate,StartEventDate);
				}
				else if(repeatFrequencyTimeUnits.Equals("Week"))
				{
					i = repeatWeekEvent(repeatFrequency,SelectedDate,StartEventDate);
				}
				else if(repeatFrequencyTimeUnits.Equals("Month"))
				{
					i = repeatMonthEvent(repeatFrequency,SelectedDate,StartEventDate);
				}
				else if(repeatFrequencyTimeUnits.Equals("Year"))
				{
					i = repeatYearEvent(repeatFrequency,SelectedDate,StartEventDate);
				}
				else if(repeatFrequencyTimeUnits.Equals("Mon thru Fri"))
				{
					i = repeatMonToFri(repeatFrequency,SelectedDate,StartEventDate);
				}
				else if(repeatFrequencyTimeUnits.Equals("Sat and Sun"))
				{
					i = repeatSatAndSun(repeatFrequency,SelectedDate,StartEventDate);
				}
			}
			catch(Exception ex)
			{
			}
			finally
			{
			}
			return i;
		}

		
		public int repeatDayEvent(string repeatFrequency,DateTime SelectedDate,DateTime StartEventDate)
		{
            int i=1;
			int numOfDays = 0;
			numOfDays = getDayDifference(StartEventDate,SelectedDate);
			if(repeatFrequency.Equals("Every"))
			{
				i=0;
			}
			else if(repeatFrequency.Equals("EveryOther"))
			{
				if(numOfDays % 2 == 0)
					i=0;
				else
					i=1;
			}
			else if(repeatFrequency.Equals("EveryThird"))
			{
				if(numOfDays%3 == 0)
					i=0;
				else
					i=1;
			}
			else if(repeatFrequency.Equals("EveryFourth"))
			{
				if (numOfDays%4 == 0)
					i=0;
				else
					i=1;
			}

			return i;
		}


		public int repeatWeekEvent(string repeatFrequency,DateTime SelectedDate,DateTime StartEventDate)
		{
			int i=1;
			int numOfDays = 0;
			//checking for every week.
			numOfDays = getDayDifference(StartEventDate,SelectedDate);
			if(repeatFrequency.Equals("Every"))
			{
				if (numOfDays%7 == 0)
					i=0;
				else
					i=1; 
				
				//checking for every other 
			}
			else if(repeatFrequency.Equals("EveryOther"))
			{
				if (numOfDays%14 == 0)
					i=0;
				else
					i=1; 
			
				//checking for every third 
			}
			else if(repeatFrequency.Equals("EveryThird"))
			{
				if (numOfDays%21 == 0)
					i=0;
				else
					i=1;
				
				//checking for fourth week.
			}
			else if(repeatFrequency.Equals("EveryFourth"))
			{
				if (numOfDays%28 == 0)
					i=0;
				else
					i=1;
			}
			return i;
		}


		public int repeatMonthEvent(string repeatFrequency,DateTime SelectedDate,DateTime StartEventDate)
		{
			int i=1;
			int monthStartEventDate = StartEventDate.Month;
			int monthDate =SelectedDate.Month;
			int yearDate = SelectedDate.Year;
			int yearStartEventDate = StartEventDate.Year;
			int monthDifference = monthDate - monthStartEventDate;
			if(yearDate > yearStartEventDate)
			{
				monthDifference = 12*(yearDate - yearStartEventDate) - monthStartEventDate + monthDate;
			}
			DateTime newDate = StartEventDate.AddMonths(monthDifference);
			//To check for every month
			if(repeatFrequency.Equals("Every"))
			{
				if(newDate.Equals(SelectedDate))
					i=0;
				else
					i=1;
				
				//check for EveryOther month
			}
			else if(repeatFrequency.Equals("EveryOther"))
			{
				
				if(monthDifference %2 == 0)
				{
					if(newDate.Equals(SelectedDate))
						i=0;
					else
						i=1;
				}
				else
					i=1;
				
				//for checking every third month.	 	
			}
			else if(repeatFrequency.Equals("EveryThird"))
			{
				
				if(monthDifference %3 == 0)
				{
					if(newDate.Equals(SelectedDate))
						i=0;
					else
						i=1;
				
				}
				else
					i=1;
				
				//for checking every fourth month.	
			}
			else if(repeatFrequency.Equals("EveryFourth"))
			{
				
				if(monthDifference %4 == 0)
				{
					if(newDate.Equals(SelectedDate))
						i=0;
					else
						i=1;
				
				}
				else
					i=1;
			}
			return i;
		}


		public int repeatYearEvent(string repeatFrequency,DateTime SelectedDate,DateTime StartEventDate)
		{
			int i=1;
			int monthStartEventDate = StartEventDate.Month;
			int monthDate = SelectedDate.Month;
			
			int yearStartEventDate = StartEventDate.Year;
			int yearDate = SelectedDate.Year;
			
			int monthDifference = monthDate - monthStartEventDate;
			int yearDifference = yearDate - yearStartEventDate;
			
			int difference = (yearDifference*12) + monthDifference;

			DateTime newDate = StartEventDate.AddMonths(difference);

			//checking for every year
			if(repeatFrequency.Equals("Every"))
			{
				if(difference%12 == 0)
				{
					if(newDate.Equals(SelectedDate))
						i=0;
					else
						i=1;
				}
				else 
					i=1;
			
				//checking for every other year.	 
			}
			else if(repeatFrequency.Equals("EveryOther"))
			{
				if(difference %24 ==0)
				{
					if(newDate.Equals(SelectedDate))
						i=0;
					else
						i=1;
				}
				else
					i=1;
					
				//checking for every third year	
			}
			else if(repeatFrequency.Equals("EveryThird"))
			{
				if(difference % 36==0)
				{
					if(newDate.Equals(SelectedDate))
						i=0;
					else
						i=1;
				}
				else
				{
					i=1;
				}
				//checking for every fourth	year.
			}
			else if(repeatFrequency.Equals("EveryFourth"))
			{
				if(difference % 48 == 0)
				{
					if(newDate.Equals(SelectedDate))
						i=0;
					else
						i=1;
				}
				else
				{
					i=1;
				}
			}
			return i;
		}


		public int repeatMonToFri(string repeatFrequency,DateTime SelectedDate,DateTime StartEventDate)
		{
			int i=1;
			DateTime CurrentDate = SelectedDate;
			System.DateTime utilStartEventDate;
			utilStartEventDate = StartEventDate;
			System.DateTime  calendarStartEventDate;
			calendarStartEventDate = utilStartEventDate;
			int intStartEventDate = (int)calendarStartEventDate.DayOfWeek;
			int dayDifference = (7-intStartEventDate);
			calendarStartEventDate.AddDays((int)CurrentDate.DayOfWeek+dayDifference);
			DateTime saturdayUtilDate = calendarStartEventDate;
			DateTime saturdayStartEventDate = saturdayUtilDate;
			calendarStartEventDate.AddDays((int)CurrentDate.DayOfWeek-6);
			DateTime sundayPreviousUtilDate = calendarStartEventDate;
			DateTime sundayPreviousStartEventDate = sundayPreviousUtilDate;
			calendarStartEventDate.AddDays((int)CurrentDate.DayOfWeek+6);
			DateTime sundayNextUtilDate = calendarStartEventDate;
			DateTime sundayNextStartEventDate = sundayNextUtilDate;
			
			int numOfDays = getDayDifference(sundayNextStartEventDate,SelectedDate);
			int weekDay = 0;
			weekDay = (int)CurrentDate.DayOfWeek;	
			if(repeatFrequency.Equals("Every"))
			{
				if(weekDay!= 0 && weekDay!=6)
				{
					i=0;
				}
				else
				{
					i=1;
				}
			}
			else if(repeatFrequency.Equals("EveryOther"))
			{
				if(weekDay!= 0 && weekDay!=6)
				{
					if(numOfDays % 14==8 || numOfDays % 14 ==9 ||numOfDays % 14 ==10 ||numOfDays % 14 ==11 ||numOfDays % 14 ==12 )
					{
						i = 0;
					}
					else
					{
						i = 1;
					}
				}
			}
			else if(repeatFrequency.Equals("EveryThird"))
			{
				if(weekDay!= 0 && weekDay!=6)
				{
					if(numOfDays % 21 ==15 || numOfDays % 21 ==16 ||numOfDays % 21 == 17 ||numOfDays % 21 == 18 ||numOfDays % 21 ==19 )
					{
						i = 0;
					}
					else
					{
						i = 1;
					}
				}
			}
			else if(repeatFrequency.Equals("EveryFourth"))
			{
				if(weekDay!= 0 && weekDay!=6)
				{
					if(numOfDays % 28 == 22 || numOfDays % 28 == 23|| numOfDays % 28 == 24 ||numOfDays % 28 == 25 ||numOfDays % 28 == 26 )
					{
						i = 0;
					}
					else
					{
						i = 1;
					}
				}
			}
			return i;
		}


		public int repeatSatAndSun(string repeatFrequency,DateTime SelectedDate, DateTime StartEventDate)
		{
			int i=1;

			int intStartEventDate = (int)StartEventDate.DayOfWeek;
			int dayDifference = (7-intStartEventDate);
			int numOfDays = 0;
			numOfDays = getDayDifference(StartEventDate,SelectedDate);
			numOfDays = numOfDays - dayDifference;
			int weekDay = 0;
			weekDay = (int)SelectedDate.DayOfWeek;	
			if(repeatFrequency.Equals("Every"))
			{
				if(weekDay== 0 || weekDay==6)
				{
					i=0;
				}
				else
				{
					i=1;
				}
			}
			else if(repeatFrequency.Equals("EveryOther"))
			{
				if(weekDay== 0 || weekDay==6)
				{
					if(numOfDays % 14 ==0 ||numOfDays % 14 == 13)
					{
						i = 0;
					}
					else
					{
						i = 1;
					}
				}
			}
			else if(repeatFrequency.Equals("EveryThird"))
			{
				if(weekDay== 0 || weekDay==6)
				{
					if(numOfDays % 21 ==0 ||numOfDays % 21 == 20)
					{
						i = 0;
					}
					else
					{
						i = 1;
					}
				}
			}
			else if(repeatFrequency.Equals("EveryFourth"))
			{
				if(weekDay== 0 || weekDay==6)
				{
					if(numOfDays % 28 ==0 ||numOfDays % 28 == 27)
					{
						i = 0;
					}
					else
					{
						i = 1;
					}
				}
			}
			return i;
		}


		public int getDayDifference(DateTime startEventDate, DateTime SelectedDate)
		{
			int numOfDays = 0;
			System.TimeSpan span = SelectedDate - startEventDate;
			numOfDays = Convert.ToInt32(span.TotalDays);
			return numOfDays;
		}

		private void WriteToLog(string p_logMessage)
		{
			StreamWriter logStreamWriter = null;
			try
			{				
				logStreamWriter=File.AppendText(@"C:\\Calendar.txt");
				logStreamWriter.WriteLine("{0}:{1} : {2}", DateTime.Now.ToLongTimeString(),DateTime.Now.ToLongDateString(),p_logMessage);
				logStreamWriter.Close();			
			}
			catch(Exception)
			{
				if(logStreamWriter != null)
					logStreamWriter.Close();							
			}	
						
		}

	}
}
