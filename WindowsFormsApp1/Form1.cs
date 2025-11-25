using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WindowsFormsApp1.Controller;
using WindowsFormsApp1.Model;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        ClubController clubController = new ClubController();
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            tabControl1.SelectTab(1);
        }

        private void tabPage2_Click(object sender, EventArgs e)
        {

        }

        private void button10_Click(object sender, EventArgs e)
        {
            tabControl1.SelectTab(3);
        }

        private void button7_Click(object sender, EventArgs e)
        {
            tabControl1.SelectTab(10);
        }

        private void button14_Click(object sender, EventArgs e)
        {
            tabControl1.SelectTab(0);
        }

        private void button9_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            tabControl1.SelectTab(2);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            tabControl1.SelectTab(4);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            tabControl1.SelectTab(5);
        }

        private void button11_Click(object sender, EventArgs e)
        {
            tabControl1.SelectTab(6);
        }

        private void button5_Click(object sender, EventArgs e)
        {
            tabControl1.SelectTab(8);
        }

        private void button6_Click(object sender, EventArgs e)
        {
            tabControl1.SelectTab(7);
        }

        private void button12_Click(object sender, EventArgs e)
        {
            tabControl1.SelectTab(9);
        }

        private void button8_Click(object sender, EventArgs e)
        {
            tabControl1.SelectTab(11);
        }

        private void button23_Click(object sender, EventArgs e)
        {
            tabControl1.SelectTab(0);
        }

        private void button22_Click(object sender, EventArgs e)
        {
            tabControl1.SelectTab(0);
        }

        private void button21_Click(object sender, EventArgs e)
        {
            tabControl1.SelectTab(0);
        }

        private void button20_Click(object sender, EventArgs e)
        {
            tabControl1.SelectTab(0);
        }

        private void button19_Click(object sender, EventArgs e)
        {
            tabControl1.SelectTab(0);
        }

        private void button18_Click(object sender, EventArgs e)
        {
            tabControl1.SelectTab(0);
        }

        private void button17_Click(object sender, EventArgs e)
        {
            tabControl1.SelectTab(0);
        }

        private void button16_Click(object sender, EventArgs e)
        {
            tabControl1.SelectTab(0);
        }

        private void button15_Click(object sender, EventArgs e)
        {
            tabControl1.SelectTab(0);
        }

        private void button13_Click(object sender, EventArgs e)
        {
            tabControl1.SelectTab(0);
        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void button24_Click(object sender, EventArgs e)
        {
            label16.Visible = false;
            string name = textBox1.Text;
            string age = textBox2.Text;
            string type = "";
            string duration = "";
            Membership membership = new Membership(type, 0, duration);
            if (checkBox1.Checked)
            {
                if (radioButton1.Checked)
                {
                    membership.Type = radioButton1.Text;
                    if (radioButton3.Checked)
                    {
                        membership.Duration = radioButton3.Text;
                        membership.Price = 50;
                        label16.Text = membership.Price.ToString();
                    }
                    else if (radioButton4.Checked)
                    {
                        membership.Duration = radioButton4.Text;
                        membership.Price = 500;
                        label16.Text = membership.Price.ToString();
                    }
                }
                else if (radioButton2.Checked)
                {
                    membership.Type = radioButton2.Text;
                    if (radioButton3.Checked)
                    {
                        membership.Duration = radioButton3.Text;
                        membership.Price = 70;
                        label16.Text = membership.Price.ToString();
                    }
                    else if (radioButton4.Checked)
                    {
                        membership.Duration = radioButton4.Text;
                        membership.Price = 600;
                        label16.Text = membership.Price.ToString();
                    }
                }
            }
            label16.Visible = true;
            try
            {
                Client client = new Client(name, int.Parse(age), membership);
                MessageBox.Show(clubController.AddClient(client));
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            textBox1.Clear();
            textBox2.Clear();
            checkBox1.Checked = false;  
            groupBox14.Visible = false;

        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked)
            {
                groupBox14.Visible = true;
            }
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void radioButton3_CheckedChanged(object sender, EventArgs e)
        {
            string type = "";
            string duration = "";
            Membership membership = new Membership(type, 0, duration);
            if (checkBox1.Checked)
            {
                if (radioButton1.Checked)
                {
                    type = radioButton1.Text;
                    if (radioButton3.Checked)
                    {
                        duration = radioButton3.Text;
                        membership.Price = 50;
                        label16.Text = membership.Price.ToString();
                    }
                }
                else if (radioButton2.Checked)
                {
                    type = radioButton2.Text;
                    if (radioButton3.Checked)
                    {
                        duration = radioButton3.Text;
                        membership.Price = 70;
                        label16.Text = membership.Price.ToString();
                    }
                }
            }
            label16.Visible = true;
        }

        private void radioButton4_CheckedChanged(object sender, EventArgs e)
        {
            string type = "";
            string duration = "";
            Membership membership = new Membership(type, 0, duration);
            if (checkBox1.Checked)
            {
                if (radioButton1.Checked)
                {
                    if (radioButton4.Checked)
                    {
                        duration = radioButton4.Text;
                        membership.Price = 500;
                        label16.Text = membership.Price.ToString();
                    }
                }
                else if (radioButton2.Checked)
                {
                    if (radioButton4.Checked)
                    {
                        duration = radioButton4.Text;
                        membership.Price = 600;
                        label16.Text = membership.Price.ToString();
                    }
                }
            }
            label16.Visible = true;
        }

        private void button25_Click(object sender, EventArgs e)
        {
            string name = textBox3.Text;
            string duration = textBox4.Text;
            DateTime start = DateTime.Parse(textBox5.Text);
            var c = comboBox7.SelectedItem;
            if (c == null)
            {
                MessageBox.Show("Select a coach");
            }
            else
            {
                try
                {
                    Workout workout = new Workout(name, int.Parse(duration), start, (Coach)c);
                    MessageBox.Show(clubController.AddWorkout(workout));
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }

            }
            textBox3.Clear();
            textBox4.Clear();
            textBox5.Clear();

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            comboBox7.DataSource = clubController.Club.Coaches;
            comboBox7.DisplayMember = "Name";

            comboBox1.DataSource = clubController.Club.Clients;
            comboBox1.DisplayMember = "Name";

            comboBox2.DataSource = clubController.Club.Workouts;
            comboBox2.DisplayMember = "Name";

            comboBox3.DataSource = clubController.Club.Coaches;
            comboBox3.DisplayMember = "Name";

            comboBox4.DataSource = clubController.Club.Clients;
            comboBox4.DisplayMember = "Name";

            comboBox5.DataSource = clubController.Club.Workouts;
            comboBox5.DisplayMember = "Name";

            comboBox6.DataSource = clubController.Club.Clients;
            comboBox6.DisplayMember = "Name";
        }

        private void button34_Click(object sender, EventArgs e)
        {
            listBox4.Items.Clear();

            if (comboBox6.SelectedItem is Client client)
            {
                if (client.Workouts.Count == 0)
                {
                    listBox4.Items.Add("No workouts");
                }
                foreach (var item in client.Workouts)
                {
                    listBox4.Items.Add(item.ToString());
                }
            }
        }

        private void button33_Click(object sender, EventArgs e)
        {
            if (comboBox4.SelectedItem is Client client && comboBox5.SelectedItem is Workout workout)
            {
                client.Workouts.Add(workout);
                MessageBox.Show("Workout added");
            }
            pictureBox1.Visible= true;
        }

        private void button29_Click(object sender, EventArgs e)
        {
            listBox3.Items.Clear();
            foreach (var coach in clubController.CoachInfo())
            {
                listBox3.Items.Add(coach);
            }
            
        }

        private void button28_Click(object sender, EventArgs e)
        {
            listBox2.Items.Clear();
            
            foreach (var item in clubController.WorkoutsInfo())
            {
                listBox2.Items.Add(item);
            }
        }

        private void button27_Click(object sender, EventArgs e)
        {
            listBox1.Items.Clear();
            foreach (var item in clubController.ClientsInfo())
            {
                listBox1.Items.Add(item);
            }
        }

        private void button32_Click(object sender, EventArgs e)
        {
            var c = (Coach)comboBox3.SelectedItem;
            MessageBox.Show(clubController.RemoveCoach(c));
            pictureBox12.Visible= true;
            pictureBox14.Visible= true;

        }

        private void button31_Click(object sender, EventArgs e)
        {
            var w = (Workout)comboBox2.SelectedItem;
            MessageBox.Show(clubController.RemoveWorkout(w));
            
        }

        private void button30_Click(object sender, EventArgs e)
        {
            var c = (Client)comboBox1.SelectedItem;
            MessageBox.Show(clubController.RemoveClient(c));
            pictureBox10.Visible= true;
            pictureBox13.Visible= true;
        }

        private void button26_Click(object sender, EventArgs e)
        {
            string name = textBox6.Text;
            string age = textBox7.Text;

            try
            {
                Coach coach = new Coach(name, int.Parse(age));
                MessageBox.Show(clubController.AddCoach(coach));
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            textBox6.Clear();
            textBox7.Clear();
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            var workout = (Workout)comboBox2.SelectedItem;

            switch (workout.Name)
            {
                case "Tabata":
                    pictureBox11.Image = Properties.Resources.tabata;
                    break;
                case "Functional":
                    pictureBox11.Image = Properties.Resources.functional;
                    break;
                case "Steel":
                    pictureBox11.Image = Properties.Resources.steel1;
                    break;
                case "Conditioning":
                    pictureBox11.Image = Properties.Resources.Circuits;
                    break;
            }

        }

        private void comboBox5_SelectedIndexChanged(object sender, EventArgs e)
        {
            var workout = (Workout)comboBox5.SelectedItem;

            switch (workout.Name)
            {
                case "Tabata":
                    pictureBox1.Image = Properties.Resources.tabata;
                    break;
                case "Functional":
                    pictureBox1.Image = Properties.Resources.functional;
                    break;
                case "Steel":
                    pictureBox1.Image = Properties.Resources.steel1;
                    break;
                case "Conditioning":
                    pictureBox1.Image = Properties.Resources.Circuits;
                    break;
            }
        }

        private void comboBox3_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
