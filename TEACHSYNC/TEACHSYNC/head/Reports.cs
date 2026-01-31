using System;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Windows.Forms;
using iTextSharp.text;
using iTextSharp.text.pdf;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace TEACHSYNC.head
{
    public partial class Reports : UserControl
    {
        public Reports()
        {
            InitializeComponent();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            string query = "";

            if (comboBox1.Text == "Total Teaching Hours Per Faculty")
            {
                query = @"
            SELECT f.faculty_id, f.name, f.total_teaching_hours
            FROM faculty f
            ORDER BY f.total_teaching_hours DESC;";
            }
            else if (comboBox1.Text == "Room Allocations by Faculty")
            {
                query = @"
            SELECT f.faculty_id, f.name, r.room_name, fra.reserved_hours, s.year, s.term
            FROM faculty_room_allocations fra
            JOIN faculty f ON fra.faculty_id = f.faculty_id
            JOIN rooms r ON fra.room_id = r.room_id
            JOIN semesters s ON fra.semester_id = s.semester_id
            ORDER BY s.year DESC, s.term DESC;";
            }
            else if (comboBox1.Text == "Faculty Supervision Hours for Projects")
            {
                query = @"
            SELECT f.faculty_id, f.name, p.title, fp.supervision_hours, s.year, s.term
            FROM faculty_projects fp
            JOIN faculty f ON fp.faculty_id = f.faculty_id
            JOIN projects p ON fp.project_id = p.project_id
            JOIN semesters s ON fp.semester_id = s.semester_id
            ORDER BY s.year DESC, s.term DESC;";
            }
            else if (comboBox1.Text == "Faculty Requests for Resources")
            {
                query = @"
            SELECT f.name AS faculty_name, c.item_name, fr.quantity, fr.status_id, fr.request_date
            FROM faculty_requests fr
            JOIN faculty f ON fr.faculty_id = f.faculty_id
            JOIN consumables c ON fr.item_id = c.consumable_id
            ORDER BY fr.request_date DESC;";
            }
            else if (comboBox1.Text == "Complete Faculty Workload Report")
            {
                query = @"
            SELECT 
                f.faculty_id, 
                f.name, 
                f.total_teaching_hours,
                COALESCE(SUM(fp.supervision_hours), 0) AS total_project_supervision_hours,
                COALESCE(SUM(fra.reserved_hours), 0) AS total_reserved_room_hours
            FROM faculty f
            LEFT JOIN faculty_projects fp ON f.faculty_id = fp.faculty_id
            LEFT JOIN faculty_room_allocations fra ON f.faculty_id = fra.faculty_id
            GROUP BY f.faculty_id, f.name, f.total_teaching_hours
            ORDER BY f.total_teaching_hours DESC, total_project_supervision_hours DESC;";
            }
            else if (comboBox1.Text == "Faculty Course Schedule")
            {
                query = @"
            SELECT f.name AS faculty_name, c.course_name, fcs.day_of_week, fcs.start_time, fcs.end_time
            FROM faculty_course_schedule fcs
            JOIN faculty_courses fc ON fcs.faculty_course_id = fc.faculty_course_id
            JOIN faculty f ON fc.faculty_id = f.faculty_id
            JOIN courses c ON fc.course_id = c.course_id
            ORDER BY f.name, fcs.day_of_week, fcs.start_time;";
            }
            else if (comboBox1.Text == "Faculty Admin Roles per Semester")
            {
                query = @"
            SELECT f.name AS faculty_name, far.role_name, s.year, s.term
            FROM faculty_admin_roles far
            JOIN faculty f ON far.faculty_id = f.faculty_id
            JOIN semesters s ON far.semester_id = s.semester_id
            ORDER BY s.year DESC, s.term DESC;";
            }
            else if (comboBox1.Text == "List of Faculty Members and Their Contact Info")
            {
                query = @"
            SELECT name AS Faculty_Name, email, contact, research_area
            FROM faculty
            ORDER BY name ASC;";
            }
            else if (comboBox1.Text == "Courses and Their Faculty Assignments")
            {
                query = @"
            SELECT c.course_name, f.name AS faculty_name, c.course_type, c.credit_hours
            FROM faculty_courses fc
            JOIN faculty f ON fc.faculty_id = f.faculty_id
            JOIN courses c ON fc.course_id = c.course_id
            ORDER BY c.course_name;";
            }
            else if (comboBox1.Text == "Allocated Rooms and Their Capacities")
            {
                query = @"
            SELECT r.room_name, r.room_type, r.capacity, f.name AS faculty_name, fra.reserved_hours
            FROM faculty_room_allocations fra
            JOIN rooms r ON fra.room_id = r.room_id
            JOIN faculty f ON fra.faculty_id = f.faculty_id
            ORDER BY r.room_name;";
            }
            else
            {
                MessageBox.Show("Query not implemented yet for this report.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Execute the query and update DataGridView
            DataTable dt = SQLHelper.GetDataTable(query);
            dataGridView1.DataSource = dt;
        }

        private void Reports_Load(object sender, EventArgs e)
        {
            dataGridView1.Width = this.Width - 50;
            dataGridView1.Left = 25;
            panel1.Left = (this.Width - panel1.Width) / 2;
            label1.Left = (this.Width - label1.Width) / 2;
            comboBox1.Left = label1.Right + 10;
            comboBox1.Items.Clear();
            comboBox1.Items.AddRange(new string[] {
            "Total Teaching Hours Per Faculty",
            "Room Allocations by Faculty",
            "Faculty Supervision Hours for Projects",
            "Faculty Requests for Resources",
            "Complete Faculty Workload Report",
            "Faculty Course Schedule",
            "Faculty Admin Roles per Semester",
            "List of Faculty Members and Their Contact Info",
            "Courses and Their Faculty Assignments",
            "Allocated Rooms and Their Capacities"
            });

        }
        private void ExportToPdf(string filePath)
        {
            Document document = new Document();
            try
            {
                PdfWriter writer = PdfWriter.GetInstance(document, new FileStream(filePath, FileMode.Create));
                document.Open();

                PdfPTable table = new PdfPTable(dataGridView1.ColumnCount);
                table.WidthPercentage = 100;

                foreach (DataGridViewColumn column in dataGridView1.Columns)
                {
                    PdfPCell cell = new PdfPCell(new Phrase(column.HeaderText))
                    {
                        BackgroundColor = BaseColor.LIGHT_GRAY
                    };
                    table.AddCell(cell);
                }

                foreach (DataGridViewRow row in dataGridView1.Rows)
                {
                    if (row.IsNewRow) continue;
                    foreach (DataGridViewCell cell in row.Cells)
                    {
                        table.AddCell(cell.Value?.ToString() ?? "");
                    }
                }

                document.Add(table);
                MessageBox.Show("Report exported successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error exporting PDF: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                document.Close();
            }
        }
        private void button7_Click(object sender, EventArgs e)
        {
            if (dataGridView1.Rows.Count == 0)
            {
                MessageBox.Show("No data to export.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SaveFileDialog saveFileDialog = new SaveFileDialog
            {
                Filter = "PDF files (*.pdf)|*.pdf",
                Title = "Save Report as PDF"
            };

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                ExportToPdf(saveFileDialog.FileName);
            }
        }
        private void button1_Click(object sender, EventArgs e)
        {
            if (dataGridView1.Rows.Count == 0)
            {
                MessageBox.Show("No data to print.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            PrintDocument printDocument = new PrintDocument();
            printDocument.PrintPage += new PrintPageEventHandler(PrintDocument_PrintPage);

            PrintDialog printDialog = new PrintDialog
            {
                Document = printDocument
            };

            if (printDialog.ShowDialog() == DialogResult.OK)
            {
                printDocument.Print();
            }
        }
        private void PrintDocument_PrintPage(object sender, PrintPageEventArgs e)
        {
            Bitmap bitmap = new Bitmap(dataGridView1.Width, dataGridView1.Height);
            dataGridView1.DrawToBitmap(bitmap, new System.Drawing.Rectangle(0, 0, dataGridView1.Width, dataGridView1.Height));
            e.Graphics.DrawImage(bitmap, 0, 0);
        }
    }
}
