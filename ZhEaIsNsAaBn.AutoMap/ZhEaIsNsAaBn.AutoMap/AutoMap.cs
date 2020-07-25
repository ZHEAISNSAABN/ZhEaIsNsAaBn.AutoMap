using System;

namespace ZhEaIsNsAaBn.Extensions
{
    using System.Collections.Generic;
    using System.Data;
    using System.Linq;
    using System.Reflection;
    using System.ComponentModel.DataAnnotations.Schema;

    using ZhEaIsNsAaBn.Exceptions;

    public partial class AutoMap
    {
        private readonly ITry @try;

        public AutoMap(ITry _Try)
        {
            this.@try = _Try;
        }

    }
}
