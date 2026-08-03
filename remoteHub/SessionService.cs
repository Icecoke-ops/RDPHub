using System.Diagnostics;
using System.IO;
using System.Net.NetworkInformation;

namespace remoteHub
{
    /// <summary>
    /// 提供会话管理、持久化及远程连接的核心服务
    /// </summary>
    public class SessionService : IDisposable
    {
        private static readonly string HOME_PATH = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
        private static readonly string APP_DIR = Path.Combine(HOME_PATH, ".remoteHub");
        private static readonly string SESSION_PATH = Path.Combine(APP_DIR, "sessions");
        private static readonly string SELECT_GROUP_PATH = Path.Combine(APP_DIR, "selectGroup");

        // 限制并发 Ping 数量，防止资源占用过高
        private readonly SemaphoreSlim _pingSemaphore = new SemaphoreSlim(10);
        private bool _disposed = false;

        /// <summary>
        /// 获取数据保存目录路径
        /// </summary>
        public static string GetDataDirectory() => APP_DIR;

        /// <summary>
        /// 确保必要的配置目录存在
        /// </summary>
        /// <returns>若目录为本次首次创建（首次启动）则返回 true，否则返回 false</returns>
        public bool EnsureDirectoryExists()
        {
            if (!Directory.Exists(APP_DIR))
            {
                Directory.CreateDirectory(APP_DIR);
                return true;
            }
            return false;
        }

        /// <summary>
        /// 从本地文件加载所有会话项
        /// </summary>
        /// <returns>会话列表</returns>
        public List<SessionItem> LoadSessions()
        {
            var sessions = new List<SessionItem>();
            if (!File.Exists(SESSION_PATH)) return sessions;

            try
            {
                // 使用 ReadLines 逐行读取，适合处理可能的大文件
                foreach (string line in File.ReadLines(SESSION_PATH))
                {
                    if (string.IsNullOrWhiteSpace(line)) continue;
                    
                    string[] fields = line.Split('\t');
                    if (fields.Length >= 5)
                    {
                        sessions.Add(new SessionItem(
                            fields[0], // IP
                            fields[1], // Username
                            fields[2], // Password
                            fields[3], // Label
                            fields[4]  // Group
                        ));
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"加载会话失败: {ex.Message}");
            }
            return sessions;
        }

        /// <summary>
        /// 将会话列表持久化到本地文件
        /// </summary>
        /// <param name="items">会话列表</param>
        public void SaveSessions(List<SessionItem> items)
        {
            if (items == null) return;
            try
            {
                EnsureDirectoryExists();
                var lines = items.Select(item => $"{item.IP}\t{item.username}\t{item.password}\t{item.label}\t{item.group}");
                File.WriteAllLines(SESSION_PATH, lines);
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"保存会话失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 加载上次选择的分组名称
        /// </summary>
        /// <returns>分组名称，若无则返回空字符串</returns>
        public string GetLastSelectedGroup()
        {
            try
            {
                if (File.Exists(SELECT_GROUP_PATH))
                {
                    return File.ReadAllText(SELECT_GROUP_PATH).Trim();
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"读取上次选择的分组失败: {ex.Message}");
            }
            return string.Empty;
        }

        /// <summary>
        /// 保存当前选择的分组名称
        /// </summary>
        /// <param name="groupName">分组名称</param>
        public void SaveSelectedGroup(string groupName)
        {
            try
            {
                EnsureDirectoryExists();
                File.WriteAllText(SELECT_GROUP_PATH, groupName ?? string.Empty);
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"保存分组选择失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 异步启动远程桌面连接 (RDP)
        /// </summary>
        /// <param name="item">包含连接信息的会话对象</param>
        public async Task ConnectAsync(SessionItem item)
        {
            if (item == null) return;

            await Task.Run(() =>
            {
                try
                {
                    // 1. 使用 cmdkey 保存凭据，避免弹出用户名密码输入框
                    string cmdkeyArgs = $"/add:TERMSRV/{item.IP} /user:{item.username} /pass:{item.password}";
                    ProcessStartInfo cmdkeyInfo = new ProcessStartInfo("cmdkey", cmdkeyArgs)
                    {
                        CreateNoWindow = true,
                        WindowStyle = ProcessWindowStyle.Hidden,
                        UseShellExecute = false
                    };
                    using (var process = Process.Start(cmdkeyInfo))
                    {
                        process?.WaitForExit();
                    }

                    // 2. 启动 mstsc 远程桌面程序
                    // /v 指定地址，/f 全屏模式
                    string mstscArgs = $"/v:{item.IP} /f";
                    Process.Start(new ProcessStartInfo("mstsc", mstscArgs) { UseShellExecute = true });
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"发起远程连接时出错: {ex.Message}");
                    throw; // 向上传递异常以便 UI 处理
                }
            });
        }

        /// <summary>
        /// 异步检测主机的 ICMP 在线状态
        /// </summary>
        /// <param name="ip">目标 IP 地址</param>
        /// <param name="timeout">超时时间 (毫秒)</param>
        /// <returns>返回在线状态和延迟</returns>
        public async Task<(bool online, long latency)> PingHostAsync(string ip, int timeout = 2000)
        {
            if (string.IsNullOrWhiteSpace(ip)) return (false, 0);

            await _pingSemaphore.WaitAsync();
            try
            {
                using var ping = new Ping();
                // 如果 IP 包含端口号，剥离端口只保留主机名/IP
                string host = ip.Split(':')[0];
                PingReply reply = await ping.SendPingAsync(host, timeout);
                return (reply.Status == IPStatus.Success, reply.RoundtripTime);
            }
            catch
            {
                return (false, 0);
            }
            finally
            {
                _pingSemaphore.Release();
            }
        }

        /// <summary>
        /// 释放资源
        /// </summary>
        public void Dispose()
        {
            if (!_disposed)
            {
                _pingSemaphore.Dispose();
                _disposed = true;
            }
        }
    }
}
