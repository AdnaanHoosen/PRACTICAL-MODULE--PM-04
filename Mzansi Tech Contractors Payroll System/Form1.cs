using System;
using System.Windows.Forms;

namespace Mzansi_Tech_Contractors_Payroll_System
{
    public partial class Form1 : Form
    {
        private const double HOURLY_RATE = 950.00;
        private const double UIF_RATE = 0.01;
        private const double MEMBERSHIP_RATE = 0.13;
        private const double PAYE_TAX_RATE = 0.25;
        private const double DEPENDENT_REDUCTION_RATE = 0.0575;

        public Form1()
        {
            InitializeComponent();
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtName.Text))
                {
                    MessageBox.Show("Please enter the contractor name.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (!double.TryParse(txtHours.Text, out double hoursWorked) || hoursWorked < 0)
                {
                    MessageBox.Show("Please enter a valid number of hours worked.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (!int.TryParse(txtDependents.Text, out int numDependents) || numDependents < 0)
                {
                    MessageBox.Show("Please enter a valid number of dependents.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                double grossPay = hoursWorked * HOURLY_RATE;
                double uifDeduction = grossPay * UIF_RATE;
                
                double payeDeduction = (grossPay - (grossPay * DEPENDENT_REDUCTION_RATE * numDependents)) * PAYE_TAX_RATE;
                
                double membershipFee = grossPay * MEMBERSHIP_RATE;
                
                double totalDeductions = uifDeduction + payeDeduction + membershipFee;
                double netPay = grossPay - totalDeductions;

                txtGrossPay.Text = grossPay.ToString("C");
                txtUIF.Text = uifDeduction.ToString("C");
                txtPAYE.Text = payeDeduction.ToString("C");
                txtMembership.Text = membershipFee.ToString("C");
                txtTotalDeductions.Text = totalDeductions.ToString("C");
                txtNetPay.Text = netPay.ToString("C");
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred during calculation: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtName.Clear();
            txtHours.Clear();
            txtDependents.Clear();
            txtGrossPay.Clear();
            txtUIF.Clear();
            txtPAYE.Clear();
            txtMembership.Clear();
            txtTotalDeductions.Clear();
            txtNetPay.Clear();
            txtName.Focus();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
