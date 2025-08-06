namespace StudentGradeManager
{
    partial class StudentGradeManager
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
            this.importRecords = new System.Windows.Forms.Button();
            this.addRecord = new System.Windows.Forms.Button();
            this.deleteRecord = new System.Windows.Forms.Button();
            this.modifyRecord = new System.Windows.Forms.Button();
            this.printRecord = new System.Windows.Forms.Button();
            this.importRecordsPanel = new System.Windows.Forms.Panel();
            this.uploadFolder = new System.Windows.Forms.Button();
            this.txtFolderPath = new System.Windows.Forms.TextBox();
            this.btnCancelImportRecords = new System.Windows.Forms.Button();
            this.btnSelectFolder = new System.Windows.Forms.Button();
            this.folderBrowserDialog1 = new System.Windows.Forms.FolderBrowserDialog();
            this.stdRecordPanel = new System.Windows.Forms.Panel();
            this.textBox6 = new System.Windows.Forms.TextBox();
            this.textBox5 = new System.Windows.Forms.TextBox();
            this.textBox4 = new System.Windows.Forms.TextBox();
            this.textBox3 = new System.Windows.Forms.TextBox();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.formTitle = new System.Windows.Forms.Label();
            this.importRecordsPanel.SuspendLayout();
            this.stdRecordPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // importRecords
            // 
            this.importRecords.Location = new System.Drawing.Point(74, 24);
            this.importRecords.Name = "importRecords";
            this.importRecords.Size = new System.Drawing.Size(125, 50);
            this.importRecords.TabIndex = 0;
            this.importRecords.Text = "Import Records";
            this.importRecords.UseVisualStyleBackColor = true;
            this.importRecords.Click += new System.EventHandler(this.importRecords_Click);
            // 
            // addRecord
            // 
            this.addRecord.Location = new System.Drawing.Point(74, 98);
            this.addRecord.Name = "addRecord";
            this.addRecord.Size = new System.Drawing.Size(125, 50);
            this.addRecord.TabIndex = 1;
            this.addRecord.Text = "Add Record";
            this.addRecord.UseVisualStyleBackColor = true;
            this.addRecord.Click += new System.EventHandler(this.addRecord_Click);
            // 
            // deleteRecord
            // 
            this.deleteRecord.Location = new System.Drawing.Point(74, 173);
            this.deleteRecord.Name = "deleteRecord";
            this.deleteRecord.Size = new System.Drawing.Size(125, 50);
            this.deleteRecord.TabIndex = 2;
            this.deleteRecord.Text = "Delete Record";
            this.deleteRecord.UseVisualStyleBackColor = true;
            this.deleteRecord.Click += new System.EventHandler(this.deleteRecord_Click);
            // 
            // modifyRecord
            // 
            this.modifyRecord.Location = new System.Drawing.Point(74, 250);
            this.modifyRecord.Name = "modifyRecord";
            this.modifyRecord.Size = new System.Drawing.Size(125, 50);
            this.modifyRecord.TabIndex = 3;
            this.modifyRecord.Text = "Edit Record";
            this.modifyRecord.UseVisualStyleBackColor = true;
            this.modifyRecord.Click += new System.EventHandler(this.modifyRecord_Click);
            // 
            // printRecord
            // 
            this.printRecord.Location = new System.Drawing.Point(74, 323);
            this.printRecord.Name = "printRecord";
            this.printRecord.Size = new System.Drawing.Size(125, 50);
            this.printRecord.TabIndex = 4;
            this.printRecord.Text = "Print Record";
            this.printRecord.UseVisualStyleBackColor = true;
            this.printRecord.Click += new System.EventHandler(this.printRecord_Click);
            // 
            // importRecordsPanel
            // 
            this.importRecordsPanel.Controls.Add(this.uploadFolder);
            this.importRecordsPanel.Controls.Add(this.txtFolderPath);
            this.importRecordsPanel.Controls.Add(this.btnCancelImportRecords);
            this.importRecordsPanel.Controls.Add(this.btnSelectFolder);
            this.importRecordsPanel.Location = new System.Drawing.Point(205, 72);
            this.importRecordsPanel.Name = "importRecordsPanel";
            this.importRecordsPanel.Size = new System.Drawing.Size(541, 301);
            this.importRecordsPanel.TabIndex = 5;
            this.importRecordsPanel.Visible = false;
            // 
            // uploadFolder
            // 
            this.uploadFolder.Location = new System.Drawing.Point(109, 101);
            this.uploadFolder.Name = "uploadFolder";
            this.uploadFolder.Size = new System.Drawing.Size(125, 50);
            this.uploadFolder.TabIndex = 3;
            this.uploadFolder.Text = "Upload";
            this.uploadFolder.UseVisualStyleBackColor = true;
            this.uploadFolder.Visible = false;
            // 
            // txtFolderPath
            // 
            this.txtFolderPath.BackColor = System.Drawing.SystemColors.Control;
            this.txtFolderPath.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtFolderPath.Location = new System.Drawing.Point(109, 55);
            this.txtFolderPath.Name = "txtFolderPath";
            this.txtFolderPath.Size = new System.Drawing.Size(315, 13);
            this.txtFolderPath.TabIndex = 2;
            // 
            // btnCancelImportRecords
            // 
            this.btnCancelImportRecords.Location = new System.Drawing.Point(299, 101);
            this.btnCancelImportRecords.Name = "btnCancelImportRecords";
            this.btnCancelImportRecords.Size = new System.Drawing.Size(125, 50);
            this.btnCancelImportRecords.TabIndex = 1;
            this.btnCancelImportRecords.Text = "Cancel";
            this.btnCancelImportRecords.UseVisualStyleBackColor = true;
            this.btnCancelImportRecords.Click += new System.EventHandler(this.btnCancelImportRecords_Click);
            // 
            // btnSelectFolder
            // 
            this.btnSelectFolder.Location = new System.Drawing.Point(109, 101);
            this.btnSelectFolder.Name = "btnSelectFolder";
            this.btnSelectFolder.Size = new System.Drawing.Size(125, 50);
            this.btnSelectFolder.TabIndex = 0;
            this.btnSelectFolder.Text = "Select Directory";
            this.btnSelectFolder.UseVisualStyleBackColor = true;
            this.btnSelectFolder.Click += new System.EventHandler(this.btnSelectFolder_Click);
            // 
            // stdRecordPanel
            // 
            this.stdRecordPanel.Controls.Add(this.formTitle);
            this.stdRecordPanel.Controls.Add(this.textBox6);
            this.stdRecordPanel.Controls.Add(this.textBox5);
            this.stdRecordPanel.Controls.Add(this.textBox4);
            this.stdRecordPanel.Controls.Add(this.textBox3);
            this.stdRecordPanel.Controls.Add(this.textBox2);
            this.stdRecordPanel.Controls.Add(this.textBox1);
            this.stdRecordPanel.Controls.Add(this.label6);
            this.stdRecordPanel.Controls.Add(this.label5);
            this.stdRecordPanel.Controls.Add(this.label4);
            this.stdRecordPanel.Controls.Add(this.label3);
            this.stdRecordPanel.Controls.Add(this.label2);
            this.stdRecordPanel.Controls.Add(this.label1);
            this.stdRecordPanel.Location = new System.Drawing.Point(205, 24);
            this.stdRecordPanel.Name = "stdRecordPanel";
            this.stdRecordPanel.Size = new System.Drawing.Size(541, 349);
            this.stdRecordPanel.TabIndex = 4;
            this.stdRecordPanel.Visible = false;
            // 
            // textBox6
            // 
            this.textBox6.Location = new System.Drawing.Point(299, 264);
            this.textBox6.Name = "textBox6";
            this.textBox6.Size = new System.Drawing.Size(100, 20);
            this.textBox6.TabIndex = 11;
            // 
            // textBox5
            // 
            this.textBox5.Location = new System.Drawing.Point(299, 228);
            this.textBox5.Name = "textBox5";
            this.textBox5.Size = new System.Drawing.Size(100, 20);
            this.textBox5.TabIndex = 10;
            // 
            // textBox4
            // 
            this.textBox4.Location = new System.Drawing.Point(299, 188);
            this.textBox4.Name = "textBox4";
            this.textBox4.Size = new System.Drawing.Size(100, 20);
            this.textBox4.TabIndex = 9;
            // 
            // textBox3
            // 
            this.textBox3.Location = new System.Drawing.Point(299, 151);
            this.textBox3.Name = "textBox3";
            this.textBox3.Size = new System.Drawing.Size(100, 20);
            this.textBox3.TabIndex = 8;
            // 
            // textBox2
            // 
            this.textBox2.Location = new System.Drawing.Point(299, 113);
            this.textBox2.Name = "textBox2";
            this.textBox2.Size = new System.Drawing.Size(100, 20);
            this.textBox2.TabIndex = 7;
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(299, 76);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(100, 20);
            this.textBox1.TabIndex = 6;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(173, 267);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(51, 13);
            this.label6.TabIndex = 5;
            this.label6.Text = "Semester";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(173, 231);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(29, 13);
            this.label5.TabIndex = 4;
            this.label5.Text = "Year";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(173, 191);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(36, 13);
            this.label4.TabIndex = 3;
            this.label4.Text = "Grade";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(173, 154);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(80, 13);
            this.label3.TabIndex = 2;
            this.label3.Text = "Course Number";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(173, 116);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(69, 13);
            this.label2.TabIndex = 1;
            this.label2.Text = "Course Prefix";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(173, 79);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(58, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Student ID";
            // 
            // formTitle
            // 
            this.formTitle.AutoSize = true;
            this.formTitle.Location = new System.Drawing.Point(288, 4);
            this.formTitle.Name = "formTitle";
            this.formTitle.Size = new System.Drawing.Size(0, 13);
            this.formTitle.TabIndex = 12;
            // 
            // StudentGradeManager
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.stdRecordPanel);
            this.Controls.Add(this.importRecordsPanel);
            this.Controls.Add(this.printRecord);
            this.Controls.Add(this.modifyRecord);
            this.Controls.Add(this.deleteRecord);
            this.Controls.Add(this.addRecord);
            this.Controls.Add(this.importRecords);
            this.Name = "StudentGradeManager";
            this.Text = "Student Grade Manager";
            this.importRecordsPanel.ResumeLayout(false);
            this.importRecordsPanel.PerformLayout();
            this.stdRecordPanel.ResumeLayout(false);
            this.stdRecordPanel.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button importRecords;
        private System.Windows.Forms.Button addRecord;
        private System.Windows.Forms.Button deleteRecord;
        private System.Windows.Forms.Button modifyRecord;
        private System.Windows.Forms.Button printRecord;
        private System.Windows.Forms.Panel importRecordsPanel;
        private System.Windows.Forms.Button btnSelectFolder;
        private System.Windows.Forms.Button btnCancelImportRecords;
        private System.Windows.Forms.FolderBrowserDialog folderBrowserDialog1;
        private System.Windows.Forms.TextBox txtFolderPath;
        private System.Windows.Forms.Button uploadFolder;
        private System.Windows.Forms.Panel stdRecordPanel;
        private System.Windows.Forms.TextBox textBox6;
        private System.Windows.Forms.TextBox textBox5;
        private System.Windows.Forms.TextBox textBox4;
        private System.Windows.Forms.TextBox textBox3;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label formTitle;
    }
}

