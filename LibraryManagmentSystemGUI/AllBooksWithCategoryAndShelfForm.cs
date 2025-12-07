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
    public partial class AllBooksWithCategoryAndShelfForm : Form
    {
     
        public AllBooksWithCategoryAndShelfForm()
        {
            InitializeComponent();
 

        }

        private void AllBooksWithCategoryAndShelfForm_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'libraryManagmentSystemDataSet1.Books' table. You can move, or remove it, as needed.
            this.booksTableAdapter.Fill(this.libraryManagmentSystemDataSet1.Books);

            this.reportViewer1.RefreshReport();

        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.allBooksWithCategoryAndShelfTableAdapter.Fill(
            this.libraryManagmentSystemDataSet1.AllBooksWithCategoryAndShelf,comboBox1.Text);

            this.reportViewer1.RefreshReport();

        }
    }
}
