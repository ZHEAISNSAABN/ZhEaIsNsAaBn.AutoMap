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

        public IEnumerable<T> DataTable<T>(DataTable table,
                                           Func<DataRow, T, object[], T> overrideFunc = null,
                                           params object[] paramsObject) where T : class, new()
        {
            List<T> Rows = new List<T>();
            var propertiesDictionary = typeof(T).GetProperties().ToDictionary(
                field => (field.GetCustomAttribute<AutoMapAttribute>() != null) ?
                             field.GetCustomAttribute<AutoMapAttribute>().Name :
                             (field.GetCustomAttribute<ColumnAttribute>() != null) ?
                                 field.GetCustomAttribute<ColumnAttribute>().Name :
                                 field.Name, field => field.Name);


            foreach (DataRow row in table.Rows)
            {
                Rows.Add(DataRow<T>(row, propertiesDictionary, overrideFunc, paramsObject));
            }

            return Rows;

        }

    }
}
