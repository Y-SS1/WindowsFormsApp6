using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Linq.Expressions;
using WindowsFormsApp6.Models;

namespace WindowsFormsApp6.Interfaces
{
    /// <summary>
    /// 仓储接口
    /// </summary>
    /// <typeparam name="T">实体类型</typeparam>
    public interface IRepository<T> where T : class
    {
        #region 查询操作
        /// <summary>
        /// 获取所有实体
        /// </summary>
        IQueryable<T> GetAll();

        /// <summary>
        /// 根据ID获取实体
        /// </summary>
        T GetById(object id);

        /// <summary>
        /// 根据条件查询
        /// </summary>
        IQueryable<T> Find(Expression<Func<T, bool>> predicate);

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
        PagedList<T> GetPaged(int pageIndex, int pageSize, Expression<Func<T, bool>> predicate = null,
            Func<IQueryable<T>, IOrderedQueryable<T>> orderBy = null);

        /// <summary>
        /// 原生SQL查询
        /// </summary>
        IEnumerable<T> SqlQuery(string sql, params object[] parameters);

        /// <summary>
        /// 执行原生SQL命令
        /// </summary>
        int ExecuteSql(string sql, params object[] parameters);
        #endregion

        #region 增删改操作
        /// <summary>
        /// 添加实体
        /// </summary>
        void Add(T entity);

        /// <summary>
        /// 批量添加实体
        /// </summary>
        void AddRange(IEnumerable<T> entities);

        /// <summary>
        /// 更新实体
        /// </summary>
        void Update(T entity);

        /// <summary>
        /// 批量更新实体
        /// </summary>
        void UpdateRange(IEnumerable<T> entities);

        /// <summary>
        /// 删除实体
        /// </summary>
        void Delete(T entity);

        /// <summary>
        /// 批量删除实体
        /// </summary>
        void DeleteRange(IEnumerable<T> entities);

        /// <summary>
        /// 根据条件删除
        /// </summary>
        void Delete(Expression<Func<T, bool>> predicate);

        /// <summary>
        /// 附加实体
        /// </summary>
        void Attach(T entity);

        /// <summary>
        /// 脱离实体
        /// </summary>
        void Detach(T entity);
        #endregion

        #region 事务操作
        /// <summary>
        /// 开始事务
        /// </summary>
        void BeginTransaction();

        /// <summary>
        /// 提交事务
        /// </summary>
        void Commit();

        /// <summary>
        /// 回滚事务
        /// </summary>
        void Rollback();

        /// <summary>
        /// 保存更改
        /// </summary>
        int SaveChanges();
        #endregion

        #region 其他操作
        /// <summary>
        /// 获取DbContext
        /// </summary>
        WarehouseDbContext GetContext();
        #endregion
    }

    /// <summary>
    /// 分页列表
    /// </summary>
    public class PagedList<T>
    {
        public int PageIndex { get; set; }
        public int PageSize { get; set; }
        public int TotalCount { get; set; }
        public int TotalPages { get; set; }
        public bool HasPreviousPage { get; set; }
        public bool HasNextPage { get; set; }
        public IEnumerable<T> Items { get; set; }

        public PagedList(IEnumerable<T> items, int pageIndex, int pageSize, int totalCount)
        {
            PageIndex = pageIndex;
            PageSize = pageSize;
            TotalCount = totalCount;
            TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize);
            HasPreviousPage = PageIndex > 1;
            HasNextPage = PageIndex < TotalPages;
            Items = items;
        }
    }
}
