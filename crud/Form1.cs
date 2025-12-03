using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using System.Drawing.Drawing2D;

namespace crud
{
    public partial class Form1 : Form
    {

        MySqlConnection conn = new MySqlConnection();
        MySqlDataAdapter adapter;
        MySqlCommand cmd;
        DataSet ds = new DataSet();
        string sql;
        string rbselect;
        string studno;
        string mode;


        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            textBox1.Enabled = false;
            comboBox1.Enabled = false;
            radioButton1.Enabled = false;
            radioButton2.Enabled = false;
            iconButton4.Enabled = false;
            if (iconButton4.Enabled == false)
            {
                iconButton4.BackColor = Color.Gray;
            }
            try
            {
                conn.ConnectionString = "server=localhost;uid=root;password=;database=crud";
                conn.Open();
                display_data();

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        public void display_data()
        {
            using (adapter = new MySqlDataAdapter("select * from student", conn))
            {
                ds.Clear();
                adapter.Fill(ds, "stud");
                dataGridView1.DataSource = ds.Tables["stud"];
                dataGridView1.Columns[0].HeaderText = "Student No.";
                dataGridView1.Columns[1].HeaderText = "Name";
                dataGridView1.Columns[2].HeaderText = "Sex";
                dataGridView1.Columns[3].HeaderText = "Course";
            }
        }

        public void clear_fields()
        {
            comboBox1.Items.Clear();
            textBox1.Clear();
            radioButton1.Checked = false;
            radioButton2.Checked = false;
        }

        private void iconButton1_Click(object sender, EventArgs e)
        {

            mode = "add";
            textBox1.Enabled = true;
            comboBox1.Enabled = true;
            radioButton1.Enabled = true;
            radioButton2.Enabled = true;
            iconButton2.Enabled = false;
            iconButton3.Enabled = false;
            iconButton4.Enabled = true;
            iconButton4.BackColor = Color.LimeGreen;
            if (iconButton2.Enabled == false)
            {
                iconButton2.BackColor = Color.Gray;
            }
            if (iconButton3.Enabled == false)
            {
                iconButton3.BackColor = Color.Gray;
            }
        }

        private void iconButton2_Click(object sender, EventArgs e)
        {
            mode = "edit";
            textBox1.Enabled = true;
            comboBox1.Enabled = true;
            radioButton1.Enabled = true;
            radioButton2.Enabled = true;
            iconButton1.Enabled = false;
            iconButton3.Enabled = false;
            iconButton4.Enabled = true;
            iconButton4.BackColor = Color.LimeGreen;
            if (iconButton1.Enabled == false)
            {
                iconButton1.BackColor = Color.Gray;
            }
            if (iconButton3.Enabled == false)
            {
                iconButton3.BackColor = Color.Gray;
            }
        }

        private void iconButton3_Click(object sender, EventArgs e)
        {
            mode = "delete";
            textBox1.Enabled = false;
            comboBox1.Enabled = false;
            radioButton1.Enabled = false; ;
            radioButton2.Enabled = false;
            iconButton1.Enabled = false;
            iconButton2.Enabled = false;
            iconButton4.Enabled = true;
            iconButton4.BackColor = Color.LimeGreen;
            if (iconButton1.Enabled == false)
            {
                iconButton1.BackColor = Color.Gray;
            }
            if (iconButton2.Enabled == false)
            {
                iconButton2.BackColor = Color.Gray;
            }
        }

        private void iconButton4_Click(object sender, EventArgs e)
        {
            textBox1.Enabled = false;
            comboBox1.Enabled = false;
            radioButton1.Enabled = false;
            radioButton2.Enabled = false;
            iconButton4.Enabled = false;
            iconButton1.Enabled = true;
            iconButton2.Enabled = true;
            iconButton3.Enabled = true;
            iconButton4.Enabled = false;
            if (iconButton1.Enabled == true)
            {
                iconButton1.BackColor = Color.ForestGreen;
            }
            if (iconButton2.Enabled == true)
            {
                iconButton2.BackColor = Color.SteelBlue;
            }
            if (iconButton3.Enabled == true)
            {
                iconButton3.BackColor = Color.Crimson;
            }
            if (iconButton4.Enabled == false)
            {
                iconButton4.BackColor = Color.Gray;
            }

            if (radioButton1.Checked)
            {

                rbselect = radioButton1.Text;
            }
            if (radioButton2.Checked)
            {

                rbselect = radioButton2.Text;
            }

            if (mode == "add")
            {
                sql = "insert into student (name, sex, course) values (@name, @sex, @course)";
                using (cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("name", textBox1.Text);
                    cmd.Parameters.AddWithValue("sex", rbselect);
                    cmd.Parameters.AddWithValue("course", comboBox1.SelectedItem.ToString());
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("The record has been saved");
                    display_data();
                }

            }

            if (mode == "edit")
            {
                sql = "update student set name = @name, sex = @sex, course = @course where studno = @studno";
                using (cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("studno", studno);
                    cmd.Parameters.AddWithValue("name", textBox1.Text);
                    cmd.Parameters.AddWithValue("sex", rbselect);
                    cmd.Parameters.AddWithValue("course", comboBox1.SelectedItem.ToString());
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("The record has been saved");
                    display_data();
                }
            }
            if (mode == "delete")
            {
                sql = "delete from student where studno=@studno";
                using (cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("studno", studno);
                    DialogResult res = MessageBox.Show("Are you sure to delete this record?", "Notification", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (res == DialogResult.Yes)
                    {
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("The record has been deleted!");
                        display_data();
                    }
                }
            }
            display_data();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dataGridView1_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            studno = dataGridView1.Rows[e.RowIndex].Cells[0].Value.ToString();

            textBox1.Text = dataGridView1.Rows[e.RowIndex].Cells[1].Value.ToString();
            string sex = dataGridView1.Rows[e.RowIndex].Cells[2].Value.ToString();
            if (sex == "Male")
            {
                radioButton1.Checked = true;
                radioButton2.Checked = false;
            }
            if (sex == "Female")
            {
                radioButton1.Checked = false;
                radioButton2.Checked = true;
            }
            string course = dataGridView1.Rows[e.RowIndex].Cells[3].Value.ToString();
            comboBox1.SelectedItem = course;
        }

        private void iconButton1_MouseEnter(object sender, EventArgs e)
        {
            iconButton1.BackColor = Color.LightGreen;
            iconButton1.ForeColor = Color.DarkGreen;
            iconButton1.IconColor = Color.DarkGreen;
        }

        private void iconButton1_MouseLeave(object sender, EventArgs e)
        {
            iconButton1.BackColor = Color.ForestGreen;
            iconButton1.ForeColor = Color.White;
            iconButton1.IconColor = Color.White;
        }

        private void iconButton2_MouseEnter(object sender, EventArgs e)
        {
            iconButton2.BackColor = Color.LightBlue;
            iconButton2.ForeColor = Color.DarkBlue;
            iconButton2.IconColor = Color.DarkBlue;
        }

        private void iconButton2_MouseLeave(object sender, EventArgs e)
        {
            iconButton2.BackColor = Color.Blue;
            iconButton2.ForeColor = Color.White;
            iconButton2.IconColor = Color.White;
        }

        private void iconButton3_MouseEnter(object sender, EventArgs e)
        {
            iconButton3.BackColor = Color.Orange;
            iconButton3.ForeColor = Color.DarkRed;
            iconButton3.IconColor = Color.DarkRed;
        }

        private void iconButton3_MouseLeave(object sender, EventArgs e)
        {
            iconButton3.BackColor = Color.OrangeRed;
            iconButton3.ForeColor = Color.White;
            iconButton3.IconColor = Color.White;
        }

        private void iconButton4_MouseEnter(object sender, EventArgs e)
        {
            if (iconButton4.Enabled == true)
            {
                iconButton4.BackColor = Color.PaleGreen;
                iconButton4.ForeColor = Color.DarkOliveGreen;
                iconButton4.IconColor = Color.DarkOliveGreen;
            }
        }

        private void iconButton4_MouseLeave(object sender, EventArgs e)
        {
            if (iconButton4.Enabled == true)
            {
                iconButton4.BackColor = Color.LimeGreen;
                iconButton4.ForeColor = Color.White;
                iconButton4.IconColor = Color.White;
            }
        }
    }//insert code inside this
}
