using System;
using System.Collections.Generic;
using System.Linq.Expressions;

namespace WindowsFormsApp6.Interfaces
{
    /// <summary>
    /// 基础服务接口
    /// </summary>
    public interface IBaseService<T> where T : class
    {
        #region 查询操作
        /// <summary>
        /// 获取所有实体
        /// </summary>
        List<T> GetAll();

        /// <summary>
        /// 根据ID获取实体
        /// </summary>
        T GetById(object id);

        /// <summary>
        /// 根据条件查询
        /// </summary>
        List<T> Find(Expression<Func<T, bool>> predicate);

        /// <summary>
        /// 根据条件获取第一个实体
        /// </summary>
        T FirstOrDefault(Expression<Func<T, bool>> predicate);

        /// <summary>
        /// 检查实体是否存在
        /// </summary>
        bool Exists(Expression<Func<T, bool>> predicate);

        /// <summary>
        /// 获取实体数量
        /// </summary>
        int Count(Expression<Func<T, bool>> predicate = null);

        /// <summary>
        /// 分页查询
        /// </summary>
        PagedList<T> GetPaged(int pageIndex, int pageSize, Expression<Func<T, bool>> predicate = null);
        #endregion

        #region 增删改操作
        /// <summary>
        /// 添加实体
        /// </summary>
        bool Add(T entity);

        /// <summary>
        /// 批量添加实体
        /// </summary>
        bool AddRange(IEnumerable<T> entities);

        /// <summary>
        /// 更新实体
        /// </summary>
        bool Update(T entity);

        /// <summary>
        /// 删除实体
        /// </summary>
        bool Delete(object id);

        /// <summary>
        /// 根据条件删除
        /// </summary>
        bool Delete(Expression<Func<T, bool>> predicate);
        #endregion
    }
}
