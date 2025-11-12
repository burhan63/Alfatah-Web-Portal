using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Web;
using System.Web.Mvc;

namespace Alfatah_Mart_Portal.Models
{
    public static class DataHelper
    {
        public static void ConvertDataRowToModel(object obj, DataTable dataTable, int rowIndex)
        {
            //指定行不存在
            if (dataTable.Rows.Count < (rowIndex + 1))
            {
                throw new Exception("指定行不存在!");
            }

            //DataTable列为空!
            if (dataTable.Columns.Count < 1)
            {
                throw new Exception("DataTable列为空!");
            }

            Type type = obj.GetType();
            PropertyInfo[] pInfos = type.GetProperties();

            try
            {
                for (int i = 0; i < dataTable.Columns.Count; i++)
                {
                    for (int j = 0; j < pInfos.Length; j++)
                    {

                        if (dataTable.Columns[i].ColumnName.ToLower() == pInfos[j].Name.ToLower())
                        {
                            PropertyInfo pInfo = type.GetProperty(pInfos[j].Name);

                            object colValue = dataTable.Rows[rowIndex][i];


                            if (!colValue.Equals(DBNull.Value))
                            {
                                if (pInfos[j].PropertyType.FullName == "System.String")
                                {
                                    pInfo.SetValue(obj, Convert.ToString(colValue), null);
                                }
                                else if (pInfos[j].PropertyType.FullName == "System.Int32")
                                {
                                    pInfo.SetValue(obj, Convert.ToInt32(colValue), null);
                                }
                                else if (pInfos[j].PropertyType.FullName == "System.Int64")
                                {
                                    pInfo.SetValue(obj, Convert.ToInt64(colValue), null);
                                }
                                else if (pInfos[j].PropertyType.FullName == "System.Single")
                                {
                                    pInfo.SetValue(obj, Convert.ToSingle(colValue), null);
                                }
                                else if (pInfos[j].PropertyType.FullName == "System.Double")
                                {
                                    pInfo.SetValue(obj, Convert.ToDouble(colValue), null);
                                }
                                else if (pInfos[j].PropertyType.FullName == "System.Decimal")
                                {
                                    pInfo.SetValue(obj, Convert.ToDecimal(colValue), null);
                                }
                                else if (pInfos[j].PropertyType.FullName == "System.Char")
                                {
                                    pInfo.SetValue(obj, Convert.ToChar(colValue), null);
                                }
                                else if (pInfos[j].PropertyType.FullName == "System.Boolean")
                                {
                                    if (colValue == "Y")
                                    {
                                        pInfo.SetValue(obj, Convert.ToBoolean(true), null);
                                    }
                                    else
                                    {
                                        pInfo.SetValue(obj, Convert.ToBoolean(false), null);
                                    }

                                }
                                else if (pInfos[j].PropertyType.FullName == "System.DateTime")
                                {
                                    pInfo.SetValue(obj, Convert.ToDateTime(colValue), null);
                                }

                                else if (pInfos[j].PropertyType.FullName == "System.Nullable`1[[System.DateTime, mscorlib, Version=2.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089]]")
                                {
                                    pInfo.SetValue(obj, Convert.ToDateTime(colValue), null);
                                }
                                else if (pInfos[j].PropertyType.FullName == "System.Nullable`1[[System.DateTime, mscorlib, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089]]")
                                {
                                    pInfo.SetValue(obj, Convert.ToDateTime(colValue), null);
                                }
                                else if (pInfos[j].PropertyType.FullName == "System.Nullable`1[[System.Int32, mscorlib, Version=2.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089]]")
                                {
                                    pInfo.SetValue(obj, Convert.ToInt32(colValue), null);
                                }
                                else if (pInfos[j].PropertyType.FullName == "System.Nullable`1[[System.Int32, mscorlib, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089]]")
                                {
                                    pInfo.SetValue(obj, Convert.ToInt32(colValue), null);
                                }
                                else if (pInfos[j].PropertyType.FullName == "System.Nullable`1[[System.Int64, mscorlib, Version=2.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089]]")
                                {
                                    pInfo.SetValue(obj, Convert.ToInt64(colValue), null);
                                }
                                else if (pInfos[j].PropertyType.FullName == "System.Nullable`1[[System.Int64, mscorlib, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089]]")
                                {
                                    pInfo.SetValue(obj, Convert.ToInt64(colValue), null);
                                }
                                else if (pInfos[j].PropertyType.FullName == "System.Nullable`1[[System.Decimal, mscorlib, Version=2.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089]]")
                                {
                                    pInfo.SetValue(obj, Convert.ToDecimal(colValue), null);
                                }
                                else if (pInfos[j].PropertyType.FullName == "System.Nullable`1[[System.Decimal, mscorlib, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089]]")
                                {
                                    pInfo.SetValue(obj, Convert.ToDecimal(colValue), null);
                                }
                                else
                                {
                                    throw new Exception("属性包含不支持的数据类型!");
                                }
                            }
                            else
                            {
                                pInfo.SetValue(obj, null, null);
                            }


                            break;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public static List<T> DataTableToList<T>(this DataTable table) where T : class, new()
        {
            try
            {
                List<T> list = new List<T>();

                for (int i = 0; i < table.AsEnumerable().Count(); i++)
                {
                    T obj = new T();
                    DataHelper.ConvertDataRowToModel(obj, table, i);

                    list.Add(obj);
                }

                return list;
            }
            catch
            {
                return null;
            }
        }
        public static System.Web.Mvc.SelectList DT2SelectList(DataTable dt, string valueField, string textField)
        {
            if (dt == null || valueField == null || valueField.Trim().Length == 0
                || textField == null || textField.Trim().Length == 0)
                return null;

            List<SelectListItem> listName = new List<SelectListItem>();
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                listName.Add(new SelectListItem { Value = dt.Rows[i][valueField].ToString(), Text = dt.Rows[i][textField].ToString() });
            }
            return new System.Web.Mvc.SelectList(listName, "Value", "Text");
        }
        public static System.Web.Mvc.SelectList DT2SelectListWithDashes(DataTable dt, string valueField, string textField)
        {
            if (dt == null || valueField == null || valueField.Trim().Length == 0
                || textField == null || textField.Trim().Length == 0)
                return null;

            List<SelectListItem> listName = new List<SelectListItem>();
            listName.Add(new SelectListItem { Value = "0", Text = "-----" });
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                listName.Add(new SelectListItem { Value = dt.Rows[i][valueField].ToString(), Text = dt.Rows[i][textField].ToString() });
            }
            return new System.Web.Mvc.SelectList(listName, "Value", "Text");
        }
        public static System.Web.Mvc.SelectList DT2SelectListWithSpace(DataTable dt, string valueField, string textField)
        {
            if (dt == null || valueField == null || valueField.Trim().Length == 0
                || textField == null || textField.Trim().Length == 0)
                return null;

            List<SelectListItem> listName = new List<SelectListItem>();
            listName.Add(new SelectListItem { Value = " ", Text = "Select" });
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                listName.Add(new SelectListItem { Value = dt.Rows[i][valueField].ToString(), Text = dt.Rows[i][textField].ToString() });
            }
            return new System.Web.Mvc.SelectList(listName, "Value", "Text");
        }
        public static System.Web.Mvc.SelectList DT2SelectListSpaceWithAll(DataTable dt, string valueField, string textField)
        {
            if (dt == null || valueField == null || valueField.Trim().Length == 0
                || textField == null || textField.Trim().Length == 0)
                return null;

            List<SelectListItem> listName = new List<SelectListItem>();
            listName.Add(new SelectListItem { Value = " ", Text = "ALL" });
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                listName.Add(new SelectListItem { Value = dt.Rows[i][valueField].ToString(), Text = dt.Rows[i][textField].ToString() });
            }
            return new System.Web.Mvc.SelectList(listName, "Value", "Text");
        }
        public static System.Web.Mvc.SelectList DT2SelectListWithPlaceHolder(DataTable dt, string valueField, string textField)
        {
            if (dt == null || valueField == null || valueField.Trim().Length == 0
                || textField == null || textField.Trim().Length == 0)
                return null;

            List<SelectListItem> listName = new List<SelectListItem>();
            listName.Add(new SelectListItem { Value = "00", Text = "Select" });
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                listName.Add(new SelectListItem { Value = dt.Rows[i][valueField].ToString(), Text = dt.Rows[i][textField].ToString() });
            }
            return new System.Web.Mvc.SelectList(listName, "Value", "Text");
        }
        public static System.Web.Mvc.SelectList DT2SelectListWithSinglePlaceHolder(DataTable dt, string valueField, string textField)
        {
            if (dt == null || valueField == null || valueField.Trim().Length == 0
                || textField == null || textField.Trim().Length == 0)
                return null;

            List<SelectListItem> listName = new List<SelectListItem>();
            listName.Add(new SelectListItem { Value = "0", Text = "Select" });
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                listName.Add(new SelectListItem { Value = dt.Rows[i][valueField].ToString(), Text = dt.Rows[i][textField].ToString() });
            }
            return new System.Web.Mvc.SelectList(listName, "Value", "Text");
        }
        public static System.Web.Mvc.SelectList DT2SelectListWithAll(DataTable dt, string valueField, string textField)
        {
            if (dt == null || valueField == null || valueField.Trim().Length == 0
                || textField == null || textField.Trim().Length == 0)
                return null;

            List<SelectListItem> listName = new List<SelectListItem>();
            listName.Add(new SelectListItem { Value = "00", Text = "All" });
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                listName.Add(new SelectListItem { Value = dt.Rows[i][valueField].ToString(), Text = dt.Rows[i][textField].ToString() });
            }
            return new System.Web.Mvc.SelectList(listName, "Value", "Text");
        }
        public static System.Web.Mvc.SelectList DT2SelectListWithPlaceHolderNullValue(DataTable dt, string valueField, string textField)
        {
            if (dt == null || valueField == null || valueField.Trim().Length == 0
                || textField == null || textField.Trim().Length == 0)
                return null;

            List<SelectListItem> listName = new List<SelectListItem>();
            listName.Add(new SelectListItem { Value = "", Text = "Select" });
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                listName.Add(new SelectListItem { Value = dt.Rows[i][valueField].ToString(), Text = dt.Rows[i][textField].ToString() });
            }
            return new System.Web.Mvc.SelectList(listName, "Value", "Text");
        }
        public static IEnumerable<Dictionary<string, object>> DataTableToAnonymousList(this DataTable dt)
        {
            return dt.Select().Select(x => x.ItemArray.Select((a, i) => new { Name = dt.Columns[i].ColumnName, Value = a }).ToDictionary(a => a.Name, a => a.Value));
        }
        public static IQueryable<T> OrderByDynamic<T>(this IQueryable<T> query, string sortColumn, bool descending)
        {
            // Dynamically creates a call like this: query.OrderBy(p =&gt; p.SortColumn)
            var parameter = Expression.Parameter(typeof(T), "p");

            string command = "OrderBy";

            if (descending)
            {
                command = "OrderByDescending";
            }

            Expression resultExpression = null;

            var property = typeof(T).GetProperty(sortColumn);
            // this is the part p.SortColumn
            var propertyAccess = Expression.MakeMemberAccess(parameter, property);

            // this is the part p =&gt; p.SortColumn
            var orderByExpression = Expression.Lambda(propertyAccess, parameter);

            // finally, call the "OrderBy" / "OrderByDescending" method with the order by lamba expression
            resultExpression = Expression.Call(typeof(Queryable), command, new Type[] { typeof(T), property.PropertyType }, query.Expression, Expression.Quote(orderByExpression));

            return query.Provider.CreateQuery<T>(resultExpression);
        }
        public static object ReturnDBNULLIfNull(int? value) => (value.HasValue) ? (object)value.Value : (object)DBNull.Value;
        public static object ReturnDBNULLIfNull(string value) => (value == null) ? (object)DBNull.Value : (object)value;
        public static int ReturnZeroIfNull(object value) => Convert.IsDBNull(value) || (value == null) ? 0 : (int)(value);
        public static string ReturnEmptyIfNull(object value) => (value == null) ? "" : (string)(value);
        public static int CalculateAge(DateTime dateOfBirth)
        {
            int age = DateTime.Now.Year - dateOfBirth.Year;
            if (DateTime.Now.DayOfYear < dateOfBirth.DayOfYear)
                age -= 1;

            return age;
        }
    }
}