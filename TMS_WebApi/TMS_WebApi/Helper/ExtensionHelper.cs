


//using Newtonsoft.Json;

using System.Data;
using System.Reflection;

namespace TMSWebAPI.Helper
{
    public static class ExtensionHelper
    {
        public static string ToDisplayDate(this DateTime dt)
        {
            return dt.ToString("dd MMM yyyy");
        }

        public static string ToDisplayDate(this DateTime? dt)
        {
            string str;
            if (!dt.HasValue)
            {
                str = "";
            }
            else
            {
                DateTime? nullable = dt;
                DateTime dateTime = new DateTime(1900, 1, 1);
                str = (!nullable.HasValue ? 1 : (nullable.GetValueOrDefault() != dateTime ? 1 : 0)) != 0 ? Convert.ToDateTime((object)dt).ToString("dd MMM yyyy") : "";
            }
            return str;
        }

        public static string ToDisplayDateTime(this DateTime dt)
        {
            return dt.ToString("dd MMM yyyy HH:mm");
        }

        public static string ToDisplayDateTime(this DateTime? dt)
        {
            string str;
            if (!dt.HasValue)
            {
                str = "";
            }
            else
            {
                DateTime? nullable = dt;
                DateTime dateTime = new DateTime(1900, 1, 1);
                str = (!nullable.HasValue ? 1 : (nullable.GetValueOrDefault() != dateTime ? 1 : 0)) != 0 ? Convert.ToDateTime((object)dt).ToString("dd MMM yyyy HH:mm") : "";
            }
            return str;
        }

        public static string ConvertToString(this object obj)
        {
            return Convert.ToString(obj).Trim();
        }

        public static byte ConvertToByte(this object obj)
        {
            byte num;
            try
            {
                byte result;
                if (obj == null)
                    result = (byte)0;
                else
                    byte.TryParse(obj.ToString(), out result);
                num = result;
            }
            catch
            {
                num = (byte)0;
            }
            return num;
        }

        public static short ConvertToShort(this object obj)
        {
            short num;
            try
            {
                num = Convert.ToInt16(obj);
            }
            catch
            {
                num = (short)0;
            }
            return num;
        }

        public static int ConvertToInt(this object obj)
        {
            int num;
            try
            {
                num = Convert.ToInt32(obj);
            }
            catch
            {
                num = 0;
            }
            return num;
        }

        public static long ConvertToLong(this object obj)
        {
            long num;
            try
            {
                num = Convert.ToInt64(obj);
            }
            catch
            {
                num = 0L;
            }
            return num;
        }

        public static Decimal ConvertToDecimal(this object obj)
        {
            Decimal num;
            try
            {
                num = Convert.ToDecimal(obj);
            }
            catch (Exception ex)
            {
                num = new Decimal(0);
            }
            return num;
        }

        public static double ConvertToDouble(this object obj)
        {
            double num;
            try
            {
                num = Convert.ToDouble(obj);
            }
            catch (Exception ex)
            {
                num = 0.0;
            }
            return num;
        }

        public static float ConvertToFloat(this object obj)
        {
            float num;
            try
            {
                float result;
                float.TryParse(obj.ToString(), out result);
                num = result;
            }
            catch (Exception ex)
            {
                num = 0.0f;
            }
            return num;
        }

        public static bool ConvertToBool(this object obj)
        {
            bool flag;
            try
            {
                flag = Convert.ToBoolean(obj);
            }
            catch (Exception ex)
            {
                flag = false;
            }
            return flag;
        }

        public static DateTime ConvertToDateTime(this object obj)
        {
            DateTime now;
            try
            {
                DateTime result;
                if (DateTime.TryParse((obj ?? (object)"").ToString(), out result))
                    return result;
                return DateTime.Now;
            }
            catch (Exception ex)
            {
                now = DateTime.Now;
            }
            return now;
        }

        public static DateTime? ConvertToNullableDateTime(this DateTime dt)
        {
            if (dt == DateTime.MinValue)
                return new DateTime?();
            return new DateTime?(dt);
        }

        //public static string AbsoluteAction(
        //  this UrlHelper url,
        //  string actionName,
        //  string controllerName,
        //  object routeValues = null)
        //{
        //    string scheme = url.RequestContext.HttpContext.Request.Url.Scheme;
        //    return url.Action(actionName, controllerName, routeValues, scheme);
        //}

        //public static T CopyPropertiesJson<T>(object source)
        //{
        //    return JsonConvert.DeserializeObject<T>(JsonConvert.SerializeObject(source));
        //}

        public static T CloneData<T>(object source)
        {
            T instance = (T)Activator.CreateInstance(typeof(T));
            Type type1 = source.GetType();
            Type type2 = instance.GetType();
            foreach (PropertyInfo property1 in type1.GetProperties(BindingFlags.Instance | BindingFlags.Public))
            {
                try
                {
                    PropertyInfo property2 = type2.GetProperty(property1.Name, BindingFlags.Instance | BindingFlags.Public);
                    if (property2 != (PropertyInfo)null)
                        property2.SetValue((object)instance, property1.GetValue(source));
                }
                catch (ArgumentException ex)
                {
                    if (!string.IsNullOrEmpty(ex.Message))
                        ;
                }
                catch (Exception ex)
                {
                    if (!string.IsNullOrEmpty(ex.Message))
                        return default(T);
                }
            }
            return instance;
        }

        public static IEnumerable<TA> Except<TA, TB, TK>(
          this IEnumerable<TA> a,
          IEnumerable<TB> b,
          Func<TA, TK> selectKeyA,
          Func<TB, TK> selectKeyB,
          IEqualityComparer<TK> comparer = null)
        {
            return a.Where<TA>((Func<TA, bool>)(aItem => !b.Select<TB, TK>((Func<TB, TK>)(bItem => selectKeyB(bItem))).Contains<TK>(selectKeyA(aItem), comparer)));
        }

     
        public static DateTime ToDateTime(this string datetime, char dateSpliter = '/', char timeSpliter = ':', char millisecondSpliter = ',')
        {
            try
            {
                datetime = datetime.Trim();
                datetime = datetime.Replace("  ", " ");
                string[] body = datetime.Split(' ');
                string[] date = body[0].Split(dateSpliter);
                int year = Convert.ToInt16(date[2]);
                int month = Convert.ToInt16(date[1]);
                int day = Convert.ToInt16(date[0]);
                int hour = 0, minute = 0, second = 0, millisecond = 0;
                if (body.Length == 2)
                {
                    string[] tpart = body[1].Split(millisecondSpliter);
                    string[] time = tpart[0].Split(timeSpliter);
                    hour = Convert.ToInt16(time[0]);
                    minute = Convert.ToInt16(time[1]);
                    if (time.Length == 3) second = Convert.ToInt16(time[2]);
                    if (tpart.Length == 2) millisecond = Convert.ToInt16(tpart[1]);
                }
                return new DateTime(year, month, day, hour, minute, second, millisecond);
            }
            catch
            {
                return new DateTime();
            }
        }
    }

}
