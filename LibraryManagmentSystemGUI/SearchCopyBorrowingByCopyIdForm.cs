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
    public partial class SearchCopyBorrowingByCopyIdForm : Form
    {
        public SearchCopyBorrowingByCopyIdForm()
        {
            InitializeComponent();
        }

        private void SearchCopyBorrowingByCopyIdForm_Load(object sender, EventArgs e)
        {

            this.reportViewer1.RefreshReport();
        
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int copyId = Convert.ToInt32(textBox1.Text);
            this.searchCopyBorrowingByCopyIdTableAdapter.Fill(
              this.libraryManagmentSystemDataSet.SearchCopyBorrowingByCopyId, copyId);
            this.reportViewer1.RefreshReport();
        }
    }
}
