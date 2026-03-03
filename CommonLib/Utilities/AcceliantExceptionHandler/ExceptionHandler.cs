using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Diagnostics;

namespace Acceliant.ExceptionHandler
{
    public class AccExceptionHandler
    {
        /// <summary>
        /// Method to Handle the inner exception
        /// </summary>
        /// <param name="ex">Excetpion</param>
        /// <returns>Custom error message</returns>
        public static string HandleException(Exception ex)
        {
            string strException = string.Empty;
            if (ex is System.Threading.ThreadAbortException)
            {
                strException = string.Empty;
                return strException;
            }
            if (ex is ArrayTypeMismatchException)
                strException = "Array type mismatch exception occured. ";
            else if (ex is DivideByZeroException)
                strException = "Divison by zero exception occured. ";
            else if (ex is IndexOutOfRangeException)
                strException = "Index outside the bounds exception occured. ";
            else if (ex is InvalidCastException)
                strException = "Invalid casting exception occured. ";
            else if (ex is NullReferenceException)
                strException = "Null pointer reference exception occured. ";
            else if (ex is OutOfMemoryException)
            {
                strException = "Out of memory exception occured. ";
                System.GC.Collect();
                System.GC.WaitForFullGCComplete();
            }
            else if (ex is OverflowException)
                strException = "Arithmetic overflow exception occured. ";
            else if (ex is StackOverflowException)
                strException = "Stack overflow exception occured. ";
            else if (ex is TypeInitializationException)
                strException = "Type initialization exception occured. ";
            else if (ex is FormatException)
                strException = "Formatting exception occured. ";
            else if (ex is AccessViolationException)
                strException = "Access violation exception occured. ";
            else if (ex is UnauthorizedAccessException)
                strException = "Unauhtorized file access exception occured. ";
            else if (ex is ArgumentException)
                strException = "Argument initialization related exception occured. ";
            else
                strException = "Exception occured. ";
            //Appending with custom framed exception
            strException += GetStackTraceInformation(ex);
            strException += "Exception Message: " + ex.Message;

            return strException;
            
        }

        /// <summary>
        /// Getting Stack information and framing the custom exception
        /// </summary>
        /// <param name="ex">Exception</param>
        /// <returns></returns>
        private static string GetStackTraceInformation(Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            var frame = st.GetFrame(st.FrameCount - 1);
            var filename = frame.GetFileName();
            var methodname = frame.GetMethod();
            var line = frame.GetFileLineNumber();
            var column = frame.GetFileColumnNumber();
            string strErrorMessage = "Source of Error :-  FILE - " + filename + " :: METHOD - " + methodname + " :: LINE - " + line + " :: Column - " + column + ". ";
            return strErrorMessage;

        }

    }
}
