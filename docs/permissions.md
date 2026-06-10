# 权限说明（Permissions）

简要说明：系统按角色控制功能访问。角色仅作为权限约束，不作为 ER 图中独立业务实体的关联。药师管理员（PharmacyAdmin）与普通操作员（Operator）为药师的两类业务角色，系统管理员（SystemAdmin）负责用户/权限分配。

## 角色（Role）
- `SystemAdmin`：系统管理员（负责帐号与权限分配、重置密码等系统管理）
- `PharmacyAdmin`：药房管理员（药品档案与库存的全面业务操作权限）
- `Operator`：普通操作员（主要做出库与查询相关操作）

## 模块与权限矩阵（简洁版）

- 系统登录模块
  - 所有角色：登录、查看系统简介、修改本人密码、退出登录

- 药师权限管理（SystemAdmin 专用）
  - SystemAdmin：药师信息维护、角色分配、密码重置
  - PharmacyAdmin / Operator：无权限（仅可修改本人密码）

- 中成药信息管理
  - SystemAdmin：只读/查询（用于审计和查看）
  - PharmacyAdmin：新增药品档案、修改药品信息、查询、效期预警查看
  - Operator：仅查询（查看药品详情与效期预警）

- 药品库存管理
  - SystemAdmin：仅查询/统计（不可开单）
  - PharmacyAdmin：入库开单、出库开单、提交单据、库存查询、查看详情
  - Operator：出库开单、提交出库单、库存查询、查看详情（无入库权限）

- 数据统计查询
  - SystemAdmin：可查看全部出库单据、库存、近效期统计、全员工作量
  - PharmacyAdmin：可查看全部出库单据、库存、近效期统计、全员工作量
  - Operator：仅查看本人相关出库单据、现有库存与近效期（无全员统计）

## 实现说明 / 开发注意点
- 本项目当前在 UI 层做角色控制（`MainForm.ApplyRolePermissions`），用于演示权限生效点。生产环境应在后端（API/数据库）做最终权限校验以防止越权。
- 测试用户暂存在内存实现：`src/ChineseMedicineManagement.WinForms/Auth/InMemoryAuthService.cs`。要添加或修改测试账号，请编辑该文件并替换为真实用户表后接入数据库。
- ER 图中不需要将“管理员/普通药师”作为额外实体连接到药品实体；把这些角色与权限记录到数据字典或本权限文档即可。

## 后续扩展建议
- 将角色与权限存入数据库（`Users`、`Roles`、`UserRoles`、`Permissions` 表），并在服务端校验每次敏感操作。
- 增加审计日志（操作人、时间、操作类型、变更前后数据）以满足作业中的运行记录要求。

---
文件位置与维护：此文档存于 `docs/permissions.md`，团队成员修改权限设计时请同步更新此文件与 README 中的说明。
