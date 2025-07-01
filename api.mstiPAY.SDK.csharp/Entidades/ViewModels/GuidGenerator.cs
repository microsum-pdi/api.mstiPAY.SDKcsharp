using System;

namespace api.mstiPAY.SDKcsharp.Entidades.ViewModels
{
    [AttributeUsage(AttributeTargets.Class)]
    public class AutoGuidAttribute : Attribute
    {
        private Guid _id;

        public AutoGuidAttribute()
        {
            _id = Guid.NewGuid();
        }

        public Guid Id => _id;
    }
}
