using System;
using System.Collections.Generic;
using System.Text;

namespace ZhEaIsNsAaBn.Extensions
{
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Linq;
    using System.Reflection;
    using System.Xml;

    public partial class AutoMap
    {
        public IEnumerable<T> XmlReader<T>(XmlReader reader, T generator) where T : class
        {
            List<T> Rows = new List<T>();
            var dictionary = typeof(T).GetProperties().ToDictionary(
                field => (field.GetCustomAttribute<AutoMapAttribute>() != null) ?
                             field.GetCustomAttribute<AutoMapAttribute>().Name :
                             (field.GetCustomAttribute<ColumnAttribute>() != null) ?
                                 field.GetCustomAttribute<ColumnAttribute>().Name :
                                 field.Name, field => field.Name);
            T MyEntity = (T)Activator.CreateInstance(typeof(T));
            var list = new List<T>();
            reader.Read();

            T tempObj = (T)Activator.CreateInstance(typeof(T));
            while (reader.IsStartElement())
            {
                var key = reader.Name;
                PropertyInfo propertyInfo;
                try
                {
                    propertyInfo = tempObj.GetType().GetProperty(dictionary[key.ToString()], BindingFlags.Public | BindingFlags.Instance);
                    if (null != propertyInfo && propertyInfo.CanWrite)
                    {
                        propertyInfo.SetValue(tempObj,
                            Convert.ChangeType(reader.ReadElementContentAsString(), GetType(propertyInfo)),
                            null);
                    }
                }
                catch (Exception ex)
                {

                }
            }
            Rows.Add(tempObj);
            reader.Close();
            return Rows;
        }

    }
}
