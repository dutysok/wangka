using Sunny.UI;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace wangka
{
    public partial class SelectAdapter : UIForm
    {
        public SelectAdapter(string v)
        {
            InitializeComponent();
            this.uiLine1.Text = v;
            uiLine2.Visible = false;
        }

        //默认设置外网卡
        bool isOuter = true;

        private void uiButton1_Click(object sender, EventArgs e)
        {
            if (adapter != null)
            {
                if (isOuter)
                {
                
                    //MessageBox.Show(IniHelper.defaultInstance.MapFromFile<AdapterConfigInfos>("outer").netConnectionId);
                    selectedItme.Text = "已设置为外网\r\n" + selectedItme.Text;
                    selectedItme.ForeColor = Color.Green;
                    UIMessageBox.ShowInfo2("外网卡设置成功！接下来设置内网网卡！");
                    this.uiLine1.Text = "外网卡设置成功！接下来设置内网网卡！";
                    this.uiLine2.Text = "外网网卡已配置为:" +  "";
                    this.uiLine2.ForeColor = Color.Gray;
                    this.uiLine2.Visible = true;
                    isOuter = false;
                    this.Text="选择内网网卡:";
                }
                else
                {
                  
               
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                //this.DialogResult = DialogResult.OK;
                //this.Close();
            }
            else
            {
                UIMessageBox.ShowWarning2("请选择一个以太网适配器作为外网网卡！");
            }
        }
       
        public ListViewItem selectedItme { get; private set; }
        private async void SelectAdapter_Load(object sender, EventArgs e)
        {

            listView1.Items.Clear();

            this.ShowWaitForm("正在加载以太网适配器列表，请稍后...", true);
          


            this.HideWaitForm();
            this.Activate();
            //this.Show();
            //this.Focus();
  
        }

        private void listView1_MouseUp(object sender, MouseEventArgs e)
        {


            // 检查是否点击在数据项上
            ListViewItem clickedItem = listView1.GetItemAt(e.X, e.Y);
            if (clickedItem != null)
            {
                selectedItme = clickedItem;
                // 选中该项并显示数据项菜单
                //clickedItem.Selected = true;
                //Console.WriteLine(JsonConvert.SerializeObject(clickedItem.Tag));
                adapter = clickedItem.Tag as AdapterConfigInfos;
                this.uiLine1.Text = $"是否将“{adapter?.netConnectionId ?? ""}”设置为{(isOuter? "外":"内")}网" ;
                //clickedItem.Text+= "\r\n已选择";
            }

        }
    }
}
