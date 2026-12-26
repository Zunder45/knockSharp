namespace knockSharp
{
    partial class FormMain
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormMain));
            this.button_add = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.listView1 = new System.Windows.Forms.ListView();
            this.IP = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.Port = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.UDP = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.Descript = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.textBox_ports = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.textBox_deskript = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.button_send_knock = new System.Windows.Forms.Button();
            this.textBox_ip = new System.Windows.Forms.TextBox();
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.сохранитьToolStripButton = new System.Windows.Forms.ToolStripButton();
            this.создатьToolStripButton = new System.Windows.Forms.ToolStripButton();
            this.batt_delitem = new System.Windows.Forms.ToolStripMenuItem();
            this.ToolStripButton_export = new System.Windows.Forms.ToolStripButton();
            this.открытьToolStripButton = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.ToolStripButton_about = new System.Windows.Forms.ToolStripButton();
            this.toolStripDropDownButton_tools = new System.Windows.Forms.ToolStripDropDownButton();
            this.toolStripMenuItem_ping = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem_check_port = new System.Windows.Forms.ToolStripMenuItem();
            this.checkBox1 = new System.Windows.Forms.CheckBox();
            this.toolStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // button_add
            // 
            this.button_add.Location = new System.Drawing.Point(233, 209);
            this.button_add.Name = "button_add";
            this.button_add.Size = new System.Drawing.Size(84, 23);
            this.button_add.TabIndex = 4;
            this.button_add.Text = "Добавить";
            this.button_add.UseVisualStyleBackColor = true;
            this.button_add.Click += new System.EventHandler(this.button_add_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(9, 215);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(50, 13);
            this.label1.TabIndex = 2;
            this.label1.Text = "IP адрес";
            // 
            // listView1
            // 
            this.listView1.BackgroundImageTiled = true;
            this.listView1.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.listView1.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.IP,
            this.Port,
            this.UDP,
            this.Descript});
            this.listView1.HideSelection = false;
            this.listView1.Location = new System.Drawing.Point(0, 28);
            this.listView1.MultiSelect = false;
            this.listView1.Name = "listView1";
            this.listView1.Size = new System.Drawing.Size(329, 171);
            this.listView1.TabIndex = 3;
            this.listView1.UseCompatibleStateImageBehavior = false;
            this.listView1.View = System.Windows.Forms.View.Details;
            this.listView1.SelectedIndexChanged += new System.EventHandler(this.listView1_SelectedIndexChanged);
            this.listView1.DoubleClick += new System.EventHandler(this.listView1_DoubleClick);
            this.listView1.KeyDown += new System.Windows.Forms.KeyEventHandler(this.KeyDown_del);
            // 
            // IP
            // 
            this.IP.Tag = "IP";
            this.IP.Text = "IP";
            this.IP.Width = 92;
            // 
            // Port
            // 
            this.Port.Tag = "Port";
            this.Port.Text = "Порт";
            this.Port.Width = 75;
            // 
            // UDP
            // 
            this.UDP.Tag = "UDP";
            this.UDP.Text = "UDP";
            // 
            // Descript
            // 
            this.Descript.Tag = "Descript";
            this.Descript.Text = "Описание";
            this.Descript.Width = 103;
            // 
            // textBox_ports
            // 
            this.textBox_ports.Location = new System.Drawing.Point(72, 238);
            this.textBox_ports.Name = "textBox_ports";
            this.textBox_ports.Size = new System.Drawing.Size(245, 20);
            this.textBox_ports.TabIndex = 2;
            this.textBox_ports.Tag = "Порт";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(9, 241);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(32, 13);
            this.label2.TabIndex = 5;
            this.label2.Text = "Порт";
            // 
            // textBox_deskript
            // 
            this.textBox_deskript.Location = new System.Drawing.Point(72, 264);
            this.textBox_deskript.Name = "textBox_deskript";
            this.textBox_deskript.Size = new System.Drawing.Size(245, 20);
            this.textBox_deskript.TabIndex = 3;
            this.textBox_deskript.Tag = "Описание";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(9, 267);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(57, 13);
            this.label3.TabIndex = 7;
            this.label3.Text = "Описание";
            // 
            // button_send_knock
            // 
            this.button_send_knock.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.button_send_knock.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.button_send_knock.Location = new System.Drawing.Point(12, 290);
            this.button_send_knock.Name = "button_send_knock";
            this.button_send_knock.Size = new System.Drawing.Size(305, 47);
            this.button_send_knock.TabIndex = 9;
            this.button_send_knock.Text = "Отправить";
            this.button_send_knock.UseVisualStyleBackColor = true;
            this.button_send_knock.Click += new System.EventHandler(this.button_send_knock_Click);
            // 
            // textBox_ip
            // 
            this.textBox_ip.Location = new System.Drawing.Point(72, 211);
            this.textBox_ip.Name = "textBox_ip";
            this.textBox_ip.Size = new System.Drawing.Size(100, 20);
            this.textBox_ip.TabIndex = 1;
            this.textBox_ip.Tag = "IP";
            // 
            // toolStrip1
            // 
            this.toolStrip1.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.сохранитьToolStripButton,
            this.создатьToolStripButton,
            this.batt_delitem,
            this.ToolStripButton_export,
            this.открытьToolStripButton,
            this.toolStripSeparator1,
            this.ToolStripButton_about,
            this.toolStripDropDownButton_tools});
            this.toolStrip1.Location = new System.Drawing.Point(0, 0);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.Size = new System.Drawing.Size(329, 25);
            this.toolStrip1.TabIndex = 15;
            this.toolStrip1.Text = "toolStrip1";
            // 
            // сохранитьToolStripButton
            // 
            this.сохранитьToolStripButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.сохранитьToolStripButton.Image = ((System.Drawing.Image)(resources.GetObject("сохранитьToolStripButton.Image")));
            this.сохранитьToolStripButton.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.сохранитьToolStripButton.Name = "сохранитьToolStripButton";
            this.сохранитьToolStripButton.Size = new System.Drawing.Size(23, 22);
            this.сохранитьToolStripButton.Text = "&Сохранить";
            this.сохранитьToolStripButton.Click += new System.EventHandler(this.toolStripMenuItem_Seve_Click);
            // 
            // создатьToolStripButton
            // 
            this.создатьToolStripButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.создатьToolStripButton.Image = ((System.Drawing.Image)(resources.GetObject("создатьToolStripButton.Image")));
            this.создатьToolStripButton.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.создатьToolStripButton.Name = "создатьToolStripButton";
            this.создатьToolStripButton.Size = new System.Drawing.Size(23, 22);
            this.создатьToolStripButton.Text = "Очистить все";
            this.создатьToolStripButton.Click += new System.EventHandler(this.toolStripMenuItem_ClearList_Click);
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
            this.batt_delitem.Click += new System.EventHandler(this.toolStripMenuItem_DelItem_Click);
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
            this.открытьToolStripButton.Click += new System.EventHandler(this.ToolStripButton_inport_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(6, 25);
            // 
            // ToolStripButton_about
            // 
            this.ToolStripButton_about.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.ToolStripButton_about.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.ToolStripButton_about.Image = ((System.Drawing.Image)(resources.GetObject("ToolStripButton_about.Image")));
            this.ToolStripButton_about.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.ToolStripButton_about.Name = "ToolStripButton_about";
            this.ToolStripButton_about.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.ToolStripButton_about.Size = new System.Drawing.Size(23, 22);
            this.ToolStripButton_about.Text = "О программе";
            this.ToolStripButton_about.Click += new System.EventHandler(this.ToolStripButton_about_Click);
            // 
            // toolStripDropDownButton_tools
            // 
            this.toolStripDropDownButton_tools.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.toolStripDropDownButton_tools.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.toolStripDropDownButton_tools.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripMenuItem_ping,
            this.toolStripMenuItem_check_port});
            this.toolStripDropDownButton_tools.Image = ((System.Drawing.Image)(resources.GetObject("toolStripDropDownButton_tools.Image")));
            this.toolStripDropDownButton_tools.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.toolStripDropDownButton_tools.Name = "toolStripDropDownButton_tools";
            this.toolStripDropDownButton_tools.Size = new System.Drawing.Size(29, 22);
            this.toolStripDropDownButton_tools.Text = "Инструменты";
            // 
            // toolStripMenuItem_ping
            // 
            this.toolStripMenuItem_ping.Image = ((System.Drawing.Image)(resources.GetObject("toolStripMenuItem_ping.Image")));
            this.toolStripMenuItem_ping.Name = "toolStripMenuItem_ping";
            this.toolStripMenuItem_ping.Size = new System.Drawing.Size(163, 22);
            this.toolStripMenuItem_ping.Text = "Ping";
            this.toolStripMenuItem_ping.Click += new System.EventHandler(this.toolStripMenuItem_ping_Click);
            // 
            // toolStripMenuItem_check_port
            // 
            this.toolStripMenuItem_check_port.Image = ((System.Drawing.Image)(resources.GetObject("toolStripMenuItem_check_port.Image")));
            this.toolStripMenuItem_check_port.Name = "toolStripMenuItem_check_port";
            this.toolStripMenuItem_check_port.Size = new System.Drawing.Size(163, 22);
            this.toolStripMenuItem_check_port.Text = "Check port (TCP)";
            this.toolStripMenuItem_check_port.Click += new System.EventHandler(this.toolStripMenuItem_check_port_Click);
            // 
            // checkBox1
            // 
            this.checkBox1.AutoSize = true;
            this.checkBox1.Location = new System.Drawing.Point(178, 213);
            this.checkBox1.Name = "checkBox1";
            this.checkBox1.Size = new System.Drawing.Size(49, 17);
            this.checkBox1.TabIndex = 16;
            this.checkBox1.Text = "UDP";
            this.checkBox1.UseVisualStyleBackColor = true;
            // 
            // FormMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.ClientSize = new System.Drawing.Size(329, 341);
            this.Controls.Add(this.checkBox1);
            this.Controls.Add(this.toolStrip1);
            this.Controls.Add(this.textBox_ip);
            this.Controls.Add(this.button_send_knock);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.textBox_deskript);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.textBox_ports);
            this.Controls.Add(this.listView1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.button_add);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MaximumSize = new System.Drawing.Size(345, 380);
            this.MinimizeBox = false;
            this.MinimumSize = new System.Drawing.Size(345, 380);
            this.Name = "FormMain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "knock#";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FormMain_FormClosing);
            this.Load += new System.EventHandler(this.Form_Load);
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button button_add;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ListView listView1;
        private System.Windows.Forms.ColumnHeader IP;
        private System.Windows.Forms.ColumnHeader Port;
        private System.Windows.Forms.TextBox textBox_ports;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ColumnHeader Descript;
        private System.Windows.Forms.TextBox textBox_deskript;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button button_send_knock;
        private System.Windows.Forms.TextBox textBox_ip;
        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.ToolStripMenuItem batt_delitem;
        private System.Windows.Forms.ToolStripButton сохранитьToolStripButton;
        private System.Windows.Forms.ToolStripButton создатьToolStripButton;
        private System.Windows.Forms.ToolStripButton открытьToolStripButton;
        private System.Windows.Forms.ToolStripButton ToolStripButton_about;
        private System.Windows.Forms.ToolStripButton ToolStripButton_export;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.CheckBox checkBox1;
        private System.Windows.Forms.ColumnHeader UDP;
        private System.Windows.Forms.ToolStripDropDownButton toolStripDropDownButton_tools;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem_ping;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem_check_port;
    }
}

