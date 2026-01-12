namespace wangka
{
    partial class SelectAdapter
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
            components = new System.ComponentModel.Container();
            ListViewItem listViewItem6 = new ListViewItem("1", "enable");
            ListViewItem listViewItem7 = new ListViewItem("2", "enable");
            ListViewItem listViewItem8 = new ListViewItem("3", "disable");
            ListViewItem listViewItem9 = new ListViewItem("4", "disable");
            ListViewItem listViewItem10 = new ListViewItem("5", "disable");
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SelectAdapter));
            uiButton1 = new Sunny.UI.UIButton();
            uiLine1 = new Sunny.UI.UILine();
            listView1 = new ListView();
            imageList1 = new ImageList(components);
            uiLine2 = new Sunny.UI.UILine();
            SuspendLayout();
            // 
            // uiButton1
            // 
            uiButton1.Font = new Font("宋体", 12F, FontStyle.Regular, GraphicsUnit.Point, 134);
            uiButton1.Location = new Point(158, 358);
            uiButton1.MinimumSize = new Size(1, 1);
            uiButton1.Name = "uiButton1";
            uiButton1.Size = new Size(128, 44);
            uiButton1.TabIndex = 2;
            uiButton1.Text = "确定";
            uiButton1.TipsFont = new Font("宋体", 9F, FontStyle.Regular, GraphicsUnit.Point, 134);
            uiButton1.Click += uiButton1_Click;
            // 
            // uiLine1
            // 
            uiLine1.BackColor = Color.Transparent;
            uiLine1.Font = new Font("宋体", 12F, FontStyle.Regular, GraphicsUnit.Point, 134);
            uiLine1.ForeColor = Color.Red;
            uiLine1.Location = new Point(52, 72);
            uiLine1.MinimumSize = new Size(1, 1);
            uiLine1.Name = "uiLine1";
            uiLine1.Size = new Size(348, 29);
            uiLine1.TabIndex = 4;
            uiLine1.Text = "请设置外网";
            // 
            // listView1
            // 
            listView1.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            listView1.BackColor = Color.FromArgb(243, 249, 255);
            listView1.BorderStyle = BorderStyle.None;
            listView1.ForeColor = SystemColors.MenuHighlight;
            listView1.Items.AddRange(new ListViewItem[] { listViewItem6, listViewItem7, listViewItem8, listViewItem9, listViewItem10 });
            listView1.LargeImageList = imageList1;
            listView1.Location = new Point(19, 105);
            listView1.MultiSelect = false;
            listView1.Name = "listView1";
            listView1.Size = new Size(484, 248);
            listView1.TabIndex = 5;
            listView1.UseCompatibleStateImageBehavior = false;
            listView1.MouseUp += listView1_MouseUp;
            // 
            // imageList1
            // 
            imageList1.ColorDepth = ColorDepth.Depth32Bit;
            imageList1.ImageStream = (ImageListStreamer)resources.GetObject("imageList1.ImageStream");
            imageList1.TransparentColor = Color.Transparent;
            imageList1.Images.SetKeyName(0, "disable");
            imageList1.Images.SetKeyName(1, "enable");
            // 
            // uiLine2
            // 
            uiLine2.BackColor = Color.Transparent;
            uiLine2.Font = new Font("宋体", 12F, FontStyle.Regular, GraphicsUnit.Point, 134);
            uiLine2.ForeColor = Color.Red;
            uiLine2.Location = new Point(52, 323);
            uiLine2.MinimumSize = new Size(1, 1);
            uiLine2.Name = "uiLine2";
            uiLine2.Size = new Size(348, 29);
            uiLine2.TabIndex = 6;
            uiLine2.Text = "请设置内网";
            // 
            // SelectAdapter
            // 
            AllowAddControlOnTitle = true;
            AutoScaleMode = AutoScaleMode.None;
            ClientSize = new Size(490, 423);
            Controls.Add(uiLine2);
            Controls.Add(listView1);
            Controls.Add(uiLine1);
            Controls.Add(uiButton1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "SelectAdapter";
            Padding = new Padding(0, 55, 0, 0);
            Text = "请选择其中一个设置为外网卡:";
            TitleFont = new Font("华文中宋", 18F, FontStyle.Regular, GraphicsUnit.Point, 134);
            TitleHeight = 55;
            ZoomScaleRect = new Rectangle(15, 15, 800, 450);
            Load += SelectAdapter_Load;
            ResumeLayout(false);
        }

        #endregion
        private Sunny.UI.UIButton uiButton1;
        private Sunny.UI.UILine uiLine1;
        private ListView listView1;
        private ImageList imageList1;
        private Sunny.UI.UILine uiLine2;
    }
}