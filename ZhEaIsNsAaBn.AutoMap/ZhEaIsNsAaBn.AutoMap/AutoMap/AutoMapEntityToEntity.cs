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

        public TEntitySecond AutoMapEntityToEntity<TEntityFirst, TEntitySecond>(TEntityFirst entity,
                      Dictionary<string, string> dictionaryTEntityFirst = null,
                      Dictionary<string, string> dictionaryTEntitySecond = null)
            where TEntityFirst : class, new()
            where TEntitySecond : class, new()
        {
            if (dictionaryTEntityFirst == null)
                dictionaryTEntityFirst = typeof(TEntityFirst).GetProperties().ToDictionary(
                                                field => (field.GetCustomAttribute<ColumnAttribute>() != null) ?
                                                                    field.GetCustomAttribute<ColumnAttribute>().Name :
                                                                    field.Name, field => field.Name);

            if (dictionaryTEntitySecond == null)
                dictionaryTEntitySecond = typeof(TEntitySecond).GetProperties().ToDictionary(
                                            field => (field.GetCustomAttribute<ColumnAttribute>() != null) ?
                                                                field.GetCustomAttribute<ColumnAttribute>().Name :
                                                                field.Name, field => field.Name);


            TEntitySecond tempObj = (TEntitySecond)Activator.CreateInstance(typeof(TEntitySecond));
            foreach (var item in dictionaryTEntitySecond)
            {
                if (dictionaryTEntityFirst.ContainsKey(item.Key))
                {
                    PropertyInfo propertyInfo;
                    try
                    {
                        propertyInfo = tempObj.GetType().GetProperty(item.Value,
                            BindingFlags.Public | BindingFlags.Instance);

                        if (null != propertyInfo && propertyInfo.CanWrite)
                        {
                            propertyInfo.SetValue(tempObj,
                                Convert.ChangeType(entity.GetType().GetProperty(item.Key)?.GetValue(entity),
                                    GetType(propertyInfo)),
                                null);
                        }
                    }
                    catch (Exception ex)
                    {

                    }
                }
            }

            return tempObj;
        }

    }
}
