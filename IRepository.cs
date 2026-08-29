using System;
using System.Collections.Generic;
using System.Text;

namespace adv01
{
    internal interface IRepository<TEntity>
    {
        void Create(TEntity Entity);
        List<TEntity> GetAll();
        TEntity GetById(int id);
        void Delete(int id) ;
    }
}
