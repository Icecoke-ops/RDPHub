using System.Data;
using System.Diagnostics;
using System.Reflection;

namespace remoteHub
{
    /// <summary>
    /// 应用程序主窗体：负责主界面渲染、会话列表展示及状态更新
    /// </summary>
    public partial class MainVew : Form
    {
        // 核心服务对象
        private readonly SessionService _service = new SessionService();
        // 内存中保存的所有会话项
        private List<SessionItem> _allItems = new List<SessionItem>();
        // 控制下拉框更新时的标志位，防止死循环
        private bool _isUpdating = false;
        // 用于取消正在进行的 Ping 任务
        private CancellationTokenSource? _pingCts;

        public MainVew()
        {
            InitializeComponent();
            
            // 启用 DataGridView 双缓冲提高列表滚动性能
            EnableDoubleBuffering(this.dataGridView1);
            
            this.ApplyInitialStyles();
            this.InitData();
        }

        #region 初始化与样式设置

        /// <summary>
        /// 配置窗体和控件的初始视觉风格
        /// </summary>
        private void ApplyInitialStyles()
        {
            try
            {
                this.Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"加载图标失败: {ex.Message}");
            }
            
            // 调整行高和表头高度以适配 UI
            this.dataGridView1.RowTemplate.Height = 29;
            this.dataGridView1.ColumnHeadersHeight = 34;
        }

        /// <summary>
        /// 开启控件的双缓冲 (DoubleBuffered) 属性以大幅减少闪烁
        /// </summary>
        /// <param name="control">目标控件</param>
        private void EnableDoubleBuffering(Control control)
        {
            typeof(Control).InvokeMember("DoubleBuffered",
                BindingFlags.SetProperty | BindingFlags.Instance | BindingFlags.NonPublic,
                null, control, new object[] { true });
        }

        /// <summary>
        /// 初始化应用数据，包括加载保存的会话和分组信息
        /// </summary>
        private void InitData()
        {
            _service.EnsureDirectoryExists();
            _allItems = _service.LoadSessions();
            
            this.UpdateGroupFilterItems();
            
            // 恢复上次选中的分组
            string lastGroup = _service.GetLastSelectedGroup();
            if (this.group_filter.Items.Contains(lastGroup))
            {
                this.group_filter.Text = lastGroup;
            }
            
            this.RefreshSessionList();
            
            // 启动定时状态检测器 (Ping)
            this.statusTimer.Interval = 15000; // 15秒检查一次
            this.statusTimer.Start();
        }

        #endregion

        #region 数据操作接口 (供编辑器使用)

        /// <summary>
        /// 获取指定原始索引的会话项
        /// </summary>
        public SessionItem GetItem(int index) => _allItems[index];

        /// <summary>
        /// 新增一个会话项并持久化
        /// </summary>
        public void AddItem(SessionItem item)
        {
            _allItems.Add(item);
            this.OnDataChanged();
        }

        /// <summary>
        /// 更新现有的会话项并持久化
        /// </summary>
        public void UpdateItem(int index, SessionItem item)
        {
            if (index >= 0 && index < _allItems.Count)
            {
                _allItems[index] = item;
                this.OnDataChanged();
            }
        }

        /// <summary>
        /// 删除指定的会话项并持久化
        /// </summary>
        public void DelItem(int index)
        {
            if (index >= 0 && index < _allItems.Count)
            {
                _allItems.RemoveAt(index);
                this.OnDataChanged();
            }
        }

        /// <summary>
        /// 统一处理数据变更：持久化、更新分组列表、刷新界面
        /// </summary>
        private void OnDataChanged()
        {
            _service.SaveSessions(_allItems);
            this.UpdateGroupFilterItems();
            this.RefreshSessionList();
        }

        #endregion

        #region 界面渲染逻辑

        /// <summary>
        /// 根据当前的搜索关键字和分组过滤条件，重新填充 DataGridView
        /// </summary>
        private void RefreshSessionList()
        {
            // 取消之前的 Ping 任务，防止旧结果更新到新列表
            _pingCts?.Cancel();
            _pingCts = new CancellationTokenSource();

            this.dataGridView1.Rows.Clear();
            
            string filterGroup = this.group_filter.Text;
            string keyword = this.txtSearch.Text.Trim().ToLower();

            // 批量添加行可以优化性能
            this.dataGridView1.SuspendLayout();
            try
            {
                for (int i = 0; i < _allItems.Count; i++)
                {
                    var item = _allItems[i];
                    
                    // 分组过滤
                    if (!string.IsNullOrEmpty(filterGroup) && item.group != filterGroup) continue;
                    
                    // 搜索过滤
                    if (!string.IsNullOrEmpty(keyword))
                    {
                        bool match = (item.label?.ToLower().Contains(keyword) ?? false) || 
                                     (item.IP?.ToLower().Contains(keyword) ?? false);
                        if (!match) continue;
                    }

                    int rowIndex = this.dataGridView1.Rows.Add();
                    DataGridViewRow row = this.dataGridView1.Rows[rowIndex];
                    
                    row.Cells[0].Value = "●";
                    row.Cells[0].Style.ForeColor = Color.LightGray;
                    row.Cells[0].Style.SelectionForeColor = Color.LightGray;
                    
                    row.Cells[1].Value = i; // 存储原始数组索引，用于后续操作
                    row.Cells[2].Value = item.label;
                    row.Cells[3].Value = item.IP;
                    row.Cells[4].Value = item.username;
                    row.Cells[5].Value = item.password;
                }
            }
            finally
            {
                this.dataGridView1.ResumeLayout();
            }

            // 界面重绘后立即触发在线状态检测
            _ = UpdateAllStatusesAsync(_pingCts.Token);
        }

        /// <summary>
        /// 动态更新下拉过滤框中的分组名称列表
        /// </summary>
        private void UpdateGroupFilterItems()
        {
            _isUpdating = true;
            try
            {
                string current = this.group_filter.Text;
                var groups = _allItems.Select(s => s.group)
                                     .Where(g => !string.IsNullOrEmpty(g))
                                     .Distinct()
                                     .OrderBy(g => g)
                                     .ToList();

                this.group_filter.Items.Clear();
                this.group_filter.Items.Add(""); // "全部" 选项
                foreach (var g in groups) this.group_filter.Items.Add(g);

                // 尝试还原之前的选中项
                if (this.group_filter.Items.Contains(current))
                {
                    this.group_filter.Text = current;
                }
            }
            finally
            {
                _isUpdating = false;
            }
        }

        #endregion

        #region 在线状态检测逻辑

        /// <summary>
        /// 异步更新列表内所有主机的在线状态图标和提示
        /// </summary>
        private async Task UpdateAllStatusesAsync(CancellationToken ct)
        {
            // 获取当前显示的行快照
            var rows = this.dataGridView1.Rows.Cast<DataGridViewRow>().ToList();
            
            // 限制并行度，避免短时间大量 Ping 导致系统拥堵
            var tasks = rows.Select(async row =>
            {
                if (ct.IsCancellationRequested) return;

                string? ip = row.Cells[3].Value?.ToString();
                if (string.IsNullOrEmpty(ip)) return;

                var (online, latency) = await _service.PingHostAsync(ip);

                if (ct.IsCancellationRequested) return;

                // 线程安全地更新 UI
                if (this.IsHandleCreated)
                {
                    this.BeginInvoke(new Action(() => 
                    {
                        if (!ct.IsCancellationRequested)
                            UpdateRowStatusDisplay(row, ip, online, latency);
                    }));
                }
            });

            await Task.WhenAll(tasks);
        }

        /// <summary>
        /// 更新单个 DataGridViewRow 的状态显示样式
        /// </summary>
        private void UpdateRowStatusDisplay(DataGridViewRow row, string targetIp, bool online, long latency)
        {
            // 校验行索引和 IP 以确保数据没有在刷新期间偏移
            if (row.Index < 0 || row.Cells[3].Value?.ToString() != targetIp) return;

            var cell = row.Cells[0];
            if (online)
            {
                cell.Style.ForeColor = Color.LimeGreen;
                cell.Style.SelectionForeColor = Color.LimeGreen;
                cell.ToolTipText = $"在线 (响应时间: {latency}ms)";
            }
            else
            {
                cell.Style.ForeColor = Color.Red;
                cell.Style.SelectionForeColor = Color.Red;
                cell.ToolTipText = "无法连接";
            }
        }

        #endregion

        #region 控件事件处理

        /// <summary>
        /// 点击添加按钮
        /// </summary>
        private void addButton_Click(object sender, EventArgs e)
        {
            new SessionEditor(this).ShowDialog();
        }

        /// <summary>
        /// 点击编辑按钮
        /// </summary>
        private void editButton_Click(object sender, EventArgs e)
        {
            if (this.dataGridView1.CurrentRow != null)
            {
                int index = Convert.ToInt32(this.dataGridView1.CurrentRow.Cells[1].Value);
                new SessionEditor(this, index).ShowDialog();
            }
        }

        /// <summary>
        /// 点击删除按钮
        /// </summary>
        private void delButton_Click(object sender, EventArgs e)
        {
            if (this.dataGridView1.CurrentRow != null)
            {
                if (MessageBox.Show("确定要删除选中的会话吗？", "确认删除", 
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    int index = Convert.ToInt32(this.dataGridView1.CurrentRow.Cells[1].Value);
                    this.DelItem(index);
                }
            }
        }

        /// <summary>
        /// 表格双击：发起远程连接
        /// </summary>
        private async void dataGridView1_CellMouseDoubleClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                int originalIndex = Convert.ToInt32(this.dataGridView1.Rows[e.RowIndex].Cells[1].Value);
                try
                {
                    await _service.ConnectAsync(_allItems[originalIndex]);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "连接失败", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        /// <summary>
        /// 筛选分组改变时触发
        /// </summary>
        private void group_filter_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_isUpdating) return;
            _service.SaveSelectedGroup(this.group_filter.Text);
            this.RefreshSessionList();
        }

        /// <summary>
        /// 搜索文本框改变时触发
        /// </summary>
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            this.RefreshSessionList();
        }

        /// <summary>
        /// 表格右键菜单：选中对应行
        /// </summary>
        private void dataGridView1_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                var hit = dataGridView1.HitTest(e.X, e.Y);
                if (hit.RowIndex >= 0)
                {
                    dataGridView1.ClearSelection();
                    dataGridView1.Rows[hit.RowIndex].Selected = true;
                    // 设置当前焦点单元格，确保 ContextMenu 操作的是这一行
                    dataGridView1.CurrentCell = dataGridView1.Rows[hit.RowIndex].Cells[2];
                }
            }
        }

        /// <summary>
        /// 菜单项：连接
        /// </summary>
        private async void menuConnect_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                int index = Convert.ToInt32(this.dataGridView1.CurrentRow.Cells[1].Value);
                await _service.ConnectAsync(_allItems[index]);
            }
        }

        /// <summary>
        /// 菜单项：复制密码
        /// </summary>
        private void menuCopyPass_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                string? pass = dataGridView1.CurrentRow.Cells[5].Value?.ToString();
                if (!string.IsNullOrEmpty(pass))
                {
                    Clipboard.SetText(pass);
                }
            }
        }

        /// <summary>
        /// 定时刷新所有状态
        /// </summary>
        private void statusTimer_Tick(object sender, EventArgs e)
        {
            _ = UpdateAllStatusesAsync(_pingCts?.Token ?? CancellationToken.None);
        }

        /// <summary>
        /// 退出时清理资源
        /// </summary>
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            _pingCts?.Cancel();
            _service.Dispose();
            base.OnFormClosing(e);
        }

        #endregion
    }
}
