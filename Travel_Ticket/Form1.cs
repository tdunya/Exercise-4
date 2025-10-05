using System;
using System.Windows.Forms;

namespace Travel_Ticket
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            
            string from = comboBox1.SelectedItem?.ToString() ?? comboBox1.Text ?? "";
            string to = comboBox2.SelectedItem?.ToString() ?? comboBox2.Text ?? "";
            string date = maskedTextBox1.Text;
            string time = maskedTextBox2.Text;
            string seat = textBox1.Text;
           
            string name = textBox3.Text;
            string ZipCode = maskedTextBox3.Text;
            string phone = maskedTextBox4.Text;
            string email = textBox2.Text;
            string ticket = "From: " + from +
                            "\nTo: " + to +
                            "\nDate: " + date +
                            "\nTime: " + time +
                            "\nSeat No: " + seat +
                            "\nName: " + name +
                            "\nZip Code: " + ZipCode +
                            "\nPhone: " + phone +
                            "\nEmail: " + email;
            listBox1.Items.Add(ticket);
        }

        private void button1_Click(object sender, EventArgs e)
        {
        
            string temp = comboBox1.SelectedItem?.ToString() ?? comboBox1.Text ?? "";
            string dest = comboBox2.SelectedItem?.ToString() ?? comboBox2.Text ?? "";
            comboBox1.Text = dest;
            comboBox2.Text = temp;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (listBox1.SelectedItem != null)
                listBox1.Items.Remove(listBox1.SelectedItem);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
