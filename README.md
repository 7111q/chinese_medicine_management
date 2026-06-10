# Chinese Medicine Management (课程设计)

说明：本仓库包含中成药信息与库存管理系统的项目骨架（WinForms，.NET 6）。

结构：
- `data/`：放置原始数据文件（如 `常用中成药信息表.xlsx`），用于导入工具
- `src/ChineseMedicineManagement.WinForms/`：WinForms 项目骨架

接下来步骤（本地）：
1. 克隆仓库并切换到分支：
   - `git checkout -b member4/setup`
2. 打开 `src/ChineseMedicineManagement.WinForms` 使用 Visual Studio 打开并运行（.NET 6）
3. 若需要把本地分支推送到远端：
   - `git add . && git commit -m "member4: add project skeleton"`
   - `git push -u origin member4/setup`

测试账户（内存认证桩）:
- 管理员: `admin` / `admin123` (SystemAdmin)
- 药房管理员: `pharm` / `pharm123` (PharmacyAdmin)
- 普通操作员: `user` / `user123` (Operator)

说明：当前项目使用内存认证实现，登录名和密码保存在 `src/ChineseMedicineManagement.WinForms/Auth/InMemoryAuthService.cs` 中，可以直接修改该文件以更改测试账户或添加新账户。后续会替换为数据库存储的用户表并由系统管理员界面管理。
