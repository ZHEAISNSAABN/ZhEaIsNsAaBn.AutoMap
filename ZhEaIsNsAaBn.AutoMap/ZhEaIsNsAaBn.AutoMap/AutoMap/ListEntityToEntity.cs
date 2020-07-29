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
        public IEnumerable<TEntitySecond> ListEntityToEntity<TEntityFirst, TEntitySecond>(IEnumerable<TEntityFirst> entityFirstsList,
                                                                                          Func<TEntityFirst, TEntitySecond, object[], TEntitySecond> overrideFunc = null,
                                                                                          params object[] paramsObject)
            where TEntityFirst : class, new()
            where TEntitySecond : class, new()
        {
            var dictionaryTEntityFirst = typeof(TEntityFirst).GetProperties().ToDictionary(
                field => (field.GetCustomAttribute<AutoMapAttribute>() != null) ?
                             field.GetCustomAttribute<AutoMapAttribute>().Name :
                             (field.GetCustomAttribute<ColumnAttribute>() != null) ?
                                 field.GetCustomAttribute<ColumnAttribute>().Name :
                                 field.Name, field => field.Name);


            var dictionaryTEntitySecond = typeof(TEntitySecond).GetProperties().ToDictionary(
                field => (field.GetCustomAttribute<AutoMapAttribute>() != null) ?
                             field.GetCustomAttribute<AutoMapAttribute>().Name :
                             (field.GetCustomAttribute<ColumnAttribute>() != null) ?
                                 field.GetCustomAttribute<ColumnAttribute>().Name :
                                 field.Name, field => field.Name);


            List<TEntitySecond> entitySecondsList = new List<TEntitySecond>();
            foreach (var item in entityFirstsList)
            {
                var NewItem = EntityToEntity<TEntityFirst, TEntitySecond>(
                    item,
                    dictionaryTEntityFirst,
                    dictionaryTEntitySecond,
                    overrideFunc,
                    paramsObject);

                if (NewItem != null)
                {
                    entitySecondsList.Add(NewItem);
                }
            }

            return entitySecondsList;
        }


    }
}
