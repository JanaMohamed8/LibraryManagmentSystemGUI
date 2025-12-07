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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void booksToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Books books = new Books();
            books.Show();
        }

        private void membersToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Members members = new Members();
            members.Show();
        }

        private void shelfToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Shelf shelf = new Shelf();
            shelf.Show();
        }

        private void categoriesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Categories categories = new Categories();
            categories.Show();
        }

        private void reservationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Reservation reservation = new Reservation();
            reservation.Show();
        }

        private void copyBookToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CopyBook copyBook = new CopyBook();
            copyBook.Show();
        }

        private void boorowingToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Borrowing borrowing = new Borrowing();
            borrowing.Show();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'libraryManagmentSystemDataSet.Shelf' table. You can move, or remove it, as needed.
          

        }

        private void availableCopiesForBookToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AllBooksWithCategoryAndShelfForm all = new AllBooksWithCategoryAndShelfForm();
            all.Show();
        }

        private void rForBorrowingByMemberToolStripMenuItem_Click(object sender, EventArgs e)
        {
            RForBorrowingByMemberForm rFor = new RForBorrowingByMemberForm();
            rFor.Show();
        }

        private void reservationByMemberReportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            RForReservationByMemberForm rFor = new RForReservationByMemberForm();
            rFor.Show();

        }

        private void searchForBookByTitleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SearchByTitleForm search = new SearchByTitleForm();
            search.Show();
        }

        private void searchForMemberByMemberNameToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SearchByMemberNameForm search = new SearchByMemberNameForm();
            search.Show();
        }

        private void searchForCopyBookByBookStatusToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SearchByCopyBookStatusForm search = new SearchByCopyBookStatusForm();
            search.Show();
        }

        private void searchForCopyBorrowingByCopyIdToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SearchCopyBorrowingByCopyIdForm search = new SearchCopyBorrowingByCopyIdForm();
            search.Show();
        }

        private void searchForShelfLocationByShelfCodeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SearchByShelfCodeForm search = new SearchByShelfCodeForm();
            search.Show();
        }

        private void searchReservationByReservationStatusToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SearchReservationByStatusForm search = new SearchReservationByStatusForm();
            search.Show();
        }
    }
}
