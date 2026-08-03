using System.Net;
using System.Text.RegularExpressions;

namespace remoteHub
{
    /// <summary>
    /// 会话编辑/新增对话框：负责会话信息的输入校验与提交
    /// </summary>
    public partial class SessionEditor : Form
    {
        // 配置项名称映射
        private static readonly string[] NAMES = ["IP地址", "用户名", "密码", "标签", "分组"];

        private readonly MainVew _mainView;
        private readonly int _itemIndex;

        /// <summary>
        /// 构造函数：用于新增会话
        /// </summary>
        /// <param name="mainView">主窗体引用，用于回调数据更新</param>
        public SessionEditor(MainVew mainView)
        {
            InitializeComponent();
            
            // 设置窗体图标
            try { this.Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath); } catch { }
            
            _mainView = mainView;
            _itemIndex = -1; // -1 表示新增模式
            this.InitEditorGrid();
        }

        /// <summary>
        /// 构造函数：用于编辑现有会话
        /// </summary>
        /// <param name="mainView">主窗体引用</param>
        /// <param name="index">要编辑的会话在原始列表中的索引</param>
        public SessionEditor(MainVew mainView, int index)
        {
            InitializeComponent();
            
            // 设置窗体图标
            try { this.Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath); } catch { }
            
            _mainView = mainView;
            _itemIndex = index;
            this.InitEditorGrid();
            this.LoadSessionData(index);
        }

        /// <summary>
        /// 初始化编辑器内的配置表格，生成对应的配置行
        /// </summary>
        private void InitEditorGrid()
        {
            this.dataGridView1.Rows.Clear();
            foreach (string name in NAMES)
            {
                int rowIndex = this.dataGridView1.Rows.Add();
                this.dataGridView1.Rows[rowIndex].Cells[0].Value = name; // 设置左侧标题列
            }
        }

        /// <summary>
        /// 将现有会话的数据加载到表格中以供编辑
        /// </summary>
        /// <param name="index">会话索引</param>
        private void LoadSessionData(int index)
        {
            SessionItem item = _mainView.GetItem(index);
            // 假设列名为 "value" 的列用于输入
            this.dataGridView1.Rows[0].Cells["value"].Value = item.IP;
            this.dataGridView1.Rows[1].Cells["value"].Value = item.username;
            this.dataGridView1.Rows[2].Cells["value"].Value = item.password;
            this.dataGridView1.Rows[3].Cells["value"].Value = item.label;
            this.dataGridView1.Rows[4].Cells["value"].Value = item.group;
        }

        /// <summary>
        /// “保存配置”按钮点击事件：执行数据校验并提交给主窗体
        /// </summary>
        private void save_Click(object sender, EventArgs e)
        {
            // 在获取值之前，先结束单元格编辑以确保所有输入都已提交到数据源
            this.dataGridView1.EndEdit();

            var ip = GetCellValue(0);
            var user = GetCellValue(1);
            var pass = GetCellValue(2);
            var label = GetCellValue(3);
            var group = GetCellValue(4);

            // 1. 基础非空校验
            if (string.IsNullOrWhiteSpace(ip)) { MessageBox.Show("请填写 IP 地址", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
            if (string.IsNullOrWhiteSpace(user)) { MessageBox.Show("请填写用户名", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
            if (string.IsNullOrWhiteSpace(pass)) { MessageBox.Show("请填写密码", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }

            // 2. IPv4 格式校验
            string ipPattern = @"^((25[0-5]|2[0-4]\d|[01]?\d\d?)\.){3}(25[0-5]|2[0-4]\d|[01]?\d\d?)$";
            if (!Regex.IsMatch(ip, ipPattern))
            {
                MessageBox.Show("请输入有效的 IPv4 地址 (例如: 192.168.1.1)", "格式错误", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 构造新的会话项
            SessionItem item = new SessionItem(ip, user, pass, label, group);

            // 提交数据
            if (_itemIndex != -1)
                _mainView.UpdateItem(_itemIndex, item); // 更新
            else
                _mainView.AddItem(item); // 新增

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        /// <summary>
        /// 安全地获取指定行的输入值
        /// </summary>
        /// <param name="rowIndex">行号</param>
        /// <returns>修剪后的字符串内容</returns>
        private string GetCellValue(int rowIndex)
        {
            if (rowIndex < 0 || rowIndex >= this.dataGridView1.Rows.Count) return string.Empty;
            return this.dataGridView1.Rows[rowIndex].Cells["value"].Value?.ToString()?.Trim() ?? string.Empty;
        }
    }
}
