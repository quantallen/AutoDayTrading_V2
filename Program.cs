using System;
using System.IO;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace DayTradingSystem
{
    static class Program
    {
        /// <summary>
        /// 应用程序的主要进入点。
        /// </summary>
        [STAThread]
        static void Main()
        {
            // 注册编码提供器（支持 Big5 等编码）
            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);

            // 设定应用程序的异常处理
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += Application_ThreadException;
            AppDomain.CurrentDomain.UnhandledException += CurrentDomain_UnhandledException;

            // 启用视觉样式
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // 检查是否已有执行个体（防止重复运行）
            bool isNewInstance;
            using (var mutex = new Mutex(true, "DayTradingSystem_SingleInstance", out isNewInstance))
            {
                if (!isNewInstance)
                {
                    MessageBox.Show(
                        "系统已在执行中！\n\n如需重新启动，请先关闭现有的程序。",
                        "提示",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    return;
                }

                try
                {
                    // 执行启动前检查
                    if (!PreStartupCheck())
                    {
                        return;
                    }

                    // 启动主窗体
                    // 注意：根据你的 Form1.cs，主窗体类名是 AutoTradingMainForm
                    Application.Run(new AutoTradingMainForm());
                }
                catch (Exception ex)
                {
                    LogException(ex);
                    MessageBox.Show(
                        $"系统启动失败:\n\n{ex.Message}\n\n详细信息已记录到日志文件。",
                        "启动错误",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
        }

        /// <summary>
        /// 启动前检查
        /// </summary>
        private static bool PreStartupCheck()
        {
            try
            {
                // 检查必要的目录
                string appPath = Application.StartupPath;

                // 确保日志目录存在
                string logPath = Path.Combine(appPath, "error_logs");
                if (!Directory.Exists(logPath))
                {
                    Directory.CreateDirectory(logPath);
                }

                // 检查配置文件是否存在（可选，如果不存在会使用默认值）
                string iniFile = Path.Combine(appPath, "AutoTradeQuoteMgr.ini");
                if (!File.Exists(iniFile))
                {
                    var result = MessageBox.Show(
                        "未找到配置文件 AutoTradeQuoteMgr.ini\n\n系统将使用默认配置启动。\n建议您在首次运行后设置正确的连接参数。\n\n是否继续启动？",
                        "配置文件缺失",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Warning);

                    if (result == DialogResult.No)
                    {
                        return false;
                    }
                }

                // 检查 .NET Framework 版本（可选）
                CheckDotNetVersion();

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"启动检查时发生错误:\n\n{ex.Message}",
                    "检查错误",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return false;
            }
        }

        /// <summary>
        /// 检查 .NET Framework 版本
        /// </summary>
        private static void CheckDotNetVersion()
        {
            try
            {
                // 获取当前 .NET 版本信息
                var version = Environment.Version;

                // 如果版本过低，给出警告（可选）
                if (version.Major < 4 || (version.Major == 4 && version.Minor < 7))
                {
                    MessageBox.Show(
                        $"当前 .NET Framework 版本: {version}\n\n建议使用 .NET Framework 4.7.2 或更高版本以获得最佳性能。",
                        "版本提示",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
            }
            catch
            {
                // 忽略版本检查错误
            }
        }

        /// <summary>
        /// 处理 UI 线程异常
        /// </summary>
        private static void Application_ThreadException(object sender, ThreadExceptionEventArgs e)
        {
            LogException(e.Exception);

            MessageBox.Show(
                $"系统发生错误:\n\n{e.Exception.Message}\n\n详细信息已记录到日志文件。\n建议保存当前工作后重新启动系统。",
                "系统错误",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }

        /// <summary>
        /// 处理非 UI 线程异常
        /// </summary>
        private static void CurrentDomain_UnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            if (e.ExceptionObject is Exception ex)
            {
                LogException(ex);

                MessageBox.Show(
                    $"系统发生严重错误:\n\n{ex.Message}\n\n详细信息已记录到日志文件。\n系统即将关闭。",
                    "严重错误",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// 记录异常到日志文件
        /// </summary>
        private static void LogException(Exception ex)
        {
            try
            {
                string logPath = Path.Combine(Application.StartupPath, "error_logs");

                // 确保目录存在
                if (!Directory.Exists(logPath))
                {
                    Directory.CreateDirectory(logPath);
                }

                // 生成日志文件名（按日期）
                string fileName = $"error_{DateTime.Now:yyyyMMdd}.log";
                string filePath = Path.Combine(logPath, fileName);

                // 构建日志内容
                var logBuilder = new StringBuilder();
                logBuilder.AppendLine($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff}]");
                logBuilder.AppendLine($"Exception Type: {ex.GetType().FullName}");
                logBuilder.AppendLine($"Message: {ex.Message}");
                logBuilder.AppendLine($"Source: {ex.Source}");
                logBuilder.AppendLine($"Stack Trace:");
                logBuilder.AppendLine(ex.StackTrace);

                // 记录内部异常
                if (ex.InnerException != null)
                {
                    logBuilder.AppendLine();
                    logBuilder.AppendLine("Inner Exception:");
                    logBuilder.AppendLine($"  Type: {ex.InnerException.GetType().FullName}");
                    logBuilder.AppendLine($"  Message: {ex.InnerException.Message}");
                    logBuilder.AppendLine($"  Stack Trace:");
                    logBuilder.AppendLine($"  {ex.InnerException.StackTrace}");
                }

                logBuilder.AppendLine();
                logBuilder.AppendLine(new string('-', 80));
                logBuilder.AppendLine();

                // 写入日志文件
                File.AppendAllText(filePath, logBuilder.ToString(), Encoding.UTF8);

                // 如果文件过大（超过 10MB），创建新文件
                var fileInfo = new FileInfo(filePath);
                if (fileInfo.Length > 10 * 1024 * 1024)
                {
                    string archiveFileName = $"error_{DateTime.Now:yyyyMMdd_HHmmss}.log";
                    string archiveFilePath = Path.Combine(logPath, archiveFileName);
                    File.Move(filePath, archiveFilePath);
                }

                // 清理旧日志文件（保留最近 30 天）
                CleanOldLogFiles(logPath, 30);
            }
            catch
            {
                // 忽略日志写入错误，避免二次异常
            }
        }

        /// <summary>
        /// 清理旧的日志文件
        /// </summary>
        private static void CleanOldLogFiles(string logPath, int keepDays)
        {
            try
            {
                var cutoffDate = DateTime.Now.AddDays(-keepDays);
                var logFiles = Directory.GetFiles(logPath, "error_*.log");

                foreach (var logFile in logFiles)
                {
                    var fileInfo = new FileInfo(logFile);
                    if (fileInfo.CreationTime < cutoffDate)
                    {
                        File.Delete(logFile);
                    }
                }
            }
            catch
            {
                // 忽略清理错误
            }
        }
    }
}