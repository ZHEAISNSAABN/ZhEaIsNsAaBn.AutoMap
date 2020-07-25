using System;
using System.Collections.Generic;
using System.Text;

namespace ZhEaIsNsAaBn.Extensions
{
    using System.Data;
    using System.Reflection;

    public partial class AutoMap
    {
        public T AutoMapDataRow<T>( DataRow row, Dictionary<string, string> propertiesDictionary = null) where T : class, new()
        {
            T MyTEntity = new T();
            foreach (DataColumn column in row.Table.Columns)
            {
                PropertyInfo propertyInfo = (propertiesDictionary == null) ? MyTEntity.GetType().GetProperty(column.ColumnName) :
                                                MyTEntity.GetType().GetProperty(propertiesDictionary[column.ColumnName],
                                                    BindingFlags.Public | BindingFlags.Instance);

                if (propertyInfo != null && row[column] != DBNull.Value)
                {
                    propertyInfo.SetValue(MyTEntity,
                        Convert.ChangeType(row[column], GetType(propertyInfo)),
                        null);
                }
            }

            return MyTEntity;
        }

    }
}
