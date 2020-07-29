using System;
using System.Collections.Generic;
using System.Text;

namespace ZhEaIsNsAaBn.Extensions
{
    [AttributeUsage(AttributeTargets.Property)]
    public class AutoMapAttribute : Attribute
    {
        public string Name { get; }
        public Type Type { get; }

        public AutoMapAttribute(string Name, Type type)
        {
            this.Name = Name;
            Type = type;
        }
    }
}
