using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinFormsApp1
{
    internal class Logger
    {
        string pathSqlConnection = @"c:\temp\sqlConnection.txt";

        DateTime dateTime = DateTime.Now;

        public Logger()
        {
        }

        public void WriteLog(string textLog, string path)
        {
                File.AppendAllText(path, $"\r\n{dateTime} - {textLog}");
        }

        public void WriteLogSql(string textLog)
        {
                File.AppendAllText(pathSqlConnection, $"\r\n{dateTime} - {textLog}");
        }
    }
}
