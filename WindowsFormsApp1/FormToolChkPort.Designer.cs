namespace knockSharp
{
    partial class FormToolChkPort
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormToolChkPort));
            this.textBox_addr = new System.Windows.Forms.TextBox();
            this.label_addr = new System.Windows.Forms.Label();
            this.listView1 = new System.Windows.Forms.ListView();
            this.columnHeader1 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader2 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.button_chk = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.button_add_port = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.textBox_port = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.textBox_des = new System.Windows.Forms.TextBox();
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.ToolStripButton_save = new System.Windows.Forms.ToolStripButton();
            this.создатьToolStripButton = new System.Windows.Forms.ToolStripButton();
            this.batt_delitem = new System.Windows.Forms.ToolStripMenuItem();
            this.ToolStripButton_export = new System.Windows.Forms.ToolStripButton();
            this.открытьToolStripButton = new System.Windows.Forms.ToolStripButton();
            this.toolStripButton_add_def_ports = new System.Windows.Forms.ToolStripButton();
            this.groupBox1.SuspendLayout();
            this.toolStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // textBox_addr
            // 
            this.textBox_addr.Location = new System.Drawing.Point(12, 40);
            this.textBox_addr.Name = "textBox_addr";
            this.textBox_addr.Size = new System.Drawing.Size(156, 20);
            this.textBox_addr.TabIndex = 0;
            this.textBox_addr.Tag = "Адрес";
            // 
            // label_addr
            // 
            this.label_addr.AutoSize = true;
            this.label_addr.Location = new System.Drawing.Point(12, 25);
            this.label_addr.Name = "label_addr";
            this.label_addr.Size = new System.Drawing.Size(41, 13);
            this.label_addr.TabIndex = 2;
            this.label_addr.Text = "Адрес:";
            // 
            // listView1
            // 
            this.listView1.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader1,
            this.columnHeader2});
            this.listView1.HideSelection = false;
            this.listView1.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.listView1.Location = new System.Drawing.Point(12, 84);
            this.listView1.MultiSelect = false;
            this.listView1.Name = "listView1";
            this.listView1.Size = new System.Drawing.Size(237, 122);
            this.listView1.TabIndex = 3;
            this.listView1.UseCompatibleStateImageBehavior = false;
            this.listView1.View = System.Windows.Forms.View.Details;
            this.listView1.SelectedIndexChanged += new System.EventHandler(this.listView1_SelectedIndexChanged);
            this.listView1.DoubleClick += new System.EventHandler(this.listView1_DoubleClick);
            this.listView1.KeyDown += new System.Windows.Forms.KeyEventHandler(this.listView1_KeyDown);
            // 
            // columnHeader1
            // 
            this.columnHeader1.Tag = "Port";
            this.columnHeader1.Text = "Порт";
            // 
            // columnHeader2
            // 
            this.columnHeader2.Tag = "Descript";
            this.columnHeader2.Text = "Описание";
            this.columnHeader2.Width = 104;
            // 
            // button_chk
            // 
            this.button_chk.Location = new System.Drawing.Point(174, 38);
            this.button_chk.Name = "button_chk";
            this.button_chk.Size = new System.Drawing.Size(75, 23);
            this.button_chk.TabIndex = 4;
            this.button_chk.Text = "Проверить";
            this.button_chk.UseVisualStyleBackColor = true;
            this.button_chk.Click += new System.EventHandler(this.button_chk_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 68);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(85, 13);
            this.label1.TabIndex = 5;
            this.label1.Text = "Список портов:";
            // 
            // button_add_port
            // 
            this.button_add_port.Location = new System.Drawing.Point(6, 52);
            this.button_add_port.Name = "button_add_port";
            this.button_add_port.Size = new System.Drawing.Size(225, 23);
            this.button_add_port.TabIndex = 7;
            this.button_add_port.Text = "Добавить";
            this.button_add_port.UseVisualStyleBackColor = true;
            this.button_add_port.Click += new System.EventHandler(this.button_add_port_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.textBox_port);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.textBox_des);
            this.groupBox1.Controls.Add(this.button_add_port);
            this.groupBox1.Location = new System.Drawing.Point(12, 212);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(237, 83);
            this.groupBox1.TabIndex = 8;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Cобственый порт:";
            // 
            // textBox_port
            // 
            this.textBox_port.Location = new System.Drawing.Point(9, 29);
            this.textBox_port.Name = "textBox_port";
            this.textBox_port.Size = new System.Drawing.Size(76, 20);
            this.textBox_port.TabIndex = 11;
            this.textBox_port.Tag = "Порт";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(91, 16);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(60, 13);
            this.label3.TabIndex = 10;
            this.label3.Text = "Описание:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(6, 16);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(35, 13);
            this.label2.TabIndex = 9;
            this.label2.Text = "Порт:";
            // 
            // textBox_des
            // 
            this.textBox_des.Location = new System.Drawing.Point(91, 29);
            this.textBox_des.Name = "textBox_des";
            this.textBox_des.Size = new System.Drawing.Size(140, 20);
            this.textBox_des.TabIndex = 8;
            this.textBox_des.Tag = "Описание";
            // 
            // toolStrip1
            // 
            this.toolStrip1.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.ToolStripButton_save,
            this.создатьToolStripButton,
            this.batt_delitem,
            this.ToolStripButton_export,
            this.открытьToolStripButton,
            this.toolStripButton_add_def_ports});
            this.toolStrip1.Location = new System.Drawing.Point(0, 0);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.Size = new System.Drawing.Size(261, 25);
            this.toolStrip1.TabIndex = 16;
            this.toolStrip1.Text = "toolStrip1";
            // 
            // ToolStripButton_save
            // 
            this.ToolStripButton_save.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.ToolStripButton_save.Image = ((System.Drawing.Image)(resources.GetObject("ToolStripButton_save.Image")));
            this.ToolStripButton_save.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.ToolStripButton_save.Name = "ToolStripButton_save";
            this.ToolStripButton_save.Size = new System.Drawing.Size(23, 22);
            this.ToolStripButton_save.Text = "&Сохранить";
            this.ToolStripButton_save.Click += new System.EventHandler(this.ToolStripButton_save_Click);
            // 
            // создатьToolStripButton
            // 
            this.создатьToolStripButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.создатьToolStripButton.Image = ((System.Drawing.Image)(resources.GetObject("создатьToolStripButton.Image")));
            this.создатьToolStripButton.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.создатьToolStripButton.Name = "создатьToolStripButton";
            this.создатьToolStripButton.Size = new System.Drawing.Size(23, 22);
            this.создатьToolStripButton.Text = "Очистить все";
            this.создатьToolStripButton.Click += new System.EventHandler(this.ToolStripButton_Click_clear);
            // 
            // batt_delitem
            // 
            this.batt_delitem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.batt_delitem.Image = ((System.Drawing.Image)(resources.GetObject("batt_delitem.Image")));
            this.batt_delitem.Name = "batt_delitem";
            this.batt_delitem.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.batt_delitem.Size = new System.Drawing.Size(28, 25);
            this.batt_delitem.Text = "Удалить адрес";
            this.batt_delitem.ToolTipText = "Удалить выбраный элемент";
            this.batt_delitem.Click += new System.EventHandler(this.batt_delitem_Click);
            // 
            // ToolStripButton_export
            // 
            this.ToolStripButton_export.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.ToolStripButton_export.Image = ((System.Drawing.Image)(resources.GetObject("ToolStripButton_export.Image")));
            this.ToolStripButton_export.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.ToolStripButton_export.Name = "ToolStripButton_export";
            this.ToolStripButton_export.Size = new System.Drawing.Size(23, 22);
            this.ToolStripButton_export.Text = "Экспорт";
            this.ToolStripButton_export.Click += new System.EventHandler(this.ToolStripButton_export_Click);
            // 
            // открытьToolStripButton
            // 
            this.открытьToolStripButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.открытьToolStripButton.Image = ((System.Drawing.Image)(resources.GetObject("открытьToolStripButton.Image")));
            this.открытьToolStripButton.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.открытьToolStripButton.Name = "открытьToolStripButton";
            this.открытьToolStripButton.Size = new System.Drawing.Size(23, 22);
            this.открытьToolStripButton.Text = "&Открыть";
            this.открытьToolStripButton.Click += new System.EventHandler(this.ToolStripButton_Click_import);
            // 
            // toolStripButton_add_def_ports
            // 
            this.toolStripButton_add_def_ports.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.toolStripButton_add_def_ports.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.toolStripButton_add_def_ports.Image = ((System.Drawing.Image)(resources.GetObject("toolStripButton_add_def_ports.Image")));
            this.toolStripButton_add_def_ports.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripButton_add_def_ports.Name = "toolStripButton_add_def_ports";
            this.toolStripButton_add_def_ports.Size = new System.Drawing.Size(23, 22);
            this.toolStripButton_add_def_ports.Text = "Добавить стандартные порты";
            this.toolStripButton_add_def_ports.Click += new System.EventHandler(this.toolStripButton_add_def_ports_Click);
            // 
            // FormToolChkPort
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(261, 300);
            this.Controls.Add(this.toolStrip1);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.button_chk);
            this.Controls.Add(this.listView1);
            this.Controls.Add(this.label_addr);
            this.Controls.Add(this.textBox_addr);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MaximumSize = new System.Drawing.Size(277, 339);
            this.MinimizeBox = false;
            this.MinimumSize = new System.Drawing.Size(277, 339);
            this.Name = "FormToolChkPort";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Check port (TCP)";
            this.Load += new System.EventHandler(this.FormToolChkPort_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox textBox_addr;
        private System.Windows.Forms.Label label_addr;
        private System.Windows.Forms.ListView listView1;
        private System.Windows.Forms.ColumnHeader columnHeader1;
        private System.Windows.Forms.ColumnHeader columnHeader2;
        private System.Windows.Forms.Button button_chk;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button button_add_port;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox textBox_des;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox textBox_port;
        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.ToolStripButton ToolStripButton_save;
        private System.Windows.Forms.ToolStripButton создатьToolStripButton;
        private System.Windows.Forms.ToolStripMenuItem batt_delitem;
        private System.Windows.Forms.ToolStripButton ToolStripButton_export;
        private System.Windows.Forms.ToolStripButton открытьToolStripButton;
        private System.Windows.Forms.ToolStripButton toolStripButton_add_def_ports;
    }
}