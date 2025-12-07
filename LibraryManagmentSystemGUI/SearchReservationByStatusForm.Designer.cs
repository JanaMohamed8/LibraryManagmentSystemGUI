namespace LibraryManagmentSystemGUI
{
    partial class SearchReservationByStatusForm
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
            Microsoft.Reporting.WinForms.ReportDataSource reportDataSource2 = new Microsoft.Reporting.WinForms.ReportDataSource();
            this.searchByReservationByStatusBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.libraryManagmentSystemDataSet = new LibraryManagmentSystemGUI.LibraryManagmentSystemDataSet();
            this.reportViewer1 = new Microsoft.Reporting.WinForms.ReportViewer();
            this.searchByReservationByStatusTableAdapter = new LibraryManagmentSystemGUI.LibraryManagmentSystemDataSetTableAdapters.SearchByReservationByStatusTableAdapter();
            this.button1 = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.textBox1 = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.searchByReservationByStatusBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.libraryManagmentSystemDataSet)).BeginInit();
            this.SuspendLayout();
            // 
            // searchByReservationByStatusBindingSource
            // 
            this.searchByReservationByStatusBindingSource.DataMember = "SearchByReservationByStatus";
            this.searchByReservationByStatusBindingSource.DataSource = this.libraryManagmentSystemDataSet;
            // 
            // libraryManagmentSystemDataSet
            // 
            this.libraryManagmentSystemDataSet.DataSetName = "LibraryManagmentSystemDataSet";
            this.libraryManagmentSystemDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // reportViewer1
            // 
            reportDataSource2.Name = "DataSet1";
            reportDataSource2.Value = this.searchByReservationByStatusBindingSource;
            this.reportViewer1.LocalReport.DataSources.Add(reportDataSource2);
            this.reportViewer1.LocalReport.ReportEmbeddedResource = "LibraryManagmentSystemGUI.SearchReservationByStatus.rdlc";
            this.reportViewer1.Location = new System.Drawing.Point(0, 117);
            this.reportViewer1.Name = "reportViewer1";
            this.reportViewer1.ServerReport.BearerToken = null;
            this.reportViewer1.Size = new System.Drawing.Size(1223, 489);
            this.reportViewer1.TabIndex = 0;
            // 
            // searchByReservationByStatusTableAdapter
            // 
            this.searchByReservationByStatusTableAdapter.ClearBeforeFill = true;
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.SystemColors.Info;
            this.button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.Location = new System.Drawing.Point(741, 38);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(117, 42);
            this.button1.TabIndex = 1;
            this.button1.Text = "Search";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(-3, 49);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(282, 29);
            this.label1.TabIndex = 2;
            this.label1.Text = "Enter Reservation Status ";
            // 
            // textBox1
            // 
            this.textBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox1.Location = new System.Drawing.Point(285, 46);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(450, 34);
            this.textBox1.TabIndex = 3;
            // 
            // SearchReservationByStatusForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1283, 680);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.reportViewer1);
            this.Name = "SearchReservationByStatusForm";
            this.Text = "SearchReservationByStatusForm";
            this.Load += new System.EventHandler(this.SearchReservationByStatusForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.searchByReservationByStatusBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.libraryManagmentSystemDataSet)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Microsoft.Reporting.WinForms.ReportViewer reportViewer1;
        private System.Windows.Forms.BindingSource searchByReservationByStatusBindingSource;
        private LibraryManagmentSystemDataSet libraryManagmentSystemDataSet;
        private LibraryManagmentSystemDataSetTableAdapters.SearchByReservationByStatusTableAdapter searchByReservationByStatusTableAdapter;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox textBox1;
    }
}