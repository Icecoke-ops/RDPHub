namespace remoteHub
{
    partial class MainVew
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            group_filter = new ComboBox();
            dataGridView1 = new DataGridView();
            statusColumn = new DataGridViewTextBoxColumn();
            Index = new DataGridViewTextBoxColumn();
            label = new DataGridViewTextBoxColumn();
            ip = new DataGridViewTextBoxColumn();
            user = new DataGridViewTextBoxColumn();
            passward = new DataGridViewTextBoxColumn();
            contextMenuStrip1 = new ContextMenuStrip(components);
            menuConnect = new ToolStripMenuItem();
            toolStripSeparator1 = new ToolStripSeparator();
            menuEdit = new ToolStripMenuItem();
            menuCopyPass = new ToolStripMenuItem();
            menuDel = new ToolStripMenuItem();
            addButton = new Button();
            delButton = new Button();
            editButton = new Button();
            panelTop = new Panel();
            panelSearchWrapper = new Panel();
            panelSearchInner = new Panel();
            txtSearch = new TextBox();
            labelSearch = new Label();
            panelFilterWrapper = new Panel();
            panelFilterInner = new Panel();
            panelSeparator = new Panel();
            labelFilter = new Label();
            panelGridWrapper = new Panel();
            statusTimer = new System.Windows.Forms.Timer(components);
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            contextMenuStrip1.SuspendLayout();
            panelTop.SuspendLayout();
            panelSearchWrapper.SuspendLayout();
            panelSearchInner.SuspendLayout();
            panelFilterWrapper.SuspendLayout();
            panelFilterInner.SuspendLayout();
            panelGridWrapper.SuspendLayout();
            SuspendLayout();
            // 
            // group_filter
            // 
            group_filter.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            group_filter.BackColor = Color.White;
            group_filter.DropDownStyle = ComboBoxStyle.DropDownList;
            group_filter.FlatStyle = FlatStyle.Flat;
            group_filter.Font = new Font("Microsoft YaHei UI", 11F);
            group_filter.FormattingEnabled = true;
            group_filter.Location = new Point(2, 1);
            group_filter.Name = "group_filter";
            group_filter.Size = new Size(134, 28);
            group_filter.TabIndex = 0;
            group_filter.SelectedIndexChanged += group_filter_SelectedIndexChanged;
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.AllowUserToResizeRows = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.BackgroundColor = Color.White;
            dataGridView1.BorderStyle = BorderStyle.None;
            dataGridView1.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(242, 245, 250);
            dataGridViewCellStyle1.Font = new Font("Microsoft YaHei UI", 10F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.DimGray;
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(242, 245, 250);
            dataGridViewCellStyle1.SelectionForeColor = Color.DimGray;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dataGridView1.ColumnHeadersHeight = 34;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { statusColumn, Index, label, ip, user, passward });
            dataGridView1.ContextMenuStrip = contextMenuStrip1;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = Color.White;
            dataGridViewCellStyle2.Font = new Font("Microsoft YaHei UI", 10F);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(71, 69, 94);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(231, 229, 255);
            dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(71, 69, 94);
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dataGridView1.DefaultCellStyle = dataGridViewCellStyle2;
            dataGridView1.Dock = DockStyle.Fill;
            dataGridView1.EnableHeadersVisualStyles = false;
            dataGridView1.GridColor = Color.FromArgb(224, 224, 224);
            dataGridView1.Location = new Point(1, 1);
            dataGridView1.MultiSelect = false;
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.RowTemplate.Height = 29;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.Size = new Size(810, 361);
            dataGridView1.TabIndex = 1;
            dataGridView1.CellMouseDoubleClick += dataGridView1_CellMouseDoubleClick;
            dataGridView1.MouseDown += dataGridView1_MouseDown;
            // 
            // statusColumn
            // 
            statusColumn.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            statusColumn.FillWeight = 40F;
            statusColumn.HeaderText = "状态";
            statusColumn.Name = "statusColumn";
            statusColumn.ReadOnly = true;
            statusColumn.Width = 50;
            // 
            // Index
            // 
            Index.HeaderText = "索引";
            Index.Name = "Index";
            Index.Visible = false;
            // 
            // label
            // 
            label.HeaderText = "标签";
            label.Name = "label";
            // 
            // ip
            // 
            ip.HeaderText = "IP地址";
            ip.Name = "ip";
            // 
            // user
            // 
            user.HeaderText = "用户名";
            user.Name = "user";
            // 
            // passward
            // 
            passward.HeaderText = "密码";
            passward.Name = "passward";
            // 
            // contextMenuStrip1
            // 
            contextMenuStrip1.Items.AddRange(new ToolStripItem[] { menuConnect, toolStripSeparator1, menuEdit, menuCopyPass, menuDel });
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.Size = new Size(125, 98);
            // 
            // menuConnect
            // 
            menuConnect.Font = new Font("Microsoft YaHei UI", 9F, FontStyle.Bold);
            menuConnect.Name = "menuConnect";
            menuConnect.Size = new Size(124, 22);
            menuConnect.Text = "连接";
            menuConnect.Click += menuConnect_Click;
            // 
            // toolStripSeparator1
            // 
            toolStripSeparator1.Name = "toolStripSeparator1";
            toolStripSeparator1.Size = new Size(121, 6);
            // 
            // menuEdit
            // 
            menuEdit.Name = "menuEdit";
            menuEdit.Size = new Size(124, 22);
            menuEdit.Text = "编辑";
            menuEdit.Click += editButton_Click;
            // 
            // menuCopyPass
            // 
            menuCopyPass.Name = "menuCopyPass";
            menuCopyPass.Size = new Size(124, 22);
            menuCopyPass.Text = "复制密码";
            menuCopyPass.Click += menuCopyPass_Click;
            // 
            // menuDel
            // 
            menuDel.ForeColor = Color.Red;
            menuDel.Name = "menuDel";
            menuDel.Size = new Size(124, 22);
            menuDel.Text = "删除";
            menuDel.Click += delButton_Click;
            // 
            // addButton
            // 
            addButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            addButton.BackColor = Color.FromArgb(0, 120, 215);
            addButton.Cursor = Cursors.Hand;
            addButton.FlatAppearance.BorderSize = 0;
            addButton.FlatStyle = FlatStyle.Flat;
            addButton.Font = new Font("Microsoft YaHei UI", 9.5F, FontStyle.Bold);
            addButton.ForeColor = Color.White;
            addButton.Location = new Point(515, 14);
            addButton.Name = "addButton";
            addButton.Size = new Size(90, 32);
            addButton.TabIndex = 1;
            addButton.Text = "添加";
            addButton.UseVisualStyleBackColor = false;
            addButton.Click += addButton_Click;
            // 
            // delButton
            // 
            delButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            delButton.BackColor = Color.FromArgb(253, 237, 237);
            delButton.Cursor = Cursors.Hand;
            delButton.FlatAppearance.BorderSize = 0;
            delButton.FlatStyle = FlatStyle.Flat;
            delButton.Font = new Font("Microsoft YaHei UI", 9.5F);
            delButton.ForeColor = Color.FromArgb(211, 47, 47);
            delButton.Location = new Point(717, 14);
            delButton.Name = "delButton";
            delButton.Size = new Size(90, 32);
            delButton.TabIndex = 3;
            delButton.Text = "删除";
            delButton.UseVisualStyleBackColor = false;
            delButton.Click += delButton_Click;
            // 
            // editButton
            // 
            editButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            editButton.BackColor = Color.FromArgb(240, 240, 240);
            editButton.Cursor = Cursors.Hand;
            editButton.FlatAppearance.BorderColor = Color.FromArgb(224, 224, 224);
            editButton.FlatStyle = FlatStyle.Flat;
            editButton.Font = new Font("Microsoft YaHei UI", 9.5F);
            editButton.ForeColor = Color.FromArgb(64, 64, 64);
            editButton.Location = new Point(616, 14);
            editButton.Name = "editButton";
            editButton.Size = new Size(90, 32);
            editButton.TabIndex = 2;
            editButton.Text = "编辑";
            editButton.UseVisualStyleBackColor = false;
            editButton.Click += editButton_Click;
            // 
            // panelTop
            // 
            panelTop.Controls.Add(panelSearchWrapper);
            panelTop.Controls.Add(labelSearch);
            panelTop.Controls.Add(panelFilterWrapper);
            panelTop.Controls.Add(panelSeparator);
            panelTop.Controls.Add(labelFilter);
            panelTop.Controls.Add(addButton);
            panelTop.Controls.Add(editButton);
            panelTop.Controls.Add(delButton);
            panelTop.Dock = DockStyle.Top;
            panelTop.Location = new Point(10, 5);
            panelTop.Name = "panelTop";
            panelTop.Size = new Size(812, 62);
            panelTop.TabIndex = 0;
            // 
            // panelSearchWrapper
            // 
            panelSearchWrapper.BackColor = Color.FromArgb(224, 224, 224);
            panelSearchWrapper.Controls.Add(panelSearchInner);
            panelSearchWrapper.Location = new Point(310, 14);
            panelSearchWrapper.Name = "panelSearchWrapper";
            panelSearchWrapper.Padding = new Padding(1);
            panelSearchWrapper.Size = new Size(180, 32);
            panelSearchWrapper.TabIndex = 7;
            // 
            // panelSearchInner
            // 
            panelSearchInner.BackColor = Color.White;
            panelSearchInner.Controls.Add(txtSearch);
            panelSearchInner.Dock = DockStyle.Fill;
            panelSearchInner.Location = new Point(1, 1);
            panelSearchInner.Name = "panelSearchInner";
            panelSearchInner.Size = new Size(178, 30);
            panelSearchInner.TabIndex = 0;
            // 
            // txtSearch
            // 
            txtSearch.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtSearch.BorderStyle = BorderStyle.None;
            txtSearch.Font = new Font("Microsoft YaHei UI", 11F);
            txtSearch.Location = new Point(5, 5);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "搜索标签或IP...";
            txtSearch.Size = new Size(168, 19);
            txtSearch.TabIndex = 0;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // labelSearch
            // 
            labelSearch.AutoSize = true;
            labelSearch.Font = new Font("Microsoft YaHei UI", 10F, FontStyle.Bold);
            labelSearch.ForeColor = Color.FromArgb(64, 64, 64);
            labelSearch.Location = new Point(255, 20);
            labelSearch.Name = "labelSearch";
            labelSearch.Size = new Size(51, 19);
            labelSearch.TabIndex = 8;
            labelSearch.Text = "搜索：";
            // 
            // panelFilterWrapper
            // 
            panelFilterWrapper.BackColor = Color.FromArgb(224, 224, 224);
            panelFilterWrapper.Controls.Add(panelFilterInner);
            panelFilterWrapper.Location = new Point(85, 14);
            panelFilterWrapper.Name = "panelFilterWrapper";
            panelFilterWrapper.Padding = new Padding(1);
            panelFilterWrapper.Size = new Size(140, 32);
            panelFilterWrapper.TabIndex = 6;
            // 
            // panelFilterInner
            // 
            panelFilterInner.BackColor = Color.White;
            panelFilterInner.Controls.Add(group_filter);
            panelFilterInner.Dock = DockStyle.Fill;
            panelFilterInner.Location = new Point(1, 1);
            panelFilterInner.Name = "panelFilterInner";
            panelFilterInner.Size = new Size(138, 30);
            panelFilterInner.TabIndex = 0;
            // 
            // panelSeparator
            // 
            panelSeparator.BackColor = Color.FromArgb(224, 224, 224);
            panelSeparator.Dock = DockStyle.Bottom;
            panelSeparator.Location = new Point(0, 61);
            panelSeparator.Name = "panelSeparator";
            panelSeparator.Size = new Size(812, 1);
            panelSeparator.TabIndex = 5;
            // 
            // labelFilter
            // 
            labelFilter.AutoSize = true;
            labelFilter.Font = new Font("Microsoft YaHei UI", 10F, FontStyle.Bold);
            labelFilter.ForeColor = Color.FromArgb(64, 64, 64);
            labelFilter.Location = new Point(5, 20);
            labelFilter.Name = "labelFilter";
            labelFilter.Size = new Size(79, 19);
            labelFilter.TabIndex = 4;
            labelFilter.Text = "筛选分组：";
            // 
            // panelGridWrapper
            // 
            panelGridWrapper.BackColor = Color.FromArgb(224, 224, 224);
            panelGridWrapper.Controls.Add(dataGridView1);
            panelGridWrapper.Dock = DockStyle.Fill;
            panelGridWrapper.Location = new Point(10, 67);
            panelGridWrapper.Name = "panelGridWrapper";
            panelGridWrapper.Padding = new Padding(1);
            panelGridWrapper.Size = new Size(812, 368);
            panelGridWrapper.TabIndex = 5;
            // 
            // statusTimer
            // 
            statusTimer.Interval = 15000;
            statusTimer.Tick += statusTimer_Tick;
            // 
            // MainVew
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(832, 445);
            Controls.Add(panelGridWrapper);
            Controls.Add(panelTop);
            Name = "MainVew";
            Padding = new Padding(10, 5, 10, 10);
            StartPosition = FormStartPosition.CenterScreen;
            Text = "RemoteHub - 远程桌面管理";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            contextMenuStrip1.ResumeLayout(false);
            panelTop.ResumeLayout(false);
            panelTop.PerformLayout();
            panelSearchWrapper.ResumeLayout(false);
            panelSearchInner.ResumeLayout(false);
            panelSearchInner.PerformLayout();
            panelFilterWrapper.ResumeLayout(false);
            panelFilterInner.ResumeLayout(false);
            panelGridWrapper.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private ComboBox group_filter;
        private DataGridView dataGridView1;
        private Button addButton;
        private Button delButton;
        private Button editButton;
        private DataGridViewTextBoxColumn statusColumn;
        private DataGridViewTextBoxColumn Index;
        private DataGridViewTextBoxColumn label;
        private DataGridViewTextBoxColumn ip;
        private DataGridViewTextBoxColumn user;
        private DataGridViewTextBoxColumn passward;
        private Panel panelTop;
        private Label labelFilter;
        private Panel panelGridWrapper;
        private Panel panelSeparator;
        private Panel panelFilterWrapper;
        private Panel panelFilterInner;
        private Label labelSearch;
        private Panel panelSearchWrapper;
        private Panel panelSearchInner;
        private TextBox txtSearch;
        private ContextMenuStrip contextMenuStrip1;
        private ToolStripMenuItem menuConnect;
        private ToolStripSeparator toolStripSeparator1;
        private ToolStripMenuItem menuEdit;
        private ToolStripMenuItem menuCopyPass;
        private ToolStripMenuItem menuDel;
        private System.Windows.Forms.Timer statusTimer;
    }
}
