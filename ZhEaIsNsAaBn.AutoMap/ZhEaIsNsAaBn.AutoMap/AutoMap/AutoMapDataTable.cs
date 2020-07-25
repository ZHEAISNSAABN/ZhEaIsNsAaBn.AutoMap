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

        public IEnumerable<T> AutoMapDataTable<T>(DataTable table) where T : class, new()
        {
            List<T> Rows = new List<T>();
            var propertiesDictionary = typeof(T).GetProperties().ToDictionary(
                field => (field.GetCustomAttribute<ColumnAttribute>() != null) ?
                             field.GetCustomAttribute<ColumnAttribute>().Name :
                             field.Name, field => field.Name);


            foreach (DataRow row in table.Rows)
            {
                Rows.Add(AutoMapDataRow<T>(row, propertiesDictionary));
            }

            return Rows;

        }

    }
}
