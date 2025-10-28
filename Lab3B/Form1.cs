//I, Ashutosh Vyas, 000944693 certify that this material is my original work.  No other person's work has been used without due acknowledgement.

using System;
using System.Windows.Forms;

namespace Lab3B
{
    /// <summary>
    /// Represents the main form of the application, providing functionality for selecting hairdressers and services,
    /// calculating total costs, and managing the user interface interactions.
    /// </summary>
    public partial class Form1 : Form
    {
        private string hairDresser = "Jane Samley";
        private string service = "";
        private int count = 0;
        private int total = 0;
        /// <summary>
        /// Initializes a new instance of the <see cref="Form1"/> class.
        /// </summary>
        public Form1()
        {
            InitializeComponent();
            button1.Enabled = false;
            button2.Enabled = false;
        }
       /// <summary>
       /// Handles the event when the selected index of <see cref="listBox1"/> changes.
       /// </summary>
       /// <param name="sender">The source of the event.</param>
       /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            comboBox1.Enabled = false;
            button1.Enabled = true;
          
            if (listBox1.SelectedItem != null)
            {
                service = listBox1.SelectedItem.ToString().Trim();
            }
        }
        /// <summary>
        /// Handles the event when the selected index of the combo box changes.
        /// </summary>
        /// <param name="sender">The source of the event, typically the combo box.</param>
        /// <param name="e">The event data associated with the selection change.</param>
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            hairDresser = comboBox1.SelectedItem.ToString().Trim();
        }
        /// <summary>
        /// Handles the click event for the first button, updating the service and hairdresser selections, and
        /// calculating the total cost based on the selected options.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void button1_Click(object sender, EventArgs e)
        {
            listBox1.ClearSelected();
            button2.Enabled = true;
            if (count > 0)
            {
                listBox2.Items.Add(service);
                switch (service)
                {
                    case "Cut": total += 30; listBox3.Items.Add("$30.00"); break;
                    case "Wash, blow-dry, and style": total += 20; listBox3.Items.Add("$20.00"); break;
                    case "Colour": total += 40; listBox3.Items.Add("$40.00"); break;
                    case "Highlights": total += 50; listBox3.Items.Add("$50.00"); break;
                    case "Extension": total += 200; listBox3.Items.Add("$200.00"); break;
                    case "Up-do": total += 60; listBox3.Items.Add("$60.00"); break;
                }

            }
            else
            {
                listBox2.Items.Add(hairDresser);
                switch (hairDresser)
                {
                    case "Jane Samley": total += 30; listBox3.Items.Add("$30.00"); break;
                    case "Pat Johnson": total += 45; listBox3.Items.Add("$45.00"); break;
                    case "Ron Chambers": total += 40; listBox3.Items.Add("$40.00"); break;
                    case "Sue Collins": total += 50; listBox3.Items.Add("$50.00"); break;
                    case "Laurie Sanders": total += 55; listBox3.Items.Add("$55.00"); break;
                }
                listBox2.Items.Add(service);
                switch (service)
                {
                    case "Cut": total += 30; listBox3.Items.Add("$30.00"); break;
                    case "Wash, blow-dry, and style": total += 20; listBox3.Items.Add("$20.00"); break;
                    case "Colour": total += 40; listBox3.Items.Add("$40.00"); break;    
                    case "Highlights": total += 50; listBox3.Items.Add("$50.00"); break;
                    case "Extension": total += 200; listBox3.Items.Add("$200.00"); break;
                    case "Up-do": total += 60; listBox3.Items.Add("$60.00"); break;
                }
            }
            count++;
        }
        /// <summary>
        /// Handles the click event of the button to display the total amount in a formatted string.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void button2_Click(object sender, EventArgs e)
        {
            richTextBox3.Text = "$" + total.ToString() + ".00";
        }
        /// <summary>
        /// Handles the Click event of the button3 control, resetting the UI elements to their initial state.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void button3_Click(object sender, EventArgs e)
        {
            comboBox1.SelectedIndex = 0;
            listBox1.ClearSelected();
            listBox2.ClearSelected();
            listBox2.Items.Clear();
            listBox3.Items.Clear(); 
            listBox3.ClearSelected();
            count = 0;
            total = 0;
            richTextBox3.Text = string.Empty;
            button1.Enabled= false;
            button2.Enabled= false;
            comboBox1.Enabled = true;

        }
        /// <summary>
        /// Handles the Click event of the button4 control and exits the application.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The <see cref="EventArgs"/> instance containing the event data.</param>
        private void button4_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
