using System;
using System.Collections.Generic;
using System.Text;

namespace ZhEaIsNsAaBn.Extensions
{
    using System.Linq;

    public partial class AutoMap
    {
        public IEnumerable<string> GetPropertiesName<TEntity>(TEntity Entity) //where TEntity : class, new()
        {

            TEntity MyEntity = (TEntity)Activator.CreateInstance(typeof(TEntity));

            Type myType = MyEntity.GetType();
            return new List<string>(myType.GetProperties().Select(MyT => MyT.Name));

        }
    }
}
