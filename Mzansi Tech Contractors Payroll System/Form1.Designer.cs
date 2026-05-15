namespace Mzansi_Tech_Contractors_Payroll_System
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblTitle = new Label();
            lblName = new Label();
            lblHours = new Label();
            lblDependents = new Label();
            txtName = new TextBox();
            txtHours = new TextBox();
            txtDependents = new TextBox();
            btnCalculate = new Button();
            btnClear = new Button();
            btnExit = new Button();
            lblGrossPayLabel = new Label();
            lblUIFLabel = new Label();
            lblPAYELabel = new Label();
            lblMembershipLabel = new Label();
            lblTotalDeductionsLabel = new Label();
            lblNetPayLabel = new Label();
            txtGrossPay = new TextBox();
            txtUIF = new TextBox();
            txtPAYE = new TextBox();
            txtMembership = new TextBox();
            txtTotalDeductions = new TextBox();
            txtNetPay = new TextBox();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(71, 33);
            lblTitle.Margin = new Padding(4, 0, 4, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(613, 45);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Mzansi Tech Contractors Payroll System";
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.ForeColor = Color.White;
            lblName.Location = new Point(71, 117);
            lblName.Margin = new Padding(4, 0, 4, 0);
            lblName.Name = "lblName";
            lblName.Size = new Size(152, 25);
            lblName.TabIndex = 1;
            lblName.Text = "Contractor Name:";
            // 
            // lblHours
            // 
            lblHours.AutoSize = true;
            lblHours.ForeColor = Color.White;
            lblHours.Location = new Point(71, 167);
            lblHours.Margin = new Padding(4, 0, 4, 0);
            lblHours.Name = "lblHours";
            lblHours.Size = new Size(131, 25);
            lblHours.TabIndex = 2;
            lblHours.Text = "Hours Worked:";
            // 
            // lblDependents
            // 
            lblDependents.AutoSize = true;
            lblDependents.ForeColor = Color.White;
            lblDependents.Location = new Point(71, 217);
            lblDependents.Margin = new Padding(4, 0, 4, 0);
            lblDependents.Name = "lblDependents";
            lblDependents.Size = new Size(204, 25);
            lblDependents.TabIndex = 3;
            lblDependents.Text = "Number of Dependents:";
            // 
            // txtName
            // 
            txtName.Location = new Point(286, 112);
            txtName.Margin = new Padding(4, 5, 4, 5);
            txtName.Name = "txtName";
            txtName.Size = new Size(284, 31);
            txtName.TabIndex = 4;
            // 
            // txtHours
            // 
            txtHours.Location = new Point(286, 162);
            txtHours.Margin = new Padding(4, 5, 4, 5);
            txtHours.Name = "txtHours";
            txtHours.Size = new Size(284, 31);
            txtHours.TabIndex = 5;
            // 
            // txtDependents
            // 
            txtDependents.Location = new Point(286, 212);
            txtDependents.Margin = new Padding(4, 5, 4, 5);
            txtDependents.Name = "txtDependents";
            txtDependents.Size = new Size(284, 31);
            txtDependents.TabIndex = 6;
            // 
            // btnCalculate
            // 
            btnCalculate.Location = new Point(286, 267);
            btnCalculate.Margin = new Padding(4, 5, 4, 5);
            btnCalculate.Name = "btnCalculate";
            btnCalculate.Size = new Size(136, 50);
            btnCalculate.TabIndex = 7;
            btnCalculate.Text = "Calculate";
            btnCalculate.UseVisualStyleBackColor = true;
            btnCalculate.Click += btnCalculate_Click;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(436, 267);
            btnClear.Margin = new Padding(4, 5, 4, 5);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(136, 50);
            btnClear.TabIndex = 8;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // btnExit
            // 
            btnExit.Location = new Point(586, 267);
            btnExit.Margin = new Padding(4, 5, 4, 5);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(136, 50);
            btnExit.TabIndex = 21;
            btnExit.Text = "Exit";
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += btnExit_Click;
            // 
            // lblGrossPayLabel
            // 
            lblGrossPayLabel.AutoSize = true;
            lblGrossPayLabel.ForeColor = Color.White;
            lblGrossPayLabel.Location = new Point(71, 350);
            lblGrossPayLabel.Margin = new Padding(4, 0, 4, 0);
            lblGrossPayLabel.Name = "lblGrossPayLabel";
            lblGrossPayLabel.Size = new Size(93, 25);
            lblGrossPayLabel.TabIndex = 9;
            lblGrossPayLabel.Text = "Gross Pay:";
            // 
            // lblUIFLabel
            // 
            lblUIFLabel.AutoSize = true;
            lblUIFLabel.ForeColor = Color.White;
            lblUIFLabel.Location = new Point(71, 400);
            lblUIFLabel.Margin = new Padding(4, 0, 4, 0);
            lblUIFLabel.Name = "lblUIFLabel";
            lblUIFLabel.Size = new Size(129, 25);
            lblUIFLabel.TabIndex = 10;
            lblUIFLabel.Text = "UIF Deduction:";
            // 
            // lblPAYELabel
            // 
            lblPAYELabel.AutoSize = true;
            lblPAYELabel.ForeColor = Color.White;
            lblPAYELabel.Location = new Point(71, 450);
            lblPAYELabel.Margin = new Padding(4, 0, 4, 0);
            lblPAYELabel.Name = "lblPAYELabel";
            lblPAYELabel.Size = new Size(142, 25);
            lblPAYELabel.TabIndex = 11;
            lblPAYELabel.Text = "PAYE Deduction:";
            // 
            // lblMembershipLabel
            // 
            lblMembershipLabel.AutoSize = true;
            lblMembershipLabel.ForeColor = Color.White;
            lblMembershipLabel.Location = new Point(71, 500);
            lblMembershipLabel.Margin = new Padding(4, 0, 4, 0);
            lblMembershipLabel.Name = "lblMembershipLabel";
            lblMembershipLabel.Size = new Size(148, 25);
            lblMembershipLabel.TabIndex = 12;
            lblMembershipLabel.Text = "Membership Fee:";
            // 
            // lblTotalDeductionsLabel
            // 
            lblTotalDeductionsLabel.AutoSize = true;
            lblTotalDeductionsLabel.ForeColor = Color.White;
            lblTotalDeductionsLabel.Location = new Point(71, 550);
            lblTotalDeductionsLabel.Margin = new Padding(4, 0, 4, 0);
            lblTotalDeductionsLabel.Name = "lblTotalDeductionsLabel";
            lblTotalDeductionsLabel.Size = new Size(148, 25);
            lblTotalDeductionsLabel.TabIndex = 13;
            lblTotalDeductionsLabel.Text = "Total Deductions:";
            // 
            // lblNetPayLabel
            // 
            lblNetPayLabel.AutoSize = true;
            lblNetPayLabel.ForeColor = Color.White;
            lblNetPayLabel.Location = new Point(71, 600);
            lblNetPayLabel.Margin = new Padding(4, 0, 4, 0);
            lblNetPayLabel.Name = "lblNetPayLabel";
            lblNetPayLabel.Size = new Size(76, 25);
            lblNetPayLabel.TabIndex = 14;
            lblNetPayLabel.Text = "Net Pay:";
            // 
            // txtGrossPay
            // 
            txtGrossPay.Location = new Point(286, 345);
            txtGrossPay.Margin = new Padding(4, 5, 4, 5);
            txtGrossPay.Name = "txtGrossPay";
            txtGrossPay.ReadOnly = true;
            txtGrossPay.Size = new Size(284, 31);
            txtGrossPay.TabIndex = 15;
            // 
            // txtUIF
            // 
            txtUIF.Location = new Point(286, 395);
            txtUIF.Margin = new Padding(4, 5, 4, 5);
            txtUIF.Name = "txtUIF";
            txtUIF.ReadOnly = true;
            txtUIF.Size = new Size(284, 31);
            txtUIF.TabIndex = 16;
            // 
            // txtPAYE
            // 
            txtPAYE.Location = new Point(286, 445);
            txtPAYE.Margin = new Padding(4, 5, 4, 5);
            txtPAYE.Name = "txtPAYE";
            txtPAYE.ReadOnly = true;
            txtPAYE.Size = new Size(284, 31);
            txtPAYE.TabIndex = 17;
            // 
            // txtMembership
            // 
            txtMembership.Location = new Point(286, 495);
            txtMembership.Margin = new Padding(4, 5, 4, 5);
            txtMembership.Name = "txtMembership";
            txtMembership.ReadOnly = true;
            txtMembership.Size = new Size(284, 31);
            txtMembership.TabIndex = 18;
            // 
            // txtTotalDeductions
            // 
            txtTotalDeductions.Location = new Point(286, 545);
            txtTotalDeductions.Margin = new Padding(4, 5, 4, 5);
            txtTotalDeductions.Name = "txtTotalDeductions";
            txtTotalDeductions.ReadOnly = true;
            txtTotalDeductions.Size = new Size(284, 31);
            txtTotalDeductions.TabIndex = 19;
            // 
            // txtNetPay
            // 
            txtNetPay.Location = new Point(286, 595);
            txtNetPay.Margin = new Padding(4, 5, 4, 5);
            txtNetPay.Name = "txtNetPay";
            txtNetPay.ReadOnly = true;
            txtNetPay.Size = new Size(284, 31);
            txtNetPay.TabIndex = 20;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.RoyalBlue;
            ClientSize = new Size(768, 685);
            Controls.Add(txtNetPay);
            Controls.Add(txtTotalDeductions);
            Controls.Add(txtMembership);
            Controls.Add(txtPAYE);
            Controls.Add(txtUIF);
            Controls.Add(txtGrossPay);
            Controls.Add(lblNetPayLabel);
            Controls.Add(lblTotalDeductionsLabel);
            Controls.Add(lblMembershipLabel);
            Controls.Add(lblPAYELabel);
            Controls.Add(lblUIFLabel);
            Controls.Add(lblGrossPayLabel);
            Controls.Add(btnExit);
            Controls.Add(btnClear);
            Controls.Add(btnCalculate);
            Controls.Add(txtDependents);
            Controls.Add(txtHours);
            Controls.Add(txtName);
            Controls.Add(lblDependents);
            Controls.Add(lblHours);
            Controls.Add(lblName);
            Controls.Add(lblTitle);
            Margin = new Padding(4, 5, 4, 5);
            Name = "Form1";
            Text = "Mzansi Tech Contractors Payroll System";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label lblName;
        private Label lblHours;
        private Label lblDependents;
        private TextBox txtName;
        private TextBox txtHours;
        private TextBox txtDependents;
        private Button btnCalculate;
        private Button btnClear;
        private Button btnExit;
        private Label lblGrossPayLabel;
        private Label lblUIFLabel;
        private Label lblPAYELabel;
        private Label lblMembershipLabel;
        private Label lblTotalDeductionsLabel;
        private Label lblNetPayLabel;
        private TextBox txtGrossPay;
        private TextBox txtUIF;
        private TextBox txtPAYE;
        private TextBox txtMembership;
        private TextBox txtTotalDeductions;
        private TextBox txtNetPay;
    }
}
