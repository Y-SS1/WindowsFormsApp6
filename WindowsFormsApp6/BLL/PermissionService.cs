using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using WindowsFormsApp6.Interfaces;
using WindowsFormsApp6.Models;

namespace WindowsFormsApp6.BLL
{
    /// <summary>
    /// 权限管理业务逻辑服务
    /// </summary>
    public class PermissionService
    {
        private readonly IUnitOfWork _unitOfWork;

        public PermissionService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        #region 用户管理
        /// <summary>
        /// 用户登录
        /// </summary>
        public User Login(string username, string password)
        {
            // 先尝试 MD5 加密密码验证
            var passwordHash = MD5Hash(password);
            var user = _unitOfWork.UserRepository.GetAll()
                .Include(u => u.Role)
                .FirstOrDefault(u => u.Username == username && u.Password == passwordHash);

            // 如果 MD5 验证失败，尝试明文密码验证（用于测试）
            if (user == null)
            {
                user = _unitOfWork.UserRepository.GetAll()
                    .Include(u => u.Role)
                    .FirstOrDefault(u => u.Username == username && u.Password == password);
            }

            if (user != null)
            {
                if (!user.IsActive)
                {
                    throw new Exception("用户已被禁用");
                }

                // 更新最后登录时间
                user.LastLoginTime = DateTime.Now;
                _unitOfWork.UserRepository.Update(user);
                _unitOfWork.SaveChanges();

                // 记录登录日志
                _unitOfWork.OperationLogRepository.Add(new OperationLog
                {
                    UserId = user.UserId,
                    ModuleName = "系统",
                    OperationType = "登录",
                    OperationContent = $"用户 {user.RealName} 登录系统",
                    OperationTime = DateTime.Now,
                    IsSuccess = true
                });
                _unitOfWork.SaveChanges();
            }

            return user;
        }

        /// <summary>
        /// 修改密码
        /// </summary>
        public bool ChangePassword(int userId, string oldPassword, string newPassword)
        {
            var user = _unitOfWork.UserRepository.GetById(userId);
            if (user == null)
            {
                throw new Exception("用户不存在");
            }

            var oldPasswordHash = MD5Hash(oldPassword);
            if (user.Password != oldPasswordHash)
            {
                throw new Exception("原密码错误");
            }

            user.Password = MD5Hash(newPassword);
            _unitOfWork.UserRepository.Update(user);
            return _unitOfWork.SaveChanges() > 0;
        }

        /// <summary>
        /// 重置密码
        /// </summary>
        public bool ResetPassword(int userId, string newPassword)
        {
            var user = _unitOfWork.UserRepository.GetById(userId);
            if (user == null)
            {
                throw new Exception("用户不存在");
            }

            user.Password = MD5Hash(newPassword);
            _unitOfWork.UserRepository.Update(user);
            return _unitOfWork.SaveChanges() > 0;
        }

        /// <summary>
        /// 获取用户列表
        /// </summary>
        public List<User> GetUsers(bool? isActive = null, int? roleId = null)
        {
            var query = _unitOfWork.UserRepository.GetAll()
                .Include(u => u.Role);

            if (isActive.HasValue)
            {
                query = query.Where(u => u.IsActive == isActive.Value);
            }

            if (roleId.HasValue)
            {
                query = query.Where(u => u.RoleId == roleId.Value);
            }

            return query.OrderByDescending(u => u.CreateTime).ToList();
        }

        /// <summary>
        /// 添加用户
        /// </summary>
        public bool AddUser(User user, string password)
        {
            // 检查用户名是否已存在
            if (_unitOfWork.UserRepository.Exists(u => u.Username == user.Username))
            {
                throw new Exception("用户名已存在");
            }

            user.Password = MD5Hash(password);
            user.CreateTime = DateTime.Now;
            user.IsActive = true;
            
            _unitOfWork.UserRepository.Add(user);
            return _unitOfWork.SaveChanges() > 0;
        }

        /// <summary>
        /// 更新用户
        /// </summary>
        public bool UpdateUser(User user)
        {
            var existingUser = _unitOfWork.UserRepository.GetById(user.UserId);
            if (existingUser == null)
            {
                throw new Exception("用户不存在");
            }

            // 检查用户名是否已被其他用户使用
            if (_unitOfWork.UserRepository.Exists(u => u.Username == user.Username && u.UserId != user.UserId))
            {
                throw new Exception("用户名已被其他用户使用");
            }

            // 更新非密码字段
            existingUser.Username = user.Username;
            existingUser.RealName = user.RealName;
            existingUser.Phone = user.Phone;
            existingUser.Email = user.Email;
            existingUser.RoleId = user.RoleId;
            existingUser.IsActive = user.IsActive;

            _unitOfWork.UserRepository.Update(existingUser);
            return _unitOfWork.SaveChanges() > 0;
        }

        /// <summary>
        /// 删除用户
        /// </summary>
        public bool DeleteUser(int userId)
        {
            var user = _unitOfWork.UserRepository.GetById(userId);
            if (user == null)
            {
                throw new Exception("用户不存在");
            }

            // 禁用用户而不是删除
            user.IsActive = false;
            _unitOfWork.UserRepository.Update(user);
            return _unitOfWork.SaveChanges() > 0;
        }
        #endregion

        #region 角色管理
        /// <summary>
        /// 获取角色列表
        /// </summary>
        public List<Role> GetRoles(bool? isActive = null)
        {
            var query = _unitOfWork.RoleRepository.GetAll();

            if (isActive.HasValue)
            {
                query = query.Where(r => r.IsActive == isActive.Value);
            }

            return query.OrderBy(r => r.PermissionLevel).ToList();
        }

        /// <summary>
        /// 获取角色及其权限
        /// </summary>
        public Role GetRoleWithPermissions(int roleId)
        {
            return _unitOfWork.RoleRepository.GetAll()
                .Include(r => r.RolePermissions.Select(rp => rp.Permission))
                .FirstOrDefault(r => r.RoleId == roleId);
        }

        /// <summary>
        /// 添加角色
        /// </summary>
        public bool AddRole(Role role)
        {
            if (_unitOfWork.RoleRepository.Exists(r => r.RoleName == role.RoleName))
            {
                throw new Exception("角色名已存在");
            }

            role.CreateTime = DateTime.Now;
            role.IsActive = true;
            
            _unitOfWork.RoleRepository.Add(role);
            return _unitOfWork.SaveChanges() > 0;
        }

        /// <summary>
        /// 更新角色
        /// </summary>
        public bool UpdateRole(Role role)
        {
            var existingRole = _unitOfWork.RoleRepository.GetById(role.RoleId);
            if (existingRole == null)
            {
                throw new Exception("角色不存在");
            }

            if (_unitOfWork.RoleRepository.Exists(r => r.RoleName == role.RoleName && r.RoleId != role.RoleId))
            {
                throw new Exception("角色名已被其他角色使用");
            }

            existingRole.RoleName = role.RoleName;
            existingRole.Description = role.Description;
            existingRole.PermissionLevel = role.PermissionLevel;
            existingRole.IsActive = role.IsActive;

            _unitOfWork.RoleRepository.Update(existingRole);
            return _unitOfWork.SaveChanges() > 0;
        }

        /// <summary>
        /// 删除角色
        /// </summary>
        public bool DeleteRole(int roleId)
        {
            // 检查是否有用户使用该角色
            if (_unitOfWork.UserRepository.Exists(u => u.RoleId == roleId))
            {
                throw new Exception("该角色下有用户，无法删除");
            }

            var role = _unitOfWork.RoleRepository.GetById(roleId);
            if (role != null)
            {
                _unitOfWork.RoleRepository.Delete(role);
                return _unitOfWork.SaveChanges() > 0;
            }
            return false;
        }

        /// <summary>
        /// 为角色分配权限
        /// </summary>
        public bool AssignPermissionsToRole(int roleId, List<int> permissionIds)
        {
            try
            {
                _unitOfWork.BeginTransaction();

                // 删除角色原有权限
                var existingPermissions = _unitOfWork.RolePermissionRepository.GetAll()
                    .Where(rp => rp.RoleId == roleId).ToList();
                _unitOfWork.RolePermissionRepository.DeleteRange(existingPermissions);

                // 添加新权限
                foreach (var permissionId in permissionIds)
                {
                    _unitOfWork.RolePermissionRepository.Add(new RolePermission
                    {
                        RoleId = roleId,
                        PermissionId = permissionId
                    });
                }

                _unitOfWork.SaveChanges();
                _unitOfWork.Commit();
                return true;
            }
            catch
            {
                _unitOfWork.Rollback();
                return false;
            }
        }
        #endregion

        #region 权限验证
        /// <summary>
        /// 检查用户是否有指定权限
        /// </summary>
        public bool HasPermission(int userId, string permissionCode)
        {
            var user = _unitOfWork.UserRepository.GetById(userId);
            if (user == null)
            {
                return false;
            }

            // 获取用户角色的所有权限
            var rolePermissions = _unitOfWork.RolePermissionRepository.GetAll()
                .Include(rp => rp.Permission)
                .Where(rp => rp.RoleId == user.RoleId)
                .Select(rp => rp.Permission.PermissionCode)
                .ToList();

            // 获取用户的特殊权限
            var userPermissions = _unitOfWork.UserPermissionRepository.GetAll()
                .Include(up => up.User)
                .Where(up => up.UserId == userId && up.IsGranted)
                .Join(_unitOfWork.PermissionRepository.GetAll(),
                    up => up.PermissionId,
                    p => p.PermissionId,
                    (up, p) => p.PermissionCode)
                .ToList();

            // 合并权限
            var allPermissions = rolePermissions.Union(userPermissions).ToList();

            return allPermissions.Contains(permissionCode);
        }

        /// <summary>
        /// 获取用户的所有权限
        /// </summary>
        public List<string> GetUserPermissions(int userId)
        {
            var user = _unitOfWork.UserRepository.GetById(userId);
            if (user == null)
            {
                return new List<string>();
            }

            // 获取用户角色的所有权限
            var rolePermissions = _unitOfWork.RolePermissionRepository.GetAll()
                .Include(rp => rp.Permission)
                .Where(rp => rp.RoleId == user.RoleId)
                .Select(rp => rp.Permission.PermissionCode)
                .ToList();

            // 获取用户的特殊权限
            var userPermissions = _unitOfWork.UserPermissionRepository.GetAll()
                .Include(up => up.User)
                .Where(up => up.UserId == userId && up.IsGranted)
                .Join(_unitOfWork.PermissionRepository.GetAll(),
                    up => up.PermissionId,
                    p => p.PermissionId,
                    (up, p) => p.PermissionCode)
                .ToList();

            return rolePermissions.Union(userPermissions).Distinct().ToList();
        }

        /// <summary>
        /// 获取用户可访问的模块列表
        /// </summary>
        public List<string> GetUserAccessibleModules(int userId)
        {
            var permissions = GetUserPermissions(userId);
            var modules = _unitOfWork.PermissionRepository.GetAll()
                .Where(p => permissions.Contains(p.PermissionCode))
                .Select(p => p.ModuleName)
                .Distinct()
                .ToList();

            return modules;
        }

        /// <summary>
        /// 为用户分配特殊权限
        /// </summary>
        public bool AssignPermissionToUser(int userId, int permissionId, bool isGranted)
        {
            try
            {
                var existing = _unitOfWork.UserPermissionRepository.GetAll()
                    .FirstOrDefault(up => up.UserId == userId && up.PermissionId == permissionId);

                if (existing != null)
                {
                    existing.IsGranted = isGranted;
                    _unitOfWork.UserPermissionRepository.Update(existing);
                }
                else
                {
                    _unitOfWork.UserPermissionRepository.Add(new UserPermission
                    {
                        UserId = userId,
                        PermissionId = permissionId,
                        IsGranted = isGranted
                    });
                }

                return _unitOfWork.SaveChanges() > 0;
            }
            catch
            {
                return false;
            }
        }
        #endregion

        #region 辅助方法
        /// <summary>
        /// MD5加密
        /// </summary>
        private string MD5Hash(string input)
        {
            using (var md5 = MD5.Create())
            {
                byte[] inputBytes = Encoding.UTF8.GetBytes(input);
                byte[] hashBytes = md5.ComputeHash(inputBytes);

                StringBuilder sb = new StringBuilder();
                for (int i = 0; i < hashBytes.Length; i++)
                {
                    sb.Append(hashBytes[i].ToString("x2"));
                }
                return sb.ToString();
            }
        }
        #endregion

        #region 用于UI的方法
        /// <summary>
        /// 获取用户列表（用于UI）
        /// </summary>
        public List<dynamic> GetUserList()
        {
            return _unitOfWork.UserRepository.GetAll()
                .Include(u => u.Role)
                .OrderByDescending(u => u.CreateTime)
                .Select(u => new
                {
                    u.UserId,
                    u.Username,
                    u.RealName,
                    RoleName = u.Role.RoleName,
                    u.Phone,
                    u.Email,
                    u.IsActive,
                    CreateTime = u.CreateTime.ToString("yyyy-MM-dd HH:mm:ss")
                })
                .ToList<dynamic>();
        }

        /// <summary>
        /// 获取角色列表（用于UI）
        /// </summary>
        public List<dynamic> GetRoleList()
        {
            return _unitOfWork.RoleRepository.GetAll()
                .Where(r => r.IsActive)
                .OrderBy(r => r.PermissionLevel)
                .Select(r => new
                {
                    r.RoleId,
                    r.RoleName,
                    r.Description,
                    r.PermissionLevel
                })
                .ToList<dynamic>();
        }
        #endregion
    }
}
