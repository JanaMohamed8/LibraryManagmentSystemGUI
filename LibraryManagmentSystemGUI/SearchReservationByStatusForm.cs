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
    public partial class SearchReservationByStatusForm : Form
    {
        public SearchReservationByStatusForm()
        {
            InitializeComponent();
        }

        private void SearchReservationByStatusForm_Load(object sender, EventArgs e)
        {

            this.reportViewer1.RefreshReport();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.searchByReservationByStatusTableAdapter.Fill(
            this.libraryManagmentSystemDataSet.SearchByReservationByStatus, textBox1.Text);
            this.reportViewer1.RefreshReport();
        }
    }
}
