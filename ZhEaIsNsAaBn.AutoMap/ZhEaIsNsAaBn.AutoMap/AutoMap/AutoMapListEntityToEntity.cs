using System;
using System.Collections.Generic;
using System.Text;

namespace ZhEaIsNsAaBn.Extensions
{
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Linq;
    using System.Reflection;

    public partial class AutoMap
    {
        public IEnumerable<TEntitySecond> AutoMapListEntityToEntity<TEntityFirst, TEntitySecond>(IEnumerable<TEntityFirst> entityFirstsList)
            where TEntityFirst : class, new()
            where TEntitySecond : class, new()
        {
            var dictionaryTEntityFirst = typeof(TEntityFirst).GetProperties().ToDictionary(
                field => (field.GetCustomAttribute<ColumnAttribute>() != null) ?
                             field.GetCustomAttribute<ColumnAttribute>().Name :
                             field.Name, field => field.Name);


            var dictionaryTEntitySecond = typeof(TEntitySecond).GetProperties().ToDictionary(
                field => (field.GetCustomAttribute<ColumnAttribute>() != null) ?
                             field.GetCustomAttribute<ColumnAttribute>().Name :
                             field.Name, field => field.Name);


            List<TEntitySecond> entitySecondsList = new List<TEntitySecond>();
            foreach (var item in entityFirstsList)
            {
                var NewItem = AutoMapEntityToEntity<TEntityFirst, TEntitySecond>(item);
                if (NewItem != null)
                {
                    entitySecondsList.Add(NewItem);
                }
            }

            return entitySecondsList;
        }


    }
}
