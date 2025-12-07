using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace LibraryManagmentSystemGUI
{
    public partial class Books : Form
    {
        SqlConnection con = new SqlConnection(@"Data Source=LAPTOP-96FDU5Q9;Initial Catalog=LibraryManagmentSystem;Integrated Security=True");
        SqlDataAdapter Da;
        DataTable Dt = new DataTable();
        SqlCommandBuilder cmd;

        public Books()
        {
            InitializeComponent();

            Da = new SqlDataAdapter("SELECT * FROM Books", con);
            Da.Fill(Dt);

           dataGridView1.DataSource = Dt;
        }

        private void Books_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'libraryManagmentSystemDataSet.Books' table. You can move, or remove it, as needed.
            this.booksTableAdapter.Fill(this.libraryManagmentSystemDataSet.Books);

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            cmd = new SqlCommandBuilder(Da);
             Da.Update(Dt);
            MessageBox.Show("Passed Successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
  
    }
}
