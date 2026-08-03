namespace remoteHub
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();

            // 首次启动时创建数据保存目录，并提示用户数据以明文方式存储
            using (var bootService = new SessionService())
            {
                if (bootService.EnsureDirectoryExists())
                {
                    MessageBox.Show(
                        "首次启动：已创建数据保存目录。\n\n" +
                        $"目录位置：{SessionService.GetDataDirectory()}\n\n" +
                        "安全警告：会话信息（包含密码）将以明文形式保存在本地文件中，\n" +
                        "请确保该目录仅本人可访问，注意保管，谨防泄露！",
                        "安全提示",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
            }

            Application.Run(new MainVew());
        }
    }
}