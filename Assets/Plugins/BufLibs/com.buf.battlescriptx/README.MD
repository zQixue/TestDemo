
# 状态编辑器 flutter 版本

该版本的状态编辑器复刻于 buf 中Unity内实现的编辑器
由flutter编写，独立的exe工具

## 工具位置
http://192.168.60.60/svn/MUF/mufproj/branches/Android_Development_3.0/Tools/octopus 

## 区别
- 导出数据以及结点触发代码和unity内置版本有区别，不能通用
- 结点参数支持List和Map
- 导出支持自定义（Liquid语法）

如果需要使用状态编辑器，可评估自由选择编辑器版本

##change log
###0.2.6 [2020-8-14]
添加行为树框架，实现大刀王五 巡逻-追敌-攻击 的demo 

###0.2.5 [2020-8-6]
添加运行时和unity的交互，支持运行时编辑参数并应用到unity，实时展示

