using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using Microsoft.ML;
using Microsoft.ML.Trainers.FastTree;
using System.Diagnostics;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace IgaNephropathyPredictorApp
{
    /// <summary>
    /// 辅助类：将布尔特征转换为浮点数
    /// </summary>
    public static class FeatureConversion
    {
        public static float BoolToFloat(bool value) => value ? 1f : 0f;
    }

    /// <summary>
    /// 布尔转浮点输出类
    /// </summary>
    public class BinaryFeatureOutput
    {
        public float IsMaleFloat { get; set; }
        public float HypertensionFloat { get; set; }
        public float SteroidsFloat { get; set; }
    }

    /// <summary>
    /// 交互逻辑
    /// </summary>
    public partial class MainWindow : Window
    {
        private MLContext _mlContext;

        private ITransformer? _model;

        private string _modelPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Models", "igan_model.zip");

        private string _dataPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data", "igan_data.csv");

        public MainWindow()
        {
            InitializeComponent();
            _mlContext = new MLContext(seed: 1);
            InitializeModel();
        }

        /// <summary>
        /// 初始化模型（如果不存在则训练）
        /// </summary>
        private void InitializeModel()
        {
            if (!System.IO.File.Exists(_modelPath))
            {
                System.IO.Directory.CreateDirectory(System.IO.Path.GetDirectoryName(_modelPath) ?? string.Empty);
                MessageBox.Show("未找到模型，正在自动训练...", "提示", MessageBoxButton.OK, MessageBoxImage.Information);
                TrainModel();
            }
            else
            {
                _model = _mlContext.Model.Load(_modelPath, out var modelInputSchema);
                MessageBox.Show("模型加载成功！", "成功", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        /// <summary>
        /// 训练模型并保存到磁盘
        /// </summary>
        private void TrainModel()
        {
            IGAPredictModel.Train(_modelPath, _dataPath);
        }

        /// <summary>
        /// 一键训练按钮点击事件处理程序，触发模型训练
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnTrain_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                TrainModel();
                MessageBox.Show("✅ 模型训练完成并已保存！", "成功", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"❌ 训练失败：{ex.Message}", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// 预测按钮点击事件
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnPredict_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var patient = new IGAPredictModel.ModelInput
                {
                    Age = float.Parse(txtAge.Text),
                    IsMale = cmbGender.SelectedIndex,
                    BaselineProteinuria_g_per_day = float.Parse(txtProteinuria.Text),
                    BaselineScr_umolL = float.Parse(txtScr.Text),
                    Hypertension = cmbHypertension.SelectedIndex,
                    PathologySeverity = float.Parse(txtPathology.Text),
                    TreatmentWithSteroids = cmbSteroids.SelectedIndex
                };

                var prediction = IGAPredictModel.Predict(patient);
                var riskLevel = prediction.Progression3yr == 1 ? "⚠️ 高风险" : "🟢 中低风险";
                var prob = Math.Round(prediction.Score * 100, 1);

                lblResult.Text = $"📌 预测结果：{riskLevel}";
                lblProbability.Text = $"🔍 进展概率：{prob}%";

                // 可选：添加日志记录
            }
            catch (Exception ex)
            {
                MessageBox.Show($"输入有误，请检查数值是否正确：{ex.Message}", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// 生成说明书文档（DOCX）
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void BtnGenerateDoc_Click(object sender, RoutedEventArgs e)
        {
            var docPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Documents", "RiskReport.docx");
            CreateWordDocument(docPath);
            MessageBox.Show($"📄 说明书已生成：{docPath}", "成功", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        /// <summary>
        /// 打开模型目录（如果需要用户查看或更新模型文件）
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void BtnOpenModelDir_Click(object sender, RoutedEventArgs e)
        {
            var modelDir = System.IO.Path.GetDirectoryName(_modelPath);
            if (string.IsNullOrEmpty(modelDir))
            {
                MessageBox.Show("模型目录不存在！", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            Process.Start("explorer.exe", modelDir);
        }

        private static void CreateWordDocument(string path)
        {
            if (System.IO.Path.Exists(path) == false)
            {
                System.IO.Directory.CreateDirectory(System.IO.Path.GetDirectoryName(path) ?? string.Empty);
            }
            using (var document = WordprocessingDocument.Create(path, WordprocessingDocumentType.Document))
            {
                var body = document.AddMainDocumentPart();
                body.Document = new Document();

                var section = new SectionProperties(new PageSize { Width = 11906, Height = 16838 });
                body.Document.AppendChild(new DocumentFormat.OpenXml.Drawing.Paragraph(new DocumentFormat.OpenXml.Drawing.Run(new Text("IgA肾病3年进展风险评估说明书"))));
                body.Document.AppendChild(new DocumentFormat.OpenXml.Drawing.Paragraph(new DocumentFormat.OpenXml.Drawing.Run(new Text(""))));

                var para = new DocumentFormat.OpenXml.Drawing.Paragraph(new DocumentFormat.OpenXml.Drawing.Run(new Text(@"- 本系统基于机器学习算法，辅助医生判断患者未来三年内疾病进展风险。
- 输入数据包括：年龄、性别、尿蛋白、血肌酐、高血压史、病理评分、治疗情况。
- 输出为“高风险”或“中低风险”，并提供具体概率。
- 本模型不替代临床决策，仅供参考。")));
                body.Document.AppendChild(para);

                body.Document.AppendChild(new DocumentFormat.OpenXml.Drawing.Paragraph(new DocumentFormat.OpenXml.Drawing.Run(new Text(""))));
                body.Document.AppendChild(new DocumentFormat.OpenXml.Drawing.Paragraph(new DocumentFormat.OpenXml.Drawing.Run(new Text("💡 建议：高风险患者应考虑强化干预（如靶向药物、免疫抑制剂）。"))));

                body.Document.Save();
            }
        }

    }
}