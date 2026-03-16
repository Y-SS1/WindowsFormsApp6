using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using WindowsFormsApp6.Interfaces;

namespace WindowsFormsApp6.BLL
{
    /// <summary>
    /// 基础服务实现类
    /// </summary>
    /// <typeparam name="T">实体类型</typeparam>
    public class BaseService<T> : IBaseService<T> where T : class
    {
        protected readonly IRepository<T> _repository;

        public BaseService(IRepository<T> repository)
        {
            _repository = repository;
        }

        #region 查询操作
        public virtual List<T> GetAll()
        {
            return _repository.GetAll().ToList();
        }

        public virtual T GetById(object id)
        {
            return _repository.GetById(id);
        }

        public virtual List<T> Find(Expression<Func<T, bool>> predicate)
        {
            return _repository.Find(predicate).ToList();
        }

        public virtual T FirstOrDefault(Expression<Func<T, bool>> predicate)
        {
            return _repository.FirstOrDefault(predicate);
        }

        public virtual bool Exists(Expression<Func<T, bool>> predicate)
        {
            return _repository.Exists(predicate);
        }

        public virtual int Count(Expression<Func<T, bool>> predicate = null)
        {
            return _repository.Count(predicate);
        }

        public virtual PagedList<T> GetPaged(int pageIndex, int pageSize, Expression<Func<T, bool>> predicate = null)
        {
            return _repository.GetPaged(pageIndex, pageSize, predicate);
        }
        #endregion

        #region 增删改操作
        public virtual bool Add(T entity)
        {
            try
            {
                _repository.Add(entity);
                _repository.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public virtual bool AddRange(IEnumerable<T> entities)
        {
            try
            {
                _repository.AddRange(entities);
                _repository.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public virtual bool Update(T entity)
        {
            try
            {
                _repository.Update(entity);
                _repository.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public virtual bool Delete(object id)
        {
            try
            {
                var entity = _repository.GetById(id);
                if (entity != null)
                {
                    _repository.Delete(entity);
                    _repository.SaveChanges();
                    return true;
                }
                return false;
            }
            catch
            {
                return false;
            }
        }

        public virtual bool Delete(Expression<Func<T, bool>> predicate)
        {
            try
            {
                _repository.Delete(predicate);
                _repository.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }
        #endregion
    }
}
