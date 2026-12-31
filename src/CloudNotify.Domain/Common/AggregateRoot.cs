using System;
using System.Collections.Generic;
using System.Text;

namespace CloudNotify.Domain.Common
{
    public abstract class AggregateRoot<TId> : Entity<TId>
        where TId:notnull
    {
        protected AggregateRoot(TId id) : base(id)
        {
        }
    }
}
