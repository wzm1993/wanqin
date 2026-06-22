# 本次检查记录（2026-06-18）

## 已修复问题

### 1. `wqreportwork.aspx`
- 筛选脚本里混用了 `processCode/processcode`、`startDate/startdate`、`endDate/enddate`。
- 页面实际控件 ID 是小写，但多个事件绑定写成了 `#processCode`、`#startDate`、`#endDate`，会导致工票号和日期筛选失效。
- 脚本还读取了不存在的 `#customerID/#customerid`，属于无效代码。
- 导出按钮在 `form` 里没有显式 `type="button"`，点击时可能触发表单提交，影响导出体验。
- 已优化为统一的 `getFilters()` / `reloadTitles()`，并修正筛选、导出参数来源。

### 2. `WQPrint2.aspx` / `WQPrint2.aspx.cs`
- 页面直接使用 `gett().Rows[0]`、`gett0().Rows[0]` 输出数据。
- 当 `id` 无效、查询无数据、或未找到委外接收记录时，会触发 `Rows[0]` 越界异常，页面直接报错。
- 已改为统一通过安全取值方法 `GetMainValue()` / `GetReceiveValue()` 输出，避免空表崩溃。

### 3. `WQSchedule.aspx.cs`
- `MaterialCode` 的赋值判断写成了 `if (Dt2.Rows.Count > 0)`，实际取值却来自 `Dt4.Rows[0]`。
- 这会造成两类问题：
  - 没有历史工票时，即使 `Dt4` 有数据，`MaterialCode` 也不会赋值。
  - `Dt2` 有数据但 `Dt4` 无数据时，会发生越界风险。
- 已修正为按 `Dt4.Rows.Count` 判断，并补充默认值，降低空数据导致的异常概率。

### 4. `WQSchedule.aspx`
- 页面中多处把服务端 `id` 直接拼进 JavaScript URL，遇到非纯数字内容时有脚本中断风险。
- `productNum` 输入框缺少 `id`，但脚本里又直接通过 `#productNum` 赋值，属于前后不一致。
- 已补齐 `id="productNum"`，并对相关 URL 参数做 `encodeURIComponent` 处理。

### 5. `ajax/WQAddSchedule.aspx.cs`
- 工票号生成逻辑在两个分支中重复，维护成本高，而且重复查询后再拼下一个编号，容易漏改。
- 已抽出 `BuildNextProcessCode()` 和 `AddScheduleRecord()`，在不改变原始业务流程的前提下减少重复代码。

### 6. `ajax/WQAddreportwork.aspx.cs`
- 报工量超限的两个分支里，已经 `ResponseWriteJson(response)` 后没有立即结束流程。
- 这会带来重复写响应的风险，严重时会让前端拿到异常 JSON。
- 已在这两个分支后补 `return`。

### 7. `wqproduct.aspx`
- 页面脚本大量读取 `#cInvName`，但对应输入框已经被注释掉。
- 这会让前端一直拿到空对象，属于遗留不一致问题。
- 目前先补了隐藏字段，保证脚本执行稳定，不改变现有界面行为。

## 检查到但暂未大改的风险

### 1. SQL 字符串拼接较多
- `ajax/WQAddreportwork.aspx.cs`
- `ajax/WQDownLoadReportWork.aspx.cs`
- `ajax/WQGetWorkreportList.aspx.cs`
- `ajax/WQAddSchedule.aspx.cs`
- 这些文件普遍直接拼接 `Request[...]` 到 SQL 中，存在 SQL 注入风险，也容易在输入包含单引号时报错。
- 这次为了不改变原有业务逻辑，没有整体改成参数化查询；建议后续专项处理。

### 2. 前端存在 `eval(res.data)` 用法
- `wqreportwork.aspx`
- `wqproduct.aspx`
- `WQSchedule.aspx`
- 如果后端返回格式异常，`eval` 比 `JSON.parse` 更脆弱，也有安全风险。
- 这次没有联动改动接口返回结构，暂时保留。

## 本次改动目标

- 不改变原有业务逻辑。
- 优先修复会导致页面报错、筛选失效、导出异常、JSON 重复输出的点。
- 顺手整理重复代码，降低后续维护成本。
