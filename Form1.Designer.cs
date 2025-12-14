namespace dailyhealth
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
            this.lblTitle = new System.Windows.Forms.Label();
            this.grpUserInfo = new System.Windows.Forms.GroupBox();
            this.txtName = new System.Windows.Forms.TextBox();
            this.txtAge = new System.Windows.Forms.TextBox();
            this.txtHeight = new System.Windows.Forms.TextBox();
            this.txtWeight = new System.Windows.Forms.TextBox();
            this.cmbGender = new System.Windows.Forms.ComboBox();
            this.lblName = new System.Windows.Forms.Label();
            this.lblAge = new System.Windows.Forms.Label();
            this.lblGender = new System.Windows.Forms.Label();
            this.lblHeight = new System.Windows.Forms.Label();
            this.lblWeight = new System.Windows.Forms.Label();
            this.grpDailyTracking = new System.Windows.Forms.GroupBox();
            this.txtWater = new System.Windows.Forms.TextBox();
            this.txtSleep = new System.Windows.Forms.TextBox();
            this.cmbActivity = new System.Windows.Forms.ComboBox();
            this.chkBreakfast = new System.Windows.Forms.CheckBox();
            this.chkLunch = new System.Windows.Forms.CheckBox();
            this.chkDinner = new System.Windows.Forms.CheckBox();
            this.lblWater = new System.Windows.Forms.Label();
            this.lblSleep = new System.Windows.Forms.Label();
            this.lblActivity = new System.Windows.Forms.Label();
            this.lblMeals = new System.Windows.Forms.Label();
            this.grpResults = new System.Windows.Forms.GroupBox();
            this.lblBMIResult = new System.Windows.Forms.Label();
            this.lblHealthFeedback = new System.Windows.Forms.Label();
            this.progressBar = new System.Windows.Forms.ProgressBar();
            this.lblProgress = new System.Windows.Forms.Label();
            this.btnCalculateBMI = new System.Windows.Forms.Button();
            this.btnSaveData = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnShowSummary = new System.Windows.Forms.Button();
            this.lstSummary = new System.Windows.Forms.ListBox();
            this.grpUserInfo.SuspendLayout();
            this.grpDailyTracking.SuspendLayout();
            this.grpResults.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.DarkBlue;
            this.lblTitle.Location = new System.Drawing.Point(250, 10);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(280, 32);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Daily Health Program";
            // 
            // grpUserInfo
            // 
            this.grpUserInfo.Controls.Add(this.lblWeight);
            this.grpUserInfo.Controls.Add(this.lblHeight);
            this.grpUserInfo.Controls.Add(this.lblGender);
            this.grpUserInfo.Controls.Add(this.lblAge);
            this.grpUserInfo.Controls.Add(this.lblName);
            this.grpUserInfo.Controls.Add(this.cmbGender);
            this.grpUserInfo.Controls.Add(this.txtWeight);
            this.grpUserInfo.Controls.Add(this.txtHeight);
            this.grpUserInfo.Controls.Add(this.txtAge);
            this.grpUserInfo.Controls.Add(this.txtName);
            this.grpUserInfo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.grpUserInfo.Location = new System.Drawing.Point(20, 55);
            this.grpUserInfo.Name = "grpUserInfo";
            this.grpUserInfo.Size = new System.Drawing.Size(350, 200);
            this.grpUserInfo.TabIndex = 1;
            this.grpUserInfo.TabStop = false;
            this.grpUserInfo.Text = "User Information";
            // 
            // txtName
            // 
            this.txtName.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtName.Location = new System.Drawing.Point(120, 30);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(200, 23);
            this.txtName.TabIndex = 0;
            // 
            // txtAge
            // 
            this.txtAge.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtAge.Location = new System.Drawing.Point(120, 60);
            this.txtAge.Name = "txtAge";
            this.txtAge.Size = new System.Drawing.Size(200, 23);
            this.txtAge.TabIndex = 1;
            // 
            // txtHeight
            // 
            this.txtHeight.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtHeight.Location = new System.Drawing.Point(120, 120);
            this.txtHeight.Name = "txtHeight";
            this.txtHeight.Size = new System.Drawing.Size(200, 23);
            this.txtHeight.TabIndex = 3;
            // 
            // txtWeight
            // 
            this.txtWeight.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtWeight.Location = new System.Drawing.Point(120, 150);
            this.txtWeight.Name = "txtWeight";
            this.txtWeight.Size = new System.Drawing.Size(200, 23);
            this.txtWeight.TabIndex = 4;
            // 
            // cmbGender
            // 
            this.cmbGender.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbGender.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbGender.FormattingEnabled = true;
            this.cmbGender.Items.AddRange(new object[] {
            "Male",
            "Female",
            "Other"});
            this.cmbGender.Location = new System.Drawing.Point(120, 90);
            this.cmbGender.Name = "cmbGender";
            this.cmbGender.Size = new System.Drawing.Size(200, 23);
            this.cmbGender.TabIndex = 2;
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblName.Location = new System.Drawing.Point(20, 33);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(42, 15);
            this.lblName.TabIndex = 5;
            this.lblName.Text = "Name:";
            // 
            // lblAge
            // 
            this.lblAge.AutoSize = true;
            this.lblAge.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblAge.Location = new System.Drawing.Point(20, 63);
            this.lblAge.Name = "lblAge";
            this.lblAge.Size = new System.Drawing.Size(31, 15);
            this.lblAge.TabIndex = 6;
            this.lblAge.Text = "Age:";
            // 
            // lblGender
            // 
            this.lblGender.AutoSize = true;
            this.lblGender.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblGender.Location = new System.Drawing.Point(20, 93);
            this.lblGender.Name = "lblGender";
            this.lblGender.Size = new System.Drawing.Size(48, 15);
            this.lblGender.TabIndex = 7;
            this.lblGender.Text = "Gender:";
            // 
            // lblHeight
            // 
            this.lblHeight.AutoSize = true;
            this.lblHeight.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblHeight.Location = new System.Drawing.Point(20, 123);
            this.lblHeight.Name = "lblHeight";
            this.lblHeight.Size = new System.Drawing.Size(71, 15);
            this.lblHeight.TabIndex = 8;
            this.lblHeight.Text = "Height (cm):";
            // 
            // lblWeight
            // 
            this.lblWeight.AutoSize = true;
            this.lblWeight.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblWeight.Location = new System.Drawing.Point(20, 153);
            this.lblWeight.Name = "lblWeight";
            this.lblWeight.Size = new System.Drawing.Size(72, 15);
            this.lblWeight.TabIndex = 9;
            this.lblWeight.Text = "Weight (kg):";
            // 
            // grpDailyTracking
            // 
            this.grpDailyTracking.Controls.Add(this.lblMeals);
            this.grpDailyTracking.Controls.Add(this.lblActivity);
            this.grpDailyTracking.Controls.Add(this.lblSleep);
            this.grpDailyTracking.Controls.Add(this.lblWater);
            this.grpDailyTracking.Controls.Add(this.chkDinner);
            this.grpDailyTracking.Controls.Add(this.chkLunch);
            this.grpDailyTracking.Controls.Add(this.chkBreakfast);
            this.grpDailyTracking.Controls.Add(this.cmbActivity);
            this.grpDailyTracking.Controls.Add(this.txtSleep);
            this.grpDailyTracking.Controls.Add(this.txtWater);
            this.grpDailyTracking.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.grpDailyTracking.Location = new System.Drawing.Point(390, 55);
            this.grpDailyTracking.Name = "grpDailyTracking";
            this.grpDailyTracking.Size = new System.Drawing.Size(380, 200);
            this.grpDailyTracking.TabIndex = 2;
            this.grpDailyTracking.TabStop = false;
            this.grpDailyTracking.Text = "Daily Health Tracking";
            // 
            // txtWater
            // 
            this.txtWater.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtWater.Location = new System.Drawing.Point(180, 30);
            this.txtWater.Name = "txtWater";
            this.txtWater.Size = new System.Drawing.Size(180, 23);
            this.txtWater.TabIndex = 0;
            // 
            // txtSleep
            // 
            this.txtSleep.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtSleep.Location = new System.Drawing.Point(180, 60);
            this.txtSleep.Name = "txtSleep";
            this.txtSleep.Size = new System.Drawing.Size(180, 23);
            this.txtSleep.TabIndex = 1;
            // 
            // cmbActivity
            // 
            this.cmbActivity.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbActivity.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbActivity.FormattingEnabled = true;
            this.cmbActivity.Items.AddRange(new object[] {
            "None",
            "Light",
            "Moderate",
            "Intense"});
            this.cmbActivity.Location = new System.Drawing.Point(180, 90);
            this.cmbActivity.Name = "cmbActivity";
            this.cmbActivity.Size = new System.Drawing.Size(180, 23);
            this.cmbActivity.TabIndex = 2;
            // 
            // chkBreakfast
            // 
            this.chkBreakfast.AutoSize = true;
            this.chkBreakfast.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.chkBreakfast.Location = new System.Drawing.Point(180, 125);
            this.chkBreakfast.Name = "chkBreakfast";
            this.chkBreakfast.Size = new System.Drawing.Size(75, 19);
            this.chkBreakfast.TabIndex = 3;
            this.chkBreakfast.Text = "Breakfast";
            this.chkBreakfast.UseVisualStyleBackColor = true;
            // 
            // chkLunch
            // 
            this.chkLunch.AutoSize = true;
            this.chkLunch.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.chkLunch.Location = new System.Drawing.Point(180, 150);
            this.chkLunch.Name = "chkLunch";
            this.chkLunch.Size = new System.Drawing.Size(59, 19);
            this.chkLunch.TabIndex = 4;
            this.chkLunch.Text = "Lunch";
            this.chkLunch.UseVisualStyleBackColor = true;
            // 
            // chkDinner
            // 
            this.chkDinner.AutoSize = true;
            this.chkDinner.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.chkDinner.Location = new System.Drawing.Point(180, 175);
            this.chkDinner.Name = "chkDinner";
            this.chkDinner.Size = new System.Drawing.Size(62, 19);
            this.chkDinner.TabIndex = 5;
            this.chkDinner.Text = "Dinner";
            this.chkDinner.UseVisualStyleBackColor = true;
            // 
            // lblWater
            // 
            this.lblWater.AutoSize = true;
            this.lblWater.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblWater.Location = new System.Drawing.Point(20, 33);
            this.lblWater.Name = "lblWater";
            this.lblWater.Size = new System.Drawing.Size(135, 15);
            this.lblWater.TabIndex = 6;
            this.lblWater.Text = "Water Intake (glasses):";
            // 
            // lblSleep
            // 
            this.lblSleep.AutoSize = true;
            this.lblSleep.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSleep.Location = new System.Drawing.Point(20, 63);
            this.lblSleep.Name = "lblSleep";
            this.lblSleep.Size = new System.Drawing.Size(120, 15);
            this.lblSleep.TabIndex = 7;
            this.lblSleep.Text = "Sleep Duration (hrs):";
            // 
            // lblActivity
            // 
            this.lblActivity.AutoSize = true;
            this.lblActivity.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblActivity.Location = new System.Drawing.Point(20, 93);
            this.lblActivity.Name = "lblActivity";
            this.lblActivity.Size = new System.Drawing.Size(100, 15);
            this.lblActivity.TabIndex = 8;
            this.lblActivity.Text = "Physical Activity:";
            // 
            // lblMeals
            // 
            this.lblMeals.AutoSize = true;
            this.lblMeals.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblMeals.Location = new System.Drawing.Point(20, 126);
            this.lblMeals.Name = "lblMeals";
            this.lblMeals.Size = new System.Drawing.Size(76, 15);
            this.lblMeals.TabIndex = 9;
            this.lblMeals.Text = "Meals Status:";
            // 
            // grpResults
            // 
            this.grpResults.Controls.Add(this.lblProgress);
            this.grpResults.Controls.Add(this.progressBar);
            this.grpResults.Controls.Add(this.lblHealthFeedback);
            this.grpResults.Controls.Add(this.lblBMIResult);
            this.grpResults.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.grpResults.Location = new System.Drawing.Point(20, 270);
            this.grpResults.Name = "grpResults";
            this.grpResults.Size = new System.Drawing.Size(350, 180);
            this.grpResults.TabIndex = 3;
            this.grpResults.TabStop = false;
            this.grpResults.Text = "Results & Feedback";
            // 
            // lblBMIResult
            // 
            this.lblBMIResult.AutoSize = true;
            this.lblBMIResult.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblBMIResult.ForeColor = System.Drawing.Color.DarkGreen;
            this.lblBMIResult.Location = new System.Drawing.Point(20, 30);
            this.lblBMIResult.Name = "lblBMIResult";
            this.lblBMIResult.Size = new System.Drawing.Size(98, 19);
            this.lblBMIResult.TabIndex = 0;
            this.lblBMIResult.Text = "BMI: Not yet";
            // 
            // lblHealthFeedback
            // 
            this.lblHealthFeedback.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblHealthFeedback.Location = new System.Drawing.Point(20, 60);
            this.lblHealthFeedback.Name = "lblHealthFeedback";
            this.lblHealthFeedback.Size = new System.Drawing.Size(310, 50);
            this.lblHealthFeedback.TabIndex = 1;
            this.lblHealthFeedback.Text = "Health feedback will appear here...";
            // 
            // progressBar
            // 
            this.progressBar.Location = new System.Drawing.Point(20, 140);
            this.progressBar.Name = "progressBar";
            this.progressBar.Size = new System.Drawing.Size(310, 25);
            this.progressBar.TabIndex = 2;
            // 
            // lblProgress
            // 
            this.lblProgress.AutoSize = true;
            this.lblProgress.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblProgress.Location = new System.Drawing.Point(20, 120);
            this.lblProgress.Name = "lblProgress";
            this.lblProgress.Size = new System.Drawing.Size(157, 15);
            this.lblProgress.TabIndex = 3;
            this.lblProgress.Text = "Daily Health Progress: 0%";
            // 
            // btnCalculateBMI
            // 
            this.btnCalculateBMI.BackColor = System.Drawing.Color.LightBlue;
            this.btnCalculateBMI.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnCalculateBMI.Location = new System.Drawing.Point(20, 470);
            this.btnCalculateBMI.Name = "btnCalculateBMI";
            this.btnCalculateBMI.Size = new System.Drawing.Size(150, 40);
            this.btnCalculateBMI.TabIndex = 4;
            this.btnCalculateBMI.Text = "Calculate BMI";
            this.btnCalculateBMI.UseVisualStyleBackColor = false;
            this.btnCalculateBMI.Click += new System.EventHandler(this.btnCalculateBMI_Click);
            // 
            // btnSaveData
            // 
            this.btnSaveData.BackColor = System.Drawing.Color.LightGreen;
            this.btnSaveData.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnSaveData.Location = new System.Drawing.Point(190, 470);
            this.btnSaveData.Name = "btnSaveData";
            this.btnSaveData.Size = new System.Drawing.Size(150, 40);
            this.btnSaveData.TabIndex = 5;
            this.btnSaveData.Text = "Save Daily Data";
            this.btnSaveData.UseVisualStyleBackColor = false;
            this.btnSaveData.Click += new System.EventHandler(this.btnSaveData_Click);
            // 
            // btnClear
            // 
            this.btnClear.BackColor = System.Drawing.Color.LightCoral;
            this.btnClear.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnClear.Location = new System.Drawing.Point(360, 470);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(150, 40);
            this.btnClear.TabIndex = 6;
            this.btnClear.Text = "Clear Form";
            this.btnClear.UseVisualStyleBackColor = false;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // btnShowSummary
            // 
            this.btnShowSummary.BackColor = System.Drawing.Color.LightYellow;
            this.btnShowSummary.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnShowSummary.Location = new System.Drawing.Point(530, 470);
            this.btnShowSummary.Name = "btnShowSummary";
            this.btnShowSummary.Size = new System.Drawing.Size(150, 40);
            this.btnShowSummary.TabIndex = 7;
            this.btnShowSummary.Text = "Show Summary";
            this.btnShowSummary.UseVisualStyleBackColor = false;
            this.btnShowSummary.Click += new System.EventHandler(this.btnShowSummary_Click);
            // 
            // lstSummary
            // 
            this.lstSummary.Font = new System.Drawing.Font("Courier New", 9F);
            this.lstSummary.FormattingEnabled = true;
            this.lstSummary.ItemHeight = 15;
            this.lstSummary.Location = new System.Drawing.Point(390, 270);
            this.lstSummary.Name = "lstSummary";
            this.lstSummary.Size = new System.Drawing.Size(380, 184);
            this.lstSummary.TabIndex = 8;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 530);
            this.Controls.Add(this.lstSummary);
            this.Controls.Add(this.btnShowSummary);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.btnSaveData);
            this.Controls.Add(this.btnCalculateBMI);
            this.Controls.Add(this.grpResults);
            this.Controls.Add(this.grpDailyTracking);
            this.Controls.Add(this.grpUserInfo);
            this.Controls.Add(this.lblTitle);
            this.Name = "Form1";
            this.Text = "Daily Health Program";
            this.grpUserInfo.ResumeLayout(false);
            this.grpUserInfo.PerformLayout();
            this.grpDailyTracking.ResumeLayout(false);
            this.grpDailyTracking.PerformLayout();
            this.grpResults.ResumeLayout(false);
            this.grpResults.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.GroupBox grpUserInfo;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.TextBox txtAge;
        private System.Windows.Forms.TextBox txtHeight;
        private System.Windows.Forms.TextBox txtWeight;
        private System.Windows.Forms.ComboBox cmbGender;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.Label lblAge;
        private System.Windows.Forms.Label lblGender;
        private System.Windows.Forms.Label lblHeight;
        private System.Windows.Forms.Label lblWeight;
        private System.Windows.Forms.GroupBox grpDailyTracking;
        private System.Windows.Forms.TextBox txtWater;
        private System.Windows.Forms.TextBox txtSleep;
        private System.Windows.Forms.ComboBox cmbActivity;
        private System.Windows.Forms.CheckBox chkBreakfast;
        private System.Windows.Forms.CheckBox chkLunch;
        private System.Windows.Forms.CheckBox chkDinner;
        private System.Windows.Forms.Label lblWater;
        private System.Windows.Forms.Label lblSleep;
        private System.Windows.Forms.Label lblActivity;
        private System.Windows.Forms.Label lblMeals;
        private System.Windows.Forms.GroupBox grpResults;
        private System.Windows.Forms.Label lblBMIResult;
        private System.Windows.Forms.Label lblHealthFeedback;
        private System.Windows.Forms.ProgressBar progressBar;
        private System.Windows.Forms.Label lblProgress;
        private System.Windows.Forms.Button btnCalculateBMI;
        private System.Windows.Forms.Button btnSaveData;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnShowSummary;
        private System.Windows.Forms.ListBox lstSummary;
    }
}
