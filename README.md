

# IgA肾病进展预测应用

基于Microsoft ML.NET的IgA肾病3年进展风险预测工具。

## 项目简介

IgA肾病进展预测应用是一个用于预测IgA肾病患者3年内疾病进展风险的机器学习工具。该应用采用Microsoft ML.NET框架构建，可作为WPF桌面应用程序或Web API服务运行。

## 功能特性

- **疾病进展预测**: 基于患者临床指标预测3年内肾功能恶化风险
- **模型训练**: 支持使用本地数据重新训练和更新预测模型
- **特征重要性分析**: 提供特征重要性(PFI)评估
- **模型评估**: 支持R²值可视化分析
- **文档导出**: 可生成Word格式预测报告

## 输入特征

| 特征 | 描述 |
|------|------|
| Age | 年龄 |
| IsMale | 性别(男性=1，女性=0) |
| BaselineProteinuria_g_per_day | 基线尿蛋白(g/天) |
| BaselineScr_umolL | 基线血肌酐(μmol/L) |
| Hypertension | 高血压 |
| PathologySeverity | 病理严重程度 |
| TreatmentWithSteroids | 糖皮质激素治疗 |

## 输出结果

- **Progression3yr**: 3年疾病进展风险评分
- **Score**: 预测分数

## 技术栈

- .NET Framework / .NET 6+
- Microsoft ML.NET
- WPF (桌面应用)
- ASP.NET Core Web API

## 环境要求

- Visual Studio 2019 或更高版本
- .NET SDK 6.0+
- Windows 10/11

## 安装与运行

### 桌面应用

1. 克隆项目到本地
2. 使用Visual Studio打开 `IgaNephropathyPredictorApp.sln`
3. 设置启动项目为 `IgaNephropathyPredictorApp`
4. 按F5运行或生成可执行文件

### Web API服务

1. 打开 `IGAPredictModel_WebApi` 项目
2. 运行项目，服务默认localhost:5000

## 使用说明

### 预测操作流程

1. 点击"训练模型"加载数据并训练模型
2. 输入患者临床指标
3. 点击"预测"获取进展风险评分

### 模型训练

应用支持使用自定义数据集重新训练模型，确保模型路径配置正确即可自动加载训练数据并更新模型参数。

## 项目结构

```
├── IgaNephropathyPredictorApp/          # WPF桌面应用程序
│   ├── IGAPredictModel.consumption.cs    # 模型预测代码
│   ├── IGAPredictModel.training.cs       # 模型训练代码
│   ├── IGAPredictModel.evaluate.cs     # 模型评估代码
│   └── Data/                            # 数据目录
└── IGAPredictModel_WebApi/              # Web API服务
```

## 注意事项

- 确保训练数据CSV文件格式正确且包含所有必需特征列
- 模型文件(.mlnet)需放置在指定路径
- 首次使用建议进行模型训练以确保预测准确性