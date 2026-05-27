using System.Data;

namespace SectionC
{
    public partial class Form1 : Form
    {
        private readonly DataTable tblMobilePhones = new("tblMobilePhones");

        public Form1()
        {
            InitializeComponent();
            tblMobilePhones.Columns.Add("MobileCode", typeof(string));
            tblMobilePhones.Columns.Add("Make", typeof(string));
            tblMobilePhones.Columns.Add("Quantity", typeof(int));
            tblMobilePhones.PrimaryKey = new[] { tblMobilePhones.Columns["MobileCode"]! };
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            DataRow? record = tblMobilePhones.Rows.Find(txtCode.Text);

            if (record == null)
            {
                lblOutput.Text = "Record NOT Found";
                return;
            }

            tblMobilePhones.Rows.Remove(record);
            lblOutput.Text = "Record Deleted";
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            string code = txtCode.Text;
            string make = txtMake.Text;
            int quantity = int.Parse(txtQuantity.Text);

            tblMobilePhones.Rows.Add(code, make, quantity);
            lblOutput.Text = "Record Added";
        }

        private void btnFind_Click(object sender, EventArgs e)
        {
            DataRow? record = tblMobilePhones.Rows.Find(txtCode.Text);
            lblOutput.Text = record == null ? "Record NOT Found" : "Record Found";
        }
    }
}
