using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Persistance
{
    public class Dates
    {
        public int[] GetNoewPersianDate()
        {
            int[] datep = new int[3];
            PersianCalendar persianCalandar = new PersianCalendar();
            DateTime dateTime = DateTime.Now;
            datep[0] = persianCalandar.GetYear(dateTime);//year
            datep[1] = persianCalandar.GetMonth(dateTime);//month
            datep[2] = persianCalandar.GetDayOfMonth(dateTime);//day

            return datep;
        }

        public List<int> GetDaysInMonthPersian(int Year,int Month)
        {
            PersianCalendar persianCalandar = new PersianCalendar();
            var daylist = Enumerable.Range(1, persianCalandar.GetDaysInMonth(Year, Month)).Select(day => day).ToList();
            return daylist;
        }

        public string GetNoewPersianDateString()
        {
            int[] datep = new int[3];
            PersianCalendar persianCalandar = new PersianCalendar();
            DateTime dateTime = DateTime.Now;
            datep[0] = persianCalandar.GetYear(dateTime);//year
            datep[1] = persianCalandar.GetMonth(dateTime);//month
            datep[2] = persianCalandar.GetDayOfMonth(dateTime);//day

            return $"{datep[0].ToString()}/{datep[1].ToString()}/{datep[2].ToString()}";
        }

        public long GetNoewDateTimeUnix()
        {
            return (long)DateTime.UtcNow.Subtract(new DateTime(1970, 1, 1)).TotalSeconds;
        }

        public long GetNoewDateTimeUnixDay()
        {
            return (long)DateTime.UtcNow.Subtract(new DateTime(1970, 1, 1)).TotalDays;
        }

        public long GetNoewDateTimeUnixByDay()
        {
            return (long)DateTime.UtcNow.Subtract(new DateTime(1970, 1, 1)).TotalDays;
        }

        public long GetNoewDateTimeUnixByDay(long unixTimeStamp)
        {
            DateTime dateTime = new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc);
            dateTime = dateTime.AddSeconds(unixTimeStamp).ToLocalTime();
            return (long)dateTime.Subtract(new DateTime(1970, 1, 1)).TotalDays;
        }

        public DateTime UnixTimeStampToDateTime(long unixTimeStamp)
        {
            DateTime dateTime = new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc);
            dateTime = dateTime.AddSeconds(unixTimeStamp).ToLocalTime();
            return dateTime;
        }

        public string UnixTimeStampToPersianDateTime(long unixTimeStamp)
        {
            DateTime dateTime = new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc);
            dateTime = dateTime.AddSeconds(unixTimeStamp).ToLocalTime();
            return ConvertDateToPersianDatetime(dateTime);
        }

        public string ConvertDateToPersian(DateTime dateTime)
        {
            PersianCalendar pc = new PersianCalendar();
            return string.Format("{0}/{1}/{2}", pc.GetYear(dateTime), pc.GetMonth(dateTime), pc.GetDayOfMonth(dateTime));
        }

        public string ConvertDateToPersianDatetime(DateTime dateTime)
        {
            PersianCalendar pc = new PersianCalendar();
            return string.Format("{0}/{1}/{2} {3}:{4}", pc.GetYear(dateTime), pc.GetMonth(dateTime), pc.GetDayOfMonth(dateTime), pc.GetHour(dateTime), pc.GetMinute(dateTime));
        }

        public DateTime ConvertStringTODateTime(string date)
        {
            return DateTime.Parse(date);
        }



        public long ConvertDateTimeToUnixDay(DateTime dateTime)
        {
            var dateWithOffset = new DateTimeOffset(dateTime).ToUniversalTime();
            return (long)dateWithOffset.Subtract(new DateTime(1970, 1, 1)).TotalDays;
        }

        public DateTime ConvertPersianDateToMiladi(int Year, int Month, int Day)
        {
            PersianCalendar pc = new PersianCalendar();
            DateTime dt = new DateTime(Year, Month, Day, pc);
            return dt;
        }

        public DateTime ConvertPersianDateToMiladi(string Date)
        {
            int[] datep = new int[3];
            datep[0] = int.Parse(Date.Split("/")[0]);
            datep[1] = int.Parse(Date.Split("/")[1]);
            datep[2] = int.Parse(Date.Split("/")[2]);

            return ConvertPersianDateToMiladi(datep[0], datep[1], datep[2]);
        }

        public long ConvertPersianDateToUnixTimeDay(int Year, int Month, int Day)
        {
            PersianCalendar pc = new PersianCalendar();
            DateTime dt = new DateTime(Year, Month, Day, pc);
            return ConvertDateTimeToUnixDay(dt);
        }

        public int[] ConvertDateToPersian(string date)
        {
            int[] datep = new int[3];
            DateTime dateTime = DateTime.Parse(date);
            PersianCalendar pc = new PersianCalendar();
            datep[0] = pc.GetYear(dateTime);//year
            datep[1] = pc.GetMonth(dateTime);//month
            datep[2] = pc.GetDayOfMonth(dateTime);//day

            return datep;
        }

        public long BetweenDateCountDay(DateTime date1,DateTime date2)
        {
            long U1 = ConvertDateTimeToUnixDay(date1);
            long U2 = ConvertDateTimeToUnixDay(date2);
            return U2 - U1;
        }

    }
}
