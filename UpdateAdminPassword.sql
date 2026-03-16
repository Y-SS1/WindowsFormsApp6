-- =============================================
-- 更新管理员密码脚本
-- 将密码更新为 MD5 加密的 "admin123"
-- =============================================

USE [WarehouseDB];
GO

-- admin123 的 MD5 值为: 0192023a7bbd73250516f069df18b500
UPDATE [dbo].[Users]
SET [Password] = '0192023a7bbd73250516f069df18b500'
WHERE [Username] = 'admin';
GO

-- 验证更新结果
SELECT [UserId], [Username], [RealName], [IsActive], [CreateTime]
FROM [dbo].[Users]
WHERE [Username] = 'admin';
GO

PRINT '========================================';
PRINT '管理员密码已更新为 MD5 加密格式';
PRINT '用户名: admin';
PRINT '密码: admin123';
PRINT '========================================';
GO
