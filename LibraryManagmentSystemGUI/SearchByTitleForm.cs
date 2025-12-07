using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LibraryManagmentSystemGUI
{
    public partial class SearchByTitleForm : Form
    {
        public SearchByTitleForm()
        {
            InitializeComponent();
        }

        private void SearchByTitleForm_Load(object sender, EventArgs e)
        {

            this.reportViewer1.RefreshReport();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.searchByTitleTableAdapter.Fill(
            this.libraryManagmentSystemDataSet.SearchByTitle, textBox1.Text);
            this.reportViewer1.RefreshReport();
        }
    }
}
