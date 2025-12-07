namespace LibraryManagmentSystemGUI
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.mainEntitiesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.booksToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.membersToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.shelfToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.categoriesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.queriesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.searchForBookByTitleToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.searchForMemberByMemberNameToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.searchForCopyBookByBookStatusToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.searchForCopyBorrowingByCopyIdToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.searchForShelfLocationByShelfCodeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.searchReservationByReservationStatusToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.transactionsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.reservationToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.copyBookToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.boorowingToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.reportsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.availableCopiesForBookToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.rForBorrowingByMemberToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.reservationByMemberReportToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.menuStrip2 = new System.Windows.Forms.MenuStrip();
            this.imageList1 = new System.Windows.Forms.ImageList(this.components);
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.libraryManagmentSystemDataSet = new LibraryManagmentSystemGUI.LibraryManagmentSystemDataSet();
            this.menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.libraryManagmentSystemDataSet)).BeginInit();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.BackColor = System.Drawing.Color.PaleGoldenrod;
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mainEntitiesToolStripMenuItem,
            this.queriesToolStripMenuItem,
            this.transactionsToolStripMenuItem,
            this.reportsToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 24);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1391, 82);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // mainEntitiesToolStripMenuItem
            // 
            this.mainEntitiesToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.booksToolStripMenuItem,
            this.membersToolStripMenuItem,
            this.shelfToolStripMenuItem,
            this.categoriesToolStripMenuItem});
            this.mainEntitiesToolStripMenuItem.Font = new System.Drawing.Font("Lucida Bright", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.mainEntitiesToolStripMenuItem.ForeColor = System.Drawing.Color.SaddleBrown;
            this.mainEntitiesToolStripMenuItem.Margin = new System.Windows.Forms.Padding(380, 0, 20, 0);
            this.mainEntitiesToolStripMenuItem.Name = "mainEntitiesToolStripMenuItem";
            this.mainEntitiesToolStripMenuItem.Padding = new System.Windows.Forms.Padding(20);
            this.mainEntitiesToolStripMenuItem.Size = new System.Drawing.Size(255, 78);
            this.mainEntitiesToolStripMenuItem.Text = "Main Entities";
            this.mainEntitiesToolStripMenuItem.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            // 
            // booksToolStripMenuItem
            // 
            this.booksToolStripMenuItem.ForeColor = System.Drawing.Color.SaddleBrown;
            this.booksToolStripMenuItem.Name = "booksToolStripMenuItem";
            this.booksToolStripMenuItem.Size = new System.Drawing.Size(263, 38);
            this.booksToolStripMenuItem.Text = "Books";
            this.booksToolStripMenuItem.Click += new System.EventHandler(this.booksToolStripMenuItem_Click);
            // 
            // membersToolStripMenuItem
            // 
            this.membersToolStripMenuItem.ForeColor = System.Drawing.Color.SaddleBrown;
            this.membersToolStripMenuItem.Name = "membersToolStripMenuItem";
            this.membersToolStripMenuItem.Size = new System.Drawing.Size(263, 38);
            this.membersToolStripMenuItem.Text = "Members";
            this.membersToolStripMenuItem.Click += new System.EventHandler(this.membersToolStripMenuItem_Click);
            // 
            // shelfToolStripMenuItem
            // 
            this.shelfToolStripMenuItem.ForeColor = System.Drawing.Color.SaddleBrown;
            this.shelfToolStripMenuItem.Name = "shelfToolStripMenuItem";
            this.shelfToolStripMenuItem.Size = new System.Drawing.Size(263, 38);
            this.shelfToolStripMenuItem.Text = "Shelf";
            this.shelfToolStripMenuItem.Click += new System.EventHandler(this.shelfToolStripMenuItem_Click);
            // 
            // categoriesToolStripMenuItem
            // 
            this.categoriesToolStripMenuItem.ForeColor = System.Drawing.Color.SaddleBrown;
            this.categoriesToolStripMenuItem.Name = "categoriesToolStripMenuItem";
            this.categoriesToolStripMenuItem.Size = new System.Drawing.Size(263, 38);
            this.categoriesToolStripMenuItem.Text = "Categories";
            this.categoriesToolStripMenuItem.Click += new System.EventHandler(this.categoriesToolStripMenuItem_Click);
            // 
            // queriesToolStripMenuItem
            // 
            this.queriesToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.searchForBookByTitleToolStripMenuItem,
            this.searchForMemberByMemberNameToolStripMenuItem,
            this.searchForCopyBookByBookStatusToolStripMenuItem,
            this.searchForCopyBorrowingByCopyIdToolStripMenuItem,
            this.searchForShelfLocationByShelfCodeToolStripMenuItem,
            this.searchReservationByReservationStatusToolStripMenuItem});
            this.queriesToolStripMenuItem.Font = new System.Drawing.Font("Lucida Bright", 18F, System.Drawing.FontStyle.Bold);
            this.queriesToolStripMenuItem.ForeColor = System.Drawing.Color.SaddleBrown;
            this.queriesToolStripMenuItem.Margin = new System.Windows.Forms.Padding(0, 0, 20, 0);
            this.queriesToolStripMenuItem.Name = "queriesToolStripMenuItem";
            this.queriesToolStripMenuItem.Padding = new System.Windows.Forms.Padding(20);
            this.queriesToolStripMenuItem.Size = new System.Drawing.Size(175, 78);
            this.queriesToolStripMenuItem.Text = "Queries";
            // 
            // searchForBookByTitleToolStripMenuItem
            // 
            this.searchForBookByTitleToolStripMenuItem.Name = "searchForBookByTitleToolStripMenuItem";
            this.searchForBookByTitleToolStripMenuItem.Size = new System.Drawing.Size(699, 38);
            this.searchForBookByTitleToolStripMenuItem.Text = "SearchForBookByTitle";
            this.searchForBookByTitleToolStripMenuItem.Click += new System.EventHandler(this.searchForBookByTitleToolStripMenuItem_Click);
            // 
            // searchForMemberByMemberNameToolStripMenuItem
            // 
            this.searchForMemberByMemberNameToolStripMenuItem.Name = "searchForMemberByMemberNameToolStripMenuItem";
            this.searchForMemberByMemberNameToolStripMenuItem.Size = new System.Drawing.Size(699, 38);
            this.searchForMemberByMemberNameToolStripMenuItem.Text = "SearchForMemberByMemberName";
            this.searchForMemberByMemberNameToolStripMenuItem.Click += new System.EventHandler(this.searchForMemberByMemberNameToolStripMenuItem_Click);
            // 
            // searchForCopyBookByBookStatusToolStripMenuItem
            // 
            this.searchForCopyBookByBookStatusToolStripMenuItem.Name = "searchForCopyBookByBookStatusToolStripMenuItem";
            this.searchForCopyBookByBookStatusToolStripMenuItem.Size = new System.Drawing.Size(699, 38);
            this.searchForCopyBookByBookStatusToolStripMenuItem.Text = "SearchForCopyBookByCopyBookStatus";
            this.searchForCopyBookByBookStatusToolStripMenuItem.Click += new System.EventHandler(this.searchForCopyBookByBookStatusToolStripMenuItem_Click);
            // 
            // searchForCopyBorrowingByCopyIdToolStripMenuItem
            // 
            this.searchForCopyBorrowingByCopyIdToolStripMenuItem.Name = "searchForCopyBorrowingByCopyIdToolStripMenuItem";
            this.searchForCopyBorrowingByCopyIdToolStripMenuItem.Size = new System.Drawing.Size(699, 38);
            this.searchForCopyBorrowingByCopyIdToolStripMenuItem.Text = "SearchForCopyBorrowingByCopyId";
            this.searchForCopyBorrowingByCopyIdToolStripMenuItem.Click += new System.EventHandler(this.searchForCopyBorrowingByCopyIdToolStripMenuItem_Click);
            // 
            // searchForShelfLocationByShelfCodeToolStripMenuItem
            // 
            this.searchForShelfLocationByShelfCodeToolStripMenuItem.Name = "searchForShelfLocationByShelfCodeToolStripMenuItem";
            this.searchForShelfLocationByShelfCodeToolStripMenuItem.Size = new System.Drawing.Size(699, 38);
            this.searchForShelfLocationByShelfCodeToolStripMenuItem.Text = "SearchForShelfLocationByShelfCode";
            this.searchForShelfLocationByShelfCodeToolStripMenuItem.Click += new System.EventHandler(this.searchForShelfLocationByShelfCodeToolStripMenuItem_Click);
            // 
            // searchReservationByReservationStatusToolStripMenuItem
            // 
            this.searchReservationByReservationStatusToolStripMenuItem.Name = "searchReservationByReservationStatusToolStripMenuItem";
            this.searchReservationByReservationStatusToolStripMenuItem.Size = new System.Drawing.Size(699, 38);
            this.searchReservationByReservationStatusToolStripMenuItem.Text = "SearchReservationByReservationStatus";
            this.searchReservationByReservationStatusToolStripMenuItem.Click += new System.EventHandler(this.searchReservationByReservationStatusToolStripMenuItem_Click);
            // 
            // transactionsToolStripMenuItem
            // 
            this.transactionsToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.reservationToolStripMenuItem,
            this.copyBookToolStripMenuItem,
            this.boorowingToolStripMenuItem});
            this.transactionsToolStripMenuItem.Font = new System.Drawing.Font("Lucida Bright", 18F, System.Drawing.FontStyle.Bold);
            this.transactionsToolStripMenuItem.ForeColor = System.Drawing.Color.SaddleBrown;
            this.transactionsToolStripMenuItem.Margin = new System.Windows.Forms.Padding(0, 0, 20, 0);
            this.transactionsToolStripMenuItem.Name = "transactionsToolStripMenuItem";
            this.transactionsToolStripMenuItem.Padding = new System.Windows.Forms.Padding(20);
            this.transactionsToolStripMenuItem.Size = new System.Drawing.Size(255, 78);
            this.transactionsToolStripMenuItem.Text = "Transactions";
            // 
            // reservationToolStripMenuItem
            // 
            this.reservationToolStripMenuItem.ForeColor = System.Drawing.Color.SaddleBrown;
            this.reservationToolStripMenuItem.Name = "reservationToolStripMenuItem";
            this.reservationToolStripMenuItem.Size = new System.Drawing.Size(285, 38);
            this.reservationToolStripMenuItem.Text = "Reservation";
            this.reservationToolStripMenuItem.Click += new System.EventHandler(this.reservationToolStripMenuItem_Click);
            // 
            // copyBookToolStripMenuItem
            // 
            this.copyBookToolStripMenuItem.ForeColor = System.Drawing.Color.SaddleBrown;
            this.copyBookToolStripMenuItem.Name = "copyBookToolStripMenuItem";
            this.copyBookToolStripMenuItem.Size = new System.Drawing.Size(285, 38);
            this.copyBookToolStripMenuItem.Text = "CopyBook";
            this.copyBookToolStripMenuItem.Click += new System.EventHandler(this.copyBookToolStripMenuItem_Click);
            // 
            // boorowingToolStripMenuItem
            // 
            this.boorowingToolStripMenuItem.ForeColor = System.Drawing.Color.SaddleBrown;
            this.boorowingToolStripMenuItem.Name = "boorowingToolStripMenuItem";
            this.boorowingToolStripMenuItem.Size = new System.Drawing.Size(285, 38);
            this.boorowingToolStripMenuItem.Text = "Borrowing";
            this.boorowingToolStripMenuItem.Click += new System.EventHandler(this.boorowingToolStripMenuItem_Click);
            // 
            // reportsToolStripMenuItem
            // 
            this.reportsToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.availableCopiesForBookToolStripMenuItem,
            this.rForBorrowingByMemberToolStripMenuItem,
            this.reservationByMemberReportToolStripMenuItem});
            this.reportsToolStripMenuItem.Font = new System.Drawing.Font("Lucida Bright", 18F, System.Drawing.FontStyle.Bold);
            this.reportsToolStripMenuItem.ForeColor = System.Drawing.Color.SaddleBrown;
            this.reportsToolStripMenuItem.Name = "reportsToolStripMenuItem";
            this.reportsToolStripMenuItem.Padding = new System.Windows.Forms.Padding(20);
            this.reportsToolStripMenuItem.Size = new System.Drawing.Size(178, 78);
            this.reportsToolStripMenuItem.Text = "Reports";
            // 
            // availableCopiesForBookToolStripMenuItem
            // 
            this.availableCopiesForBookToolStripMenuItem.Name = "availableCopiesForBookToolStripMenuItem";
            this.availableCopiesForBookToolStripMenuItem.Size = new System.Drawing.Size(584, 38);
            this.availableCopiesForBookToolStripMenuItem.Text = "AllBooksWithCategoryAndShelf";
            this.availableCopiesForBookToolStripMenuItem.Click += new System.EventHandler(this.availableCopiesForBookToolStripMenuItem_Click);
            // 
            // rForBorrowingByMemberToolStripMenuItem
            // 
            this.rForBorrowingByMemberToolStripMenuItem.Name = "rForBorrowingByMemberToolStripMenuItem";
            this.rForBorrowingByMemberToolStripMenuItem.Size = new System.Drawing.Size(584, 38);
            this.rForBorrowingByMemberToolStripMenuItem.Text = "BorrowingByMemberReport";
            this.rForBorrowingByMemberToolStripMenuItem.Click += new System.EventHandler(this.rForBorrowingByMemberToolStripMenuItem_Click);
            // 
            // reservationByMemberReportToolStripMenuItem
            // 
            this.reservationByMemberReportToolStripMenuItem.Name = "reservationByMemberReportToolStripMenuItem";
            this.reservationByMemberReportToolStripMenuItem.Size = new System.Drawing.Size(584, 38);
            this.reservationByMemberReportToolStripMenuItem.Text = "ReservationByMemberReport";
            this.reservationByMemberReportToolStripMenuItem.Click += new System.EventHandler(this.reservationByMemberReportToolStripMenuItem_Click);
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(61, 4);
            // 
            // menuStrip2
            // 
            this.menuStrip2.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip2.Location = new System.Drawing.Point(0, 0);
            this.menuStrip2.Name = "menuStrip2";
            this.menuStrip2.Size = new System.Drawing.Size(1391, 24);
            this.menuStrip2.TabIndex = 1;
            this.menuStrip2.Text = "menuStrip2";
            // 
            // imageList1
            // 
            this.imageList1.ColorDepth = System.Windows.Forms.ColorDepth.Depth8Bit;
            this.imageList1.ImageSize = new System.Drawing.Size(16, 16);
            this.imageList1.TransparentColor = System.Drawing.Color.Transparent;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pictureBox1.Image = global::LibraryManagmentSystemGUI.Properties.Resources._2;
            this.pictureBox1.Location = new System.Drawing.Point(0, 106);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(1391, 589);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 2;
            this.pictureBox1.TabStop = false;
            // 
            // libraryManagmentSystemDataSet
            // 
            this.libraryManagmentSystemDataSet.DataSetName = "LibraryManagmentSystemDataSet";
            this.libraryManagmentSystemDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1391, 695);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.menuStrip1);
            this.Controls.Add(this.menuStrip2);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.libraryManagmentSystemDataSet)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem mainEntitiesToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem booksToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem membersToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem shelfToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem categoriesToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem queriesToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem transactionsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem reportsToolStripMenuItem;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem reservationToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem copyBookToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem boorowingToolStripMenuItem;
        private LibraryManagmentSystemDataSet libraryManagmentSystemDataSet;
        private System.Windows.Forms.MenuStrip menuStrip2;
        private System.Windows.Forms.ImageList imageList1;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.ToolStripMenuItem availableCopiesForBookToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem rForBorrowingByMemberToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem reservationByMemberReportToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem searchForBookByTitleToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem searchForMemberByMemberNameToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem searchForCopyBookByBookStatusToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem searchForCopyBorrowingByCopyIdToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem searchForShelfLocationByShelfCodeToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem searchReservationByReservationStatusToolStripMenuItem;
    }
}

