namespace LibraryManagmentSystemGUI
{
    partial class SearchByTitleForm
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
            this.searchByTitleBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.libraryManagmentSystemDataSet = new LibraryManagmentSystemGUI.LibraryManagmentSystemDataSet();
            this.reportViewer1 = new Microsoft.Reporting.WinForms.ReportViewer();
            this.searchByTitleTableAdapter = new LibraryManagmentSystemGUI.LibraryManagmentSystemDataSetTableAdapters.SearchByTitleTableAdapter();
            this.button1 = new System.Windows.Forms.Button();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.searchByTitleBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.libraryManagmentSystemDataSet)).BeginInit();
            this.SuspendLayout();
            // 
            // searchByTitleBindingSource
            // 
            this.searchByTitleBindingSource.DataMember = "SearchByTitle";
            this.searchByTitleBindingSource.DataSource = this.libraryManagmentSystemDataSet;
            // 
            // libraryManagmentSystemDataSet
            // 
            this.libraryManagmentSystemDataSet.DataSetName = "LibraryManagmentSystemDataSet";
            this.libraryManagmentSystemDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // reportViewer1
            // 
            reportDataSource2.Name = "DataSet1";
            reportDataSource2.Value = this.searchByTitleBindingSource;
            this.reportViewer1.LocalReport.DataSources.Add(reportDataSource2);
            this.reportViewer1.LocalReport.ReportEmbeddedResource = "LibraryManagmentSystemGUI.SearchByTitleQuery.rdlc";
            this.reportViewer1.Location = new System.Drawing.Point(0, 109);
            this.reportViewer1.Name = "reportViewer1";
            this.reportViewer1.ServerReport.BearerToken = null;
            this.reportViewer1.Size = new System.Drawing.Size(1552, 520);
            this.reportViewer1.TabIndex = 0;
            // 
            // searchByTitleTableAdapter
            // 
            this.searchByTitleTableAdapter.ClearBeforeFill = true;
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.SystemColors.Info;
            this.button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.Location = new System.Drawing.Point(650, 27);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(124, 43);
            this.button1.TabIndex = 1;
            this.button1.Text = "Search";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // textBox1
            // 
            this.textBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox1.Location = new System.Drawing.Point(197, 31);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(447, 34);
            this.textBox1.TabIndex = 2;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(5, 36);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(186, 29);
            this.label1.TabIndex = 3;
            this.label1.Text = "Enter Book Title";
            // 
            // SearchByTitleForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1564, 676);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.reportViewer1);
            this.Name = "SearchByTitleForm";
            this.Text = "SearchByTitleForm";
            this.Load += new System.EventHandler(this.SearchByTitleForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.searchByTitleBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.libraryManagmentSystemDataSet)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Microsoft.Reporting.WinForms.ReportViewer reportViewer1;
        private System.Windows.Forms.BindingSource searchByTitleBindingSource;
        private LibraryManagmentSystemDataSet libraryManagmentSystemDataSet;
        private LibraryManagmentSystemDataSetTableAdapters.SearchByTitleTableAdapter searchByTitleTableAdapter;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Label label1;
    }
}