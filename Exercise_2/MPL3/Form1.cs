namespace MPL3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string gender = "";
            if (radioButton1.Checked) gender = "Male";
            else if (radioButton2.Checked) gender = "Female";
            else if (radioButton3.Checked) gender = "Other";

            string city = "";
            if (listBox1.SelectedItem != null)
                city = listBox1.SelectedItem.ToString();

            string country = comboBox1.Text;

            string languages = "";
            if (checkBox1.Checked) languages += "C# ";
            if (checkBox2.Checked) languages += "C++ ";
            if (checkBox3.Checked) languages += "Java ";
            if (checkBox4.Checked) languages += "Other ";


            string info = "Gender: " + gender + "\n" +
                          "City: " + city + "\n" +
                          "Country: " + country + "\n" +
                          "Languages: " + languages;

            MessageBox.Show(info, "Personal Information");
        }
    }
}
