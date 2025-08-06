using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace StudentGradeManager
{
    public partial class StudentGradeManager : Form
    {
        private bool isImportPanelVisible = false;
        private bool isStudentPanelVisible = false;
        private bool isDeleteRecordPanelVisible = false;
        private bool isModifyRecordPanelVisible = false;
        private bool isPrintRecordPanelVisible = false;
        public StudentGradeManager()
        {
            InitializeComponent();
        }

        private void btnSelectFolder_Click(object sender, EventArgs e)
        {
            folderBrowserDialog1 = new FolderBrowserDialog();
            folderBrowserDialog1.Description = "Select Student Records Folder to Upload.";
            folderBrowserDialog1.ShowNewFolderButton = false;

            if (folderBrowserDialog1.ShowDialog() == DialogResult.OK)
            {
                txtFolderPath.Text = folderBrowserDialog1.SelectedPath;
                btnSelectFolder.Visible = false;
                uploadFolder.Visible = true;
            }
        }
        /// <summary>
        /// Handles the click event for the Cancel button on the import records panel.
        /// Clears the selected folder path and resets the visibility of folder selection controls.
        /// </summary>
        private void btnCancelImportRecords_Click(object sender, EventArgs e)
        {
            txtFolderPath.Clear();
            uploadFolder.Visible=false;
            btnSelectFolder.Visible=true;
        }
        /// <summary>
        /// Handles the click event for the importRecords button.
        /// Toggles the visibility of the importRecordsPanel and updates UI controls accordingly.
        /// </summary>
        private void importRecords_Click(object sender, EventArgs e)
        {
            isImportPanelVisible = !isImportPanelVisible;
            importRecordsPanel.Visible = isImportPanelVisible;
            importRecords.BackColor = isImportPanelVisible ? Color.Red : Color.Transparent;

            addRecord.Enabled = !isImportPanelVisible;
            deleteRecord.Enabled = !isImportPanelVisible;
            modifyRecord.Enabled = !isImportPanelVisible;
            printRecord.Enabled = !isImportPanelVisible;

        }
        /// <summary>
        /// Handles the click event for the "Add Record" button.
        /// Toggles the visibility of the student record input panel and updates UI controls accordingly.
        /// </summary>
        private void addRecord_Click(object sender, EventArgs e)
        {
            isStudentPanelVisible = !isStudentPanelVisible;
            stdRecordPanel.Visible = isStudentPanelVisible;
            addRecord.BackColor = isStudentPanelVisible ? Color.Red : Color.Transparent;

            importRecords.Enabled = !isStudentPanelVisible;
            deleteRecord.Enabled = !isStudentPanelVisible;
            modifyRecord.Enabled = !isStudentPanelVisible;
            printRecord.Enabled = !isStudentPanelVisible;

            formTitle.Text = "Add Record";
        }
        /// <summary>
        /// Handles the click event for the "Delete Record" button.
        /// Toggles the visibility of the student record panel for deletion and updates UI controls accordingly.
        /// </summary>
        private void deleteRecord_Click(object sender, EventArgs e)
        {
            isDeleteRecordPanelVisible = !isDeleteRecordPanelVisible;
            stdRecordPanel.Visible = isDeleteRecordPanelVisible;
            deleteRecord.BackColor = isDeleteRecordPanelVisible ? Color.Red : Color.Transparent;

            importRecords.Enabled = !isDeleteRecordPanelVisible;
            addRecord.Enabled = !isDeleteRecordPanelVisible;
            modifyRecord.Enabled = !isDeleteRecordPanelVisible;
            printRecord.Enabled = !isDeleteRecordPanelVisible;

            formTitle.Text = "Delete Record";
        }
        /// <summary>
        /// Handles the click event for the "Modify Record" button.
        /// Toggles the visibility of the student record panel for editing, and updates UI controls accordingly.
        /// </summary>
        private void modifyRecord_Click(object sender, EventArgs e)
        {
            isModifyRecordPanelVisible = !isModifyRecordPanelVisible;
            stdRecordPanel.Visible = isModifyRecordPanelVisible;
            modifyRecord.BackColor = isModifyRecordPanelVisible ? Color.Red : Color.Transparent;

            importRecords.Enabled = !isModifyRecordPanelVisible;
            addRecord.Enabled = !isModifyRecordPanelVisible;
            deleteRecord.Enabled = !isModifyRecordPanelVisible;
            printRecord.Enabled = !isModifyRecordPanelVisible;

            formTitle.Text = "Edit Record";
        }
        /// <summary>
        /// Handles the click event for the "Print Record" button.
        /// Toggles the visibility of the student record panel for printing, and updates UI elements accordingly.
        /// </summary>
        private void printRecord_Click(object sender, EventArgs e)
        {
            isPrintRecordPanelVisible = !isPrintRecordPanelVisible;
            stdRecordPanel.Visible = isPrintRecordPanelVisible;
            printRecord.BackColor = isPrintRecordPanelVisible ? Color.Red : Color.Transparent;

            importRecords.Enabled = !isPrintRecordPanelVisible;
            addRecord.Enabled = !isPrintRecordPanelVisible;
            deleteRecord.Enabled = !isPrintRecordPanelVisible;
            modifyRecord.Enabled = !isPrintRecordPanelVisible;

            formTitle.Text = "Print Record";
        }

        /// <summary>
        /// Start loop of uploaded directory
        /// </summary>

        /// <summary>
        /// Need to create a form reset when switching actions.
        /// </summary>
    }
}
