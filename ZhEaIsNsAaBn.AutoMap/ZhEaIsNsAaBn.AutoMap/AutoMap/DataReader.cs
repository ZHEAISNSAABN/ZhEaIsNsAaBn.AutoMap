using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;

namespace ZhEaIsNsAaBn.Extensions
{
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data;
    using System.Linq;
    using System.Reflection;

    public partial class AutoMap
    {
        public IEnumerable<T> DataReader<T>(IDataReader reader,
                                            Func<IDataReader, T, object[], T> overrideFunc = null,
                                            params object[] paramsObject) where T : class
        {
            List<T> Rows = new List<T>();
            var dictionary = typeof(T).GetProperties().ToDictionary(
                field => (field.GetCustomAttribute<AutoMapAttribute>() != null) ?
                             field.GetCustomAttribute<AutoMapAttribute>().Name :
                             (field.GetCustomAttribute<ColumnAttribute>() != null)
                                 ? field.GetCustomAttribute<ColumnAttribute>().Name
                                 : field.Name,
                field => field.Name);
            T MyEntity = (T)Activator.CreateInstance(typeof(T));
            var list = new List<T>();
            while (reader.Read())
            {
                T tempObj = (T)Activator.CreateInstance(typeof(T));

                foreach (var key in dictionary.Keys)
                {
                    PropertyInfo propertyInfo;
                    try
                    {
                        propertyInfo = tempObj.GetType().GetProperty(dictionary[key], BindingFlags.Public | BindingFlags.Instance);
                        if (null != propertyInfo && propertyInfo.CanWrite)
                            propertyInfo.SetValue(tempObj, Convert.ChangeType(reader[key], GetType(propertyInfo)), null);
                    }
                    catch (Exception ex)
                    {

                    }
                }

                overrideFunc?.Invoke(reader, tempObj, paramsObject);
                Rows.Add(tempObj);
            }
            reader.Close();
            return Rows;
        }

    }
}
