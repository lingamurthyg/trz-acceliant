/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : TaskRecurrence
File Name : SupportClass.cs
Type : Business Object 
Description : Support Class
Author : GOWRISHAKAR S 
Copyright : Trianz
Current Version : 0.00
Created on : 28-May-2013
Last Modified on :
--------------------------------------------------------------------------------------------------------------------------------
Version Date Author Change Description
--------------------------------------------------------------------------------------------------------------------------------
*/
using System;
namespace Acceliant.TaskRecurrence
{
    public class SupportClass
    {
        public class TransactionManager
        {
            public static ConnectionHashTable manager = new ConnectionHashTable();

            public class ConnectionHashTable : System.Collections.Hashtable
            {
                public System.Data.Odbc.OdbcCommand CreateStatement(System.Data.Odbc.OdbcConnection connection)
                {
                    System.Data.Odbc.OdbcCommand command = connection.CreateCommand();
                    System.Data.Odbc.OdbcTransaction transaction;
                    if (this[connection] != null)
                    {
                        ConnectionProperties Properties = ((ConnectionProperties)this[connection]);
                        transaction = Properties.Transaction;
                        command.Transaction = transaction;
                    }
                    else
                    {
                        ConnectionProperties TempProp = new ConnectionProperties();
                        TempProp.AutoCommit = false;
                        TempProp.TransactionLevel = 0;
                        command.Transaction = TempProp.Transaction;
                        Add(connection, TempProp);
                    }
                    return command;
                }

                public void Commit(System.Data.Odbc.OdbcConnection connection)
                {
                    if (this[connection] != null && ((ConnectionProperties)this[connection]).AutoCommit)
                    {
                        System.Data.Odbc.OdbcTransaction transaction = ((ConnectionProperties)this[connection]).Transaction;
                        transaction.Commit();
                    }
                }

                public void RollBack(System.Data.Odbc.OdbcConnection connection)
                {
                    if (this[connection] != null && ((ConnectionProperties)this[connection]).AutoCommit)
                    {
                        System.Data.Odbc.OdbcTransaction transaction = ((ConnectionProperties)this[connection]).Transaction;
                        transaction.Rollback();
                    }
                }

                public void SetAutoCommit(System.Data.Odbc.OdbcConnection connection, bool boolean)
                {
                    if (this[connection] != null)
                    {
                        ConnectionProperties Properties = ((ConnectionProperties)this[connection]);
                        Properties.AutoCommit = boolean;
                        if (!boolean)
                        {
                            System.Data.Odbc.OdbcTransaction transaction = Properties.Transaction;
                            if (Properties.TransactionLevel == 0)
                            {
                                transaction = connection.BeginTransaction();
                            }
                            else
                            {
                                transaction = connection.BeginTransaction(Properties.TransactionLevel);
                            }
                        }
                    }
                    else
                    {
                        ConnectionProperties TempProp = new ConnectionProperties();
                        TempProp.AutoCommit = boolean;
                        TempProp.TransactionLevel = 0;
                        if (boolean)
                            TempProp.Transaction = connection.BeginTransaction();
                        Add(connection, TempProp);
                    }
                }

                public System.Data.Odbc.OdbcCommand PrepareStatement(System.Data.Odbc.OdbcConnection connection, string sql)
                {
                    System.Data.Odbc.OdbcCommand command = this.CreateStatement(connection);
                    command.CommandText = sql;
                    return command;
                }

                public System.Data.Odbc.OdbcCommand PrepareCall(System.Data.Odbc.OdbcConnection connection, string sql)
                {
                    System.Data.Odbc.OdbcCommand command = this.CreateStatement(connection);
                    command.CommandText = sql;
                    return command;
                }

                public void SetTransactionIsolation(System.Data.Odbc.OdbcConnection connection, int level)
                {
                    if (this[connection] != null)
                    {
                        ConnectionProperties Properties = ((ConnectionProperties)this[connection]);
                        Properties.TransactionLevel = (System.Data.IsolationLevel)level;
                    }
                    else
                    {
                        ConnectionProperties TempProp = new ConnectionProperties();
                        TempProp.AutoCommit = false;
                        TempProp.TransactionLevel = (System.Data.IsolationLevel)level;
                        Add(connection, TempProp);
                    }

                }

                public int GetTransactionIsolation(System.Data.Odbc.OdbcConnection connection)
                {
                    if (this[connection] != null)
                    {
                        ConnectionProperties Properties = ((ConnectionProperties)this[connection]);
                        if (Properties.TransactionLevel != 0)
                            return (int)Properties.TransactionLevel;
                        else
                            return 2;
                    }
                    else
                        return 2;
                }

                public bool GetAutoCommit(System.Data.Odbc.OdbcConnection connection)
                {
                    if (this[connection] != null)
                    {
                        return ((ConnectionProperties)this[connection]).AutoCommit;
                    }
                    else
                        return false;
                }

                /// <summary>
                /// Sets the value of a parameter using any permitted object.  The given argument object will be converted to the
                /// corresponding SQL type before being sent to the database
                /// </summary>
                /// <param name="command">Command object to be changed</param>
                /// <param name="parameterIndex">One-based Index of the parameter to be set</param>
                /// <param name="parameter">The object containing the input parameter value</param>
                public void SetValue(System.Data.Odbc.OdbcCommand command, int parameterIndex, object parameter)
                {
                    if (command.Parameters.Count < parameterIndex)
                    {
                        command.Parameters.Add(command.CreateParameter());
                    }
                    command.Parameters[parameterIndex - 1].Value = parameter;
                }


                /// <summary>
                /// Sets a parameter to SQL NULL
                /// </summary>
                /// <param name="command">Command object to be changed</param>
                /// <param name="parameterIndex">One-based Index of the parameter to be set</param>
                /// <param name="targetSqlType">The SQL type to be sent to the database</param>
                public void SetNull(System.Data.Odbc.OdbcCommand command, int parameterIndex, int sqlType)
                {
                    if (command.Parameters.Count < parameterIndex)
                    {
                        command.Parameters.Add(command.CreateParameter());
                    }
                    command.Parameters[parameterIndex - 1].Value = System.Convert.DBNull;
                    command.Parameters[parameterIndex - 1].OdbcType = (System.Data.Odbc.OdbcType)sqlType;
                }
                /// <summary>
                /// Sets the value of a parameter using an object.  The given argument object will be converted to the
                /// corresponding SQL type before being sent to the database
                /// </summary>
                /// <param name="command">Command object to be changed</param>
                /// <param name="parameterIndex">One-based Index of the parameter to be set</param>
                /// <param name="parameter">The object containing the input parameter value</param>
                /// <param name="targetSqlType">The SQL type to be sent to the database</param>
                public void SetObject(System.Data.Odbc.OdbcCommand command, int parameterIndex, object parameter, int targetSqlType)
                {
                    if (command.Parameters.Count < parameterIndex)
                    {
                        command.Parameters.Add(command.CreateParameter());
                    }
                    command.Parameters[parameterIndex - 1].Value = parameter;
                    command.Parameters[parameterIndex - 1].OdbcType = (System.Data.Odbc.OdbcType)targetSqlType;
                }

                /// <summary>
                /// Sets the value of a parameter using an object.  The given argument object will be converted to the
                /// corresponding SQL type before being sent to the database
                /// </summary>
                /// <param name="command">Command object to be changed</param>
                /// <param name="parameterIndex">One-based Index of the parameter to be set</param>
                /// <param name="parameter">The object containing the input parameter value</param>
                public void SetObject(System.Data.Odbc.OdbcCommand command, int parameterIndex, object parameter)
                {
                    if (command.Parameters.Count < parameterIndex)
                    {
                        command.Parameters.Add(command.CreateParameter());
                    }
                    command.Parameters[parameterIndex - 1].Value = parameter;
                }

                class ConnectionProperties
                {
                    public bool AutoCommit;
                    public System.Data.Odbc.OdbcTransaction Transaction;
                    public System.Data.IsolationLevel TransactionLevel;
                }
            }
        }

        /*******************************/
        public class DateTimeFormatManager
        {
            static public DateTimeFormatHashTable manager = new DateTimeFormatHashTable();

            public class DateTimeFormatHashTable : System.Collections.Hashtable
            {
                public void SetDateFormatPattern(System.Globalization.DateTimeFormatInfo format, System.String newPattern)
                {
                    if (this[format] != null)
                        ((DateTimeFormatProperties)this[format]).DateFormatPattern = newPattern;
                    else
                    {
                        DateTimeFormatProperties tempProps = new DateTimeFormatProperties();
                        tempProps.DateFormatPattern = newPattern;
                        Add(format, tempProps);
                    }
                }

                public string GetDateFormatPattern(System.Globalization.DateTimeFormatInfo format)
                {
                    if (this[format] == null)
                        return "d-MMM-yy";
                    else
                        return ((DateTimeFormatProperties)this[format]).DateFormatPattern;
                }

                public void SetTimeFormatPattern(System.Globalization.DateTimeFormatInfo format, System.String newPattern)
                {
                    if (this[format] != null)
                        ((DateTimeFormatProperties)this[format]).TimeFormatPattern = newPattern;
                    else
                    {
                        DateTimeFormatProperties tempProps = new DateTimeFormatProperties();
                        tempProps.TimeFormatPattern = newPattern;
                        Add(format, tempProps);
                    }
                }

                public string GetTimeFormatPattern(System.Globalization.DateTimeFormatInfo format)
                {
                    if (this[format] == null)
                        return "h:mm:ss tt";
                    else
                        return ((DateTimeFormatProperties)this[format]).TimeFormatPattern;
                }

                class DateTimeFormatProperties
                {
                    public string DateFormatPattern = "d-MMM-yy";
                    public string TimeFormatPattern = "h:mm:ss tt";
                }
            }
        }

        /*******************************/
        public static string FormatDateTime(System.Globalization.DateTimeFormatInfo format, System.DateTime date)
        {
            string timePattern = DateTimeFormatManager.manager.GetTimeFormatPattern(format);
            string datePattern = DateTimeFormatManager.manager.GetDateFormatPattern(format);
            return date.ToString(datePattern + " " + timePattern, format);
        }

        /*******************************/
        public class RandomAccessFileSupport
        {
            public static System.IO.FileStream CreateRandomAccessFile(string fileName, string mode)
            {
                System.IO.FileStream newFile = null;

                if (mode.CompareTo("rw") == 0)
                    newFile = new System.IO.FileStream(fileName, System.IO.FileMode.OpenOrCreate, System.IO.FileAccess.ReadWrite);
                else if (mode.CompareTo("r") == 0)
                    newFile = new System.IO.FileStream(fileName, System.IO.FileMode.Open, System.IO.FileAccess.Read);
                else
                    throw new System.ArgumentException();

                return newFile;
            }

            public static System.IO.FileStream CreateRandomAccessFile(System.IO.FileInfo fileName, string mode)
            {
                return CreateRandomAccessFile(fileName.FullName, mode);
            }

            public static void WriteBytes(string data, System.IO.FileStream fileStream)
            {
                int index = 0;
                int length = data.Length;

                while (index < length)
                    fileStream.WriteByte((byte)data[index++]);
            }

            public static void WriteChars(string data, System.IO.FileStream fileStream)
            {
                WriteBytes(data, fileStream);
            }

            public static void WriteRandomFile(sbyte[] sByteArray, System.IO.FileStream fileStream)
            {
                byte[] byteArray = ToByteArray(sByteArray);
                fileStream.Write(byteArray, 0, byteArray.Length);
            }
        }

        /*******************************/
        public class Tokenizer
        {
            private System.Collections.ArrayList elements;
            private string source;
            //The tokenizer uses the default delimiter set: the space character, the tab character, the newline character, and the carriage-return character
            private string delimiters = " \t\n\r";

            public Tokenizer(string source)
            {
                this.elements = new System.Collections.ArrayList();
                this.elements.AddRange(source.Split(this.delimiters.ToCharArray()));
                this.RemoveEmptyStrings();
                this.source = source;
            }

            public Tokenizer(string source, string delimiters)
            {
                this.elements = new System.Collections.ArrayList();
                this.delimiters = delimiters;
                this.elements.AddRange(source.Split(this.delimiters.ToCharArray()));
                this.RemoveEmptyStrings();
                this.source = source;
            }

            public int Count
            {
                get
                {
                    return (this.elements.Count);
                }
            }

            public bool HasMoreTokens()
            {
                return (this.elements.Count > 0);
            }

            public string NextToken()
            {
                string result;
                if (source == "") throw new System.Exception();
                else
                {
                    this.elements = new System.Collections.ArrayList();
                    this.elements.AddRange(this.source.Split(delimiters.ToCharArray()));
                    RemoveEmptyStrings();
                    result = (string)this.elements[0];
                    this.elements.RemoveAt(0);
                    this.source = this.source.Remove(this.source.IndexOf(result), result.Length);
                    this.source = this.source.TrimStart(this.delimiters.ToCharArray());
                    return result;
                }
            }

            public string NextToken(string delimiters)
            {
                this.delimiters = delimiters;
                return NextToken();
            }

            private void RemoveEmptyStrings()
            {
                //VJ++ does not treat empty strings as tokens
                for (int index = 0; index < this.elements.Count; index++)
                    if ((string)this.elements[index] == "")
                    {
                        this.elements.RemoveAt(index);
                        index--;
                    }
            }
        }

        /*******************************/
        /// <summary>
        /// Converts an array of sbytes to an array of bytes
        /// </summary>
        /// <param name="sbyteArray">The array of sbytes to be converted</param>
        /// <returns>The new array of bytes</returns>
        public static byte[] ToByteArray(sbyte[] sbyteArray)
        {
            byte[] byteArray = new byte[sbyteArray.Length];
            for (int index = 0; index < sbyteArray.Length; index++)
                byteArray[index] = (byte)sbyteArray[index];
            return byteArray;
        }

        /// <summary>
        /// Converts a string to an array of bytes
        /// </summary>
        /// <param name="sourceString">The string to be converted</param>
        /// <returns>The new array of bytes</returns>
        public static byte[] ToByteArray(string sourceString)
        {
            byte[] byteArray = new byte[sourceString.Length];
            for (int index = 0; index < sourceString.Length; index++)
                byteArray[index] = (byte)sourceString[index];
            return byteArray;
        }

        /*******************************/
        public class CalendarManager
        {
            public const int YEAR = 0;
            public const int MONTH = 1;
            public const int DATE = 2;
            public const int HOUR = 3;
            public const int MINUTE = 4;
            public const int SECOND = 5;
            public const int MILLISECOND = 6;
            public const int DAY_OF_MONTH = 7;
            public const int HOUR_OF_DAY = 8;

            static public CalendarHashTable manager = new CalendarHashTable();

            public class CalendarHashTable : System.Collections.Hashtable
            {
                public System.DateTime GetDateTime(System.Globalization.Calendar calendar)
                {
                    if (this[calendar] != null)
                        return ((CalendarProperties)this[calendar]).dateTime;
                    else
                    {
                        CalendarProperties tempProps = new CalendarProperties();
                        tempProps.dateTime = System.DateTime.Now;
                        this.Add(calendar, tempProps);
                        return this.GetDateTime(calendar);
                    }
                }
                public void SetDateTime(System.Globalization.Calendar calendar, System.DateTime date)
                {
                    if (this[calendar] != null)
                    {
                        ((CalendarProperties)this[calendar]).dateTime = date;
                    }
                    else
                    {
                        CalendarProperties tempProps = new CalendarProperties();
                        tempProps.dateTime = date;
                        this.Add(calendar, tempProps);
                    }
                }
                public void Set(System.Globalization.Calendar calendar, int field, int fieldValue)
                {
                    if (this[calendar] != null)
                    {
                        System.DateTime tempDate = ((CalendarProperties)this[calendar]).dateTime;
                        switch (field)
                        {
                            case CalendarManager.DATE:
                                tempDate = tempDate.AddDays(fieldValue - tempDate.Day);
                                break;
                            case CalendarManager.HOUR:
                                tempDate = tempDate.AddHours(fieldValue - tempDate.Hour);
                                break;
                            case CalendarManager.MILLISECOND:
                                tempDate = tempDate.AddMilliseconds(fieldValue - tempDate.Millisecond);
                                break;
                            case CalendarManager.MINUTE:
                                tempDate = tempDate.AddMinutes(fieldValue - tempDate.Minute);
                                break;
                            case CalendarManager.MONTH:
                                //Month value is 0-based. e.g., 0 for January
                                tempDate = tempDate.AddMonths(fieldValue - (tempDate.Month + 1));
                                break;
                            case CalendarManager.SECOND:
                                tempDate = tempDate.AddSeconds(fieldValue - tempDate.Second);
                                break;
                            case CalendarManager.YEAR:
                                tempDate = tempDate.AddYears(fieldValue - tempDate.Year);
                                break;
                            case CalendarManager.DAY_OF_MONTH:
                                tempDate = tempDate.AddDays(fieldValue - tempDate.Day);
                                break;
                            case CalendarManager.HOUR_OF_DAY:
                                tempDate = tempDate.AddHours(fieldValue - tempDate.Hour);
                                break;

                            default:
                                break;
                        }
                        ((CalendarProperties)this[calendar]).dateTime = tempDate;
                    }
                    else
                    {
                        CalendarProperties tempProps = new CalendarProperties();
                        tempProps.dateTime = System.DateTime.Now;
                        this.Add(calendar, tempProps);
                        this.Set(calendar, field, fieldValue);
                    }
                }

                public void Set(System.Globalization.Calendar calendar, int year, int month, int day)
                {
                    if (this[calendar] != null)
                    {
                        this.Set(calendar, CalendarManager.YEAR, year);
                        this.Set(calendar, CalendarManager.MONTH, month);
                        this.Set(calendar, CalendarManager.DATE, day);
                    }
                    else
                    {
                        CalendarProperties tempProps = new CalendarProperties();
                        //Month value is 0-based. e.g., 0 for January
                        tempProps.dateTime = new System.DateTime(year, month + 1, day);
                        this.Add(calendar, tempProps);
                    }
                }

                public void Set(System.Globalization.Calendar calendar, int year, int month, int day, int hour, int minute)
                {
                    if (this[calendar] != null)
                    {
                        this.Set(calendar, CalendarManager.YEAR, year);
                        this.Set(calendar, CalendarManager.MONTH, month);
                        this.Set(calendar, CalendarManager.DATE, day);
                        this.Set(calendar, CalendarManager.HOUR, hour);
                        this.Set(calendar, CalendarManager.MINUTE, minute);
                    }
                    else
                    {
                        CalendarProperties tempProps = new CalendarProperties();
                        //Month value is 0-based. e.g., 0 for January
                        tempProps.dateTime = new System.DateTime(year, month + 1, day, hour, minute, 0);
                        this.Add(calendar, tempProps);
                    }
                }

                public void Set(System.Globalization.Calendar calendar, int year, int month, int day, int hour, int minute, int second)
                {
                    if (this[calendar] != null)
                    {
                        this.Set(calendar, CalendarManager.YEAR, year);
                        this.Set(calendar, CalendarManager.MONTH, month);
                        this.Set(calendar, CalendarManager.DATE, day);
                        this.Set(calendar, CalendarManager.HOUR, hour);
                        this.Set(calendar, CalendarManager.MINUTE, minute);
                        this.Set(calendar, CalendarManager.SECOND, second);
                    }
                    else
                    {
                        CalendarProperties tempProps = new CalendarProperties();
                        //Month value is 0-based. e.g., 0 for January
                        tempProps.dateTime = new System.DateTime(year, month + 1, day, hour, minute, second);
                        this.Add(calendar, tempProps);
                    }
                }

                public int Get(System.Globalization.Calendar calendar, int field)
                {
                    if (this[calendar] != null)
                    {
                        switch (field)
                        {
                            case CalendarManager.DATE:
                                return ((CalendarProperties)this[calendar]).dateTime.Day;
                            case CalendarManager.HOUR:
                                int tempHour = ((CalendarProperties)this[calendar]).dateTime.Hour;
                                return tempHour > 12 ? tempHour - 12 : tempHour;

                            case CalendarManager.MILLISECOND:
                                return ((CalendarProperties)this[calendar]).dateTime.Millisecond;
                            case CalendarManager.MINUTE:
                                return ((CalendarProperties)this[calendar]).dateTime.Minute;
                            case CalendarManager.MONTH:
                                //Month value is 0-based. e.g., 0 for January
                                return ((CalendarProperties)this[calendar]).dateTime.Month - 1;
                            case CalendarManager.SECOND:
                                return ((CalendarProperties)this[calendar]).dateTime.Second;
                            case CalendarManager.YEAR:
                                return ((CalendarProperties)this[calendar]).dateTime.Year;
                            case CalendarManager.DAY_OF_MONTH:
                                return ((CalendarProperties)this[calendar]).dateTime.Day;
                            case CalendarManager.HOUR_OF_DAY:
                                return ((CalendarProperties)this[calendar]).dateTime.Hour;

                            default:
                                return 0;
                        }
                    }
                    else
                    {
                        CalendarProperties tempProps = new CalendarProperties();
                        tempProps.dateTime = System.DateTime.Now;
                        this.Add(calendar, tempProps);
                        return this.Get(calendar, field);
                    }
                }

                public void SetTimeInMilliseconds(System.Globalization.Calendar calendar, long milliseconds)
                {
                    if (this[calendar] != null)
                    {
                        ((CalendarProperties)this[calendar]).dateTime = new System.DateTime(milliseconds);
                    }
                    else
                    {
                        CalendarProperties tempProps = new CalendarProperties();
                        tempProps.dateTime = new System.DateTime(System.TimeSpan.TicksPerMillisecond * milliseconds);
                        this.Add(calendar, tempProps);
                    }
                }

                public System.DayOfWeek GetFirstDayOfWeek(System.Globalization.Calendar calendar)
                {
                    if (this[calendar] != null && ((CalendarProperties)this[calendar]).dateTimeFormat != null)
                    {
                        return ((CalendarProperties)this[calendar]).dateTimeFormat.FirstDayOfWeek;
                    }
                    else
                    {
                        CalendarProperties tempProps = new CalendarProperties();
                        tempProps.dateTimeFormat = new System.Globalization.DateTimeFormatInfo();
                        tempProps.dateTimeFormat.FirstDayOfWeek = System.DayOfWeek.Sunday;
                        this.Add(calendar, tempProps);
                        return this.GetFirstDayOfWeek(calendar);
                    }
                }

                public void SetFirstDayOfWeek(System.Globalization.Calendar calendar, System.DayOfWeek firstDayOfWeek)
                {
                    if (this[calendar] != null && ((CalendarProperties)this[calendar]).dateTimeFormat != null)
                    {
                        ((CalendarProperties)this[calendar]).dateTimeFormat.FirstDayOfWeek = firstDayOfWeek;
                    }
                    else
                    {
                        CalendarProperties tempProps = new CalendarProperties();
                        tempProps.dateTimeFormat = new System.Globalization.DateTimeFormatInfo();
                        this.Add(calendar, tempProps);
                        this.SetFirstDayOfWeek(calendar, firstDayOfWeek);
                    }
                }

                public void Clear(System.Globalization.Calendar calendar)
                {
                    if (this[calendar] != null)
                        this.Remove(calendar);
                }

                public void Clear(System.Globalization.Calendar calendar, int field)
                {
                    if (this[calendar] != null)
                        this.Remove(calendar);
                    else
                        this.Set(calendar, field, 0);
                }

                class CalendarProperties
                {
                    public System.DateTime dateTime;
                    public System.Globalization.DateTimeFormatInfo dateTimeFormat;
                }
            }
        }

    }
}