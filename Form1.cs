using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LINQwinform
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        public BoxOffice boxOffice = new BoxOffice("Касса");
        public void ReadFile()
        {
            StreamReader read = new StreamReader("C:\\2024\\LINQwinform\\TextFile1.txt");
            try
            {
                while (true)
                {
                    string s = read.ReadLine();
                    MessageBox.Show(s);
                    //boxOffice.AddTicket(s[0], Convert.ToInt32(s[1]), Convert.ToInt32(s[2]), Convert.ToInt32(s[3]));
                    //MessageBox.Show(s[3]);
                }
            }
            catch (Exception) { read.Close(); }
        }

        public void WriteFile()
        {
            StreamWriter write = new StreamWriter("C:\\2024\\LINQwinform\\TextFile2.txt");
            var list = boxOffice.tickets;
            try
            {
                foreach ( var ticket in list ) write.WriteLine(ticket.ToString());
            }
            catch (Exception) {write.Close(); }
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            ReadFile("C:\\2024\\LINQwinform\\TextFile1.txt");
            //ReadFile();
            MessageBox.Show(boxOffice.tickets[0].EventName);
            foreach ( var ticket in boxOffice.tickets )
            {
                if ( ticket != null ) listBoxBoxOffice.Items.Add( ticket.ToString() );
            }
        }

        public void ReadFile(string filename)
        {
            if (!File.Exists(filename)) return;
            var lines = File.ReadAllLines(filename);
            foreach (var line in lines)
            {
                try
                {
                    string[] s = line.Split();
                    Ticket ticket = new Ticket(s[0], Convert.ToInt32(s[1]), Convert.ToInt32(s[2]), Convert.ToInt32(s[3]));
                }
                catch { }
            }
        }
    }
}
