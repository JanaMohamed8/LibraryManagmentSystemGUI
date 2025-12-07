using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace LibraryManagmentSystemGUI
{
    public partial class Reservation : Form
    {
        SqlConnection con = new SqlConnection(@"Data Source=LAPTOP-96FDU5Q9;Initial Catalog=LibraryManagmentSystem;Integrated Security=True");
        SqlDataAdapter Da;
        DataTable Dt = new DataTable();
        SqlCommandBuilder cmd;

        public Reservation()
        {
            InitializeComponent();
            Da = new SqlDataAdapter("SELECT * FROM Reservation", con);
                
            Da.Fill(Dt);
            dataGridView1.DataSource = Dt;
        }

        private void Reservation_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'libraryManagmentSystemDataSet.Reservation' table. You can move, or remove it, as needed.
            this.reservationTableAdapter.Fill(this.libraryManagmentSystemDataSet.Reservation);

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
