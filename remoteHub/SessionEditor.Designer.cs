namespace remoteHub
{
    partial class SessionEditor
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            dataGridView1 = new DataGridView();
            key = new DataGridViewTextBoxColumn();
            value = new DataGridViewTextBoxColumn();
            saveButton = new Button();
            panelGridWrapper = new Panel();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            panelGridWrapper.SuspendLayout();
            SuspendLayout();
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
            dataGridView1.ColumnHeadersHeight = 40;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { key, value });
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
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.RowTemplate.Height = 35;
            dataGridView1.Size = new Size(358, 255);
            dataGridView1.TabIndex = 0;
            // 
            // key
            // 
            key.FillWeight = 50F;
            key.HeaderText = "配置名称";
            key.Name = "key";
            key.ReadOnly = true;
            key.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // value
            // 
            value.HeaderText = "配置内容";
            value.Name = "value";
            value.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // saveButton
            // 
            saveButton.BackColor = Color.FromArgb(0, 120, 215);
            saveButton.FlatAppearance.BorderSize = 0;
            saveButton.FlatStyle = FlatStyle.Flat;
            saveButton.Font = new Font("Microsoft YaHei UI", 10F, FontStyle.Bold);
            saveButton.ForeColor = Color.White;
            saveButton.Location = new Point(11, 275);
            saveButton.Name = "saveButton";
            saveButton.Size = new Size(360, 39);
            saveButton.TabIndex = 1;
            saveButton.Text = "保存配置";
            saveButton.UseVisualStyleBackColor = false;
            saveButton.Click += save_Click;
            // 
            // panelGridWrapper
            // 
            panelGridWrapper.BackColor = Color.Silver;
            panelGridWrapper.Controls.Add(dataGridView1);
            panelGridWrapper.Location = new Point(12, 12);
            panelGridWrapper.Name = "panelGridWrapper";
            panelGridWrapper.Padding = new Padding(1);
            panelGridWrapper.Size = new Size(360, 257);
            panelGridWrapper.TabIndex = 2;
            // 
            // SessionEditor
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(384, 327);
            Controls.Add(panelGridWrapper);
            Controls.Add(saveButton);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "SessionEditor";
            Padding = new Padding(10);
            StartPosition = FormStartPosition.CenterParent;
            Text = "编辑远程会话";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            panelGridWrapper.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dataGridView1;
        private Button saveButton;
        private DataGridViewTextBoxColumn key;
        private DataGridViewTextBoxColumn value;
        private Panel panelGridWrapper;
    }
}
