using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Racing
{
    public partial class Statistics : MainForm
    {
        public Statistics()
        {
            InitializeComponent();
        }

        private void Statistics_Load(object sender, EventArgs e)
        {
           
            var q = from s in Program.scores
                    orderby s
                    select s;

            var q1 = from d in Program.durations
                        orderby d
                        select d;

            if (Program.NumOfG != 0)
            {
                dataGridView1.Rows.Add("# Of Games ", Program.NumOfG);
                dataGridView1.Rows.Add("# Of Profiles ", Program.Players.Count);
                dataGridView1.Rows.Add("Highest Score ", q.Last());
                dataGridView1.Rows.Add("Lowest Score ", q.First());
                dataGridView1.Rows.Add("Minimum Duration ", q1.First());
                dataGridView1.Rows.Add("Maximum Duration ", q1.Last());
                dataGridView1.Rows.Add("Total Duration ", q1.Sum());
            }


            
        }
    }
}
