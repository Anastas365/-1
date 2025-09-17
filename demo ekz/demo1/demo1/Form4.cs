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
    public partial class Form4 : Form
    {
        public Form4()
        {
            InitializeComponent();
        }

        private void product_type_importBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            this.Validate();
            this.product_type_importBindingSource.EndEdit();
            this.tableAdapterManager.UpdateAll(this.demoDataSet);

        }

        private void Form4_Load(object sender, EventArgs e)
        {
            // TODO: данная строка кода позволяет загрузить данные в таблицу "demoDataSet.Product_type_import". При необходимости она может быть перемещена или удалена.
            this.product_type_importTableAdapter.Fill(this.demoDataSet.Product_type_import);

        }
    }
}
