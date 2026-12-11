using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.Objects.DataClasses;

namespace Turba.BLL
{
    public abstract class AbstractBLLTurbaModel<TEntityObject> : AbstractBLLPersistencia<DAO.TurbaEntities, TEntityObject>
       where TEntityObject : EntityObject, IEntityWithKey, new()
    {
    }
}
