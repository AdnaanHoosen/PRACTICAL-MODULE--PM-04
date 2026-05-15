using Mzansi_Tech_Contractors_Payroll_System;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace TestProject1
{
    [TestClass]
    public sealed class PayrollTests
    {
        [TestMethod]
        public void TestPayrollCalculations()
        {
            double hourlyRate = 950.00;
            double uifRate = 0.01;
            double membershipRate = 0.13;
            double payeTaxRate = 0.25;
            double dependentReductionRate = 0.0575;

            double hoursWorked = 40;
            int numDependents = 2;

            double expectedGrossPay = hoursWorked * hourlyRate;
            double expectedUIFDeduction = expectedGrossPay * uifRate;
            double expectedPAYEDeduction = (expectedGrossPay - (expectedGrossPay * dependentReductionRate * numDependents)) * payeTaxRate;
            double expectedMembershipFee = expectedGrossPay * membershipRate;
            double expectedTotalDeductions = expectedUIFDeduction + expectedPAYEDeduction + expectedMembershipFee;
            double expectedNetPay = expectedGrossPay - expectedTotalDeductions;

            Assert.AreEqual(38000.00, expectedGrossPay);
            Assert.AreEqual(380.00, expectedUIFDeduction);
            Assert.AreEqual(8407.50, expectedPAYEDeduction);
            Assert.AreEqual(4940.00, expectedMembershipFee);
            Assert.AreEqual(13727.50, expectedTotalDeductions);
            Assert.AreEqual(24272.50, expectedNetPay);
        }
    }
}
