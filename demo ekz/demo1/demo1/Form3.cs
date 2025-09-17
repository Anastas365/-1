using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace demo1
{
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }

        private void partners_importBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.partners_importBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.demoDataSet);

        }

        private void Form3_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "demoDataSet.Partners_import". При необходимости она может быть перемещена или удалена.
            this.partners_importTableAdapter.Fill(this.demoDataSet.Partners_import);

        }
    }
}
