using System;
using System.Collections.Generic;
using System.Text;

namespace ZhEaIsNsAaBn.Extensions
{
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data;
    using System.Linq;
    using System.Reflection;

    public partial class AutoMap
    {
        public T DataRow<T>( DataRow row, Dictionary<string, string> propertiesDictionary = null,
                             Func<DataRow, T, object[], T> overrideFunc = null,
                             params object[] paramsObject) where T : class, new()
        {
            T MyTEntity = new T();
            if(propertiesDictionary == null)
                propertiesDictionary = typeof(T).GetProperties().ToDictionary(
                    field => (field.GetCustomAttribute<AutoMapAttribute>() != null) ?
                                 field.GetCustomAttribute<AutoMapAttribute>().Name :
                                 (field.GetCustomAttribute<ColumnAttribute>() != null) ?
                                     field.GetCustomAttribute<ColumnAttribute>().Name :
                                     field.Name, field => field.Name);

            foreach (DataColumn column in row.Table.Columns)
            {

                try
                {
                    PropertyInfo propertyInfo = MyTEntity.GetType().GetProperty(propertiesDictionary[column.ColumnName],
                                                    BindingFlags.Public | BindingFlags.Instance);

                    if (propertyInfo != null && row[column] != DBNull.Value)
                    {
                        propertyInfo.SetValue(MyTEntity,
                            Convert.ChangeType(row[column], GetType(propertyInfo)),
                            null);
                    }
                }
                catch (Exception ex)
                {

                }
            }

            overrideFunc?.Invoke(row, MyTEntity, paramsObject);

            return MyTEntity;
        }

    }
}
