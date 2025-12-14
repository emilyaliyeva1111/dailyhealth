namespace dailyhealth
{
    public partial class Form1 : Form
    {
        // ========================================
        // SECTION 1: IN-MEMORY DATA STORAGE
        // ========================================
        // These variables store all data temporarily in memory (no database used)
        
        // User information variables
        private string userName = "";
        private int userAge = 0;
        private string userGender = "";
        private double userHeight = 0.0; // in cm
        private double userWeight = 0.0; // in kg
        
        // Daily tracking variables
        private int waterGlasses = 0;
        private double sleepHours = 0.0;
        private string activityLevel = "";
        private bool hadBreakfast = false;
        private bool hadLunch = false;
        private bool hadDinner = false;
        
        // Calculated results
        private double bmiValue = 0.0;
        private string bmiCategory = "";
        
        // List to store multiple daily records (optional - for tracking history)
        private List<string> dailyRecords = new List<string>();

        // ========================================
        // SECTION 2: FORM INITIALIZATION
        // ========================================
        public Form1()
        {
            InitializeComponent();
            // Set default values for combo boxes
            cmbGender.SelectedIndex = 0; // Default to "Male"
            cmbActivity.SelectedIndex = 0; // Default to "None"
        }

        // ========================================
        // SECTION 3: CALCULATE BMI BUTTON
        // ========================================
        // Purpose: Calculate Body Mass Index and provide health feedback
        private void btnCalculateBMI_Click(object sender, EventArgs e)
        {
            try
            {
                // Validate and read height and weight from textboxes
                if (string.IsNullOrWhiteSpace(txtHeight.Text) || string.IsNullOrWhiteSpace(txtWeight.Text))
                {
                    MessageBox.Show("Please enter both height and weight!", "Input Required", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                userHeight = double.Parse(txtHeight.Text);
                userWeight = double.Parse(txtWeight.Text);

                // Validate positive values
                if (userHeight <= 0 || userWeight <= 0)
                {
                    MessageBox.Show("Height and weight must be positive values!", "Invalid Input", 
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // BMI Formula: weight (kg) / (height (m) * height (m))
                double heightInMeters = userHeight / 100.0;
                bmiValue = userWeight / (heightInMeters * heightInMeters);

                // Determine BMI category
                if (bmiValue < 18.5)
                {
                    bmiCategory = "Underweight";
                    lblBMIResult.ForeColor = System.Drawing.Color.Orange;
                }
                else if (bmiValue >= 18.5 && bmiValue < 25)
                {
                    bmiCategory = "Normal weight";
                    lblBMIResult.ForeColor = System.Drawing.Color.Green;
                }
                else if (bmiValue >= 25 && bmiValue < 30)
                {
                    bmiCategory = "Overweight";
                    lblBMIResult.ForeColor = System.Drawing.Color.Orange;
                }
                else
                {
                    bmiCategory = "Obese";
                    lblBMIResult.ForeColor = System.Drawing.Color.Red;
                }

                // Display BMI result
                lblBMIResult.Text = $"BMI: {bmiValue:F2} ({bmiCategory})";

                // Generate health feedback based on BMI and daily inputs
                GenerateHealthFeedback();
            }
            catch (FormatException)
            {
                MessageBox.Show("Please enter valid numeric values for height and weight!", 
                    "Invalid Format", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ========================================
        // SECTION 4: GENERATE HEALTH FEEDBACK
        // ========================================
        // Purpose: Provide personalized health advice based on all inputs
        private void GenerateHealthFeedback()
        {
            string feedback = "";

            // BMI-based feedback
            if (bmiCategory == "Underweight")
                feedback += "Consider consulting a nutritionist. ";
            else if (bmiCategory == "Normal weight")
                feedback += "Your BMI is healthy! ";
            else if (bmiCategory == "Overweight")
                feedback += "Try to increase physical activity. ";
            else if (bmiCategory == "Obese")
                feedback += "Consider consulting a healthcare provider. ";

            // Water intake feedback
            if (!string.IsNullOrWhiteSpace(txtWater.Text))
            {
                waterGlasses = int.Parse(txtWater.Text);
                if (waterGlasses < 8)
                    feedback += "Drink more water (8 glasses recommended). ";
                else
                    feedback += "Great water intake! ";
            }

            // Sleep feedback
            if (!string.IsNullOrWhiteSpace(txtSleep.Text))
            {
                sleepHours = double.Parse(txtSleep.Text);
                if (sleepHours < 7)
                    feedback += "Try to get 7-9 hours of sleep. ";
                else if (sleepHours > 9)
                    feedback += "Too much sleep may indicate health issues. ";
                else
                    feedback += "Good sleep duration! ";
            }

            // Activity feedback
            if (cmbActivity.SelectedIndex == 0) // None
                feedback += "Add some physical activity to your routine. ";

            // Display feedback
            lblHealthFeedback.Text = feedback;

            // Update progress bar
            UpdateProgressBar();
        }

        // ========================================
        // SECTION 5: UPDATE PROGRESS BAR
        // ========================================
        // Purpose: Calculate overall health score and display progress
        private void UpdateProgressBar()
        {
            int score = 0;

            // Calculate score based on different factors (max 100)
            
            // BMI score (25 points)
            if (bmiCategory == "Normal weight")
                score += 25;
            else if (bmiCategory == "Underweight" || bmiCategory == "Overweight")
                score += 15;
            else
                score += 5;

            // Water intake score (25 points)
            if (!string.IsNullOrWhiteSpace(txtWater.Text))
            {
                waterGlasses = int.Parse(txtWater.Text);
                if (waterGlasses >= 8)
                    score += 25;
                else if (waterGlasses >= 5)
                    score += 15;
                else
                    score += 5;
            }

            // Sleep score (25 points)
            if (!string.IsNullOrWhiteSpace(txtSleep.Text))
            {
                sleepHours = double.Parse(txtSleep.Text);
                if (sleepHours >= 7 && sleepHours <= 9)
                    score += 25;
                else if (sleepHours >= 6 && sleepHours <= 10)
                    score += 15;
                else
                    score += 5;
            }

            // Activity score (15 points)
            if (cmbActivity.SelectedIndex == 3) // Intense
                score += 15;
            else if (cmbActivity.SelectedIndex == 2) // Moderate
                score += 10;
            else if (cmbActivity.SelectedIndex == 1) // Light
                score += 5;

            // Meals score (10 points)
            int mealsCount = 0;
            if (chkBreakfast.Checked) mealsCount++;
            if (chkLunch.Checked) mealsCount++;
            if (chkDinner.Checked) mealsCount++;
            
            if (mealsCount == 3)
                score += 10;
            else if (mealsCount == 2)
                score += 7;
            else if (mealsCount == 1)
                score += 3;

            // Update progress bar and label
            progressBar.Value = score;
            lblProgress.Text = $"Daily Health Progress: {score}%";

            // Change color based on score
            if (score >= 80)
                progressBar.ForeColor = System.Drawing.Color.Green;
            else if (score >= 50)
                progressBar.ForeColor = System.Drawing.Color.Orange;
            else
                progressBar.ForeColor = System.Drawing.Color.Red;
        }

        // ========================================
        // SECTION 6: SAVE DAILY DATA BUTTON
        // ========================================
        // Purpose: Store current day's data in memory (in a list)
        private void btnSaveData_Click(object sender, EventArgs e)
        {
            try
            {
                // Read all user information
                userName = txtName.Text;
                
                if (!string.IsNullOrWhiteSpace(txtAge.Text))
                    userAge = int.Parse(txtAge.Text);
                
                userGender = cmbGender.SelectedItem?.ToString() ?? "";
                
                if (!string.IsNullOrWhiteSpace(txtHeight.Text))
                    userHeight = double.Parse(txtHeight.Text);
                
                if (!string.IsNullOrWhiteSpace(txtWeight.Text))
                    userWeight = double.Parse(txtWeight.Text);

                // Read daily tracking data
                if (!string.IsNullOrWhiteSpace(txtWater.Text))
                    waterGlasses = int.Parse(txtWater.Text);
                
                if (!string.IsNullOrWhiteSpace(txtSleep.Text))
                    sleepHours = double.Parse(txtSleep.Text);
                
                activityLevel = cmbActivity.SelectedItem?.ToString() ?? "None";
                hadBreakfast = chkBreakfast.Checked;
                hadLunch = chkLunch.Checked;
                hadDinner = chkDinner.Checked;

                // Create a summary string for this entry
                string timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                string record = $"[{timestamp}] {userName}, Age: {userAge}, BMI: {bmiValue:F2}, " +
                                $"Water: {waterGlasses} glasses, Sleep: {sleepHours} hrs, " +
                                $"Activity: {activityLevel}, Meals: B:{hadBreakfast} L:{hadLunch} D:{hadDinner}";

                // Add to list (stored in memory)
                dailyRecords.Add(record);

                MessageBox.Show($"Data saved successfully!\nTotal records: {dailyRecords.Count}", 
                    "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (FormatException)
            {
                MessageBox.Show("Please ensure all numeric fields contain valid numbers!", 
                    "Invalid Format", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving data: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ========================================
        // SECTION 7: CLEAR FORM BUTTON
        // ========================================
        // Purpose: Reset all input fields and results
        private void btnClear_Click(object sender, EventArgs e)
        {
            // Clear all textboxes
            txtName.Clear();
            txtAge.Clear();
            txtHeight.Clear();
            txtWeight.Clear();
            txtWater.Clear();
            txtSleep.Clear();

            // Reset combo boxes to default
            cmbGender.SelectedIndex = 0;
            cmbActivity.SelectedIndex = 0;

            // Uncheck all checkboxes
            chkBreakfast.Checked = false;
            chkLunch.Checked = false;
            chkDinner.Checked = false;

            // Reset result labels
            lblBMIResult.Text = "BMI: Not yet";
            lblBMIResult.ForeColor = System.Drawing.Color.DarkGreen;
            lblHealthFeedback.Text = "Health feedback will appear here...";
            lblProgress.Text = "Daily Health Progress: 0%";
            progressBar.Value = 0;

            // Clear summary list
            lstSummary.Items.Clear();

            // Reset memory variables
            userName = "";
            userAge = 0;
            userGender = "";
            userHeight = 0.0;
            userWeight = 0.0;
            waterGlasses = 0;
            sleepHours = 0.0;
            activityLevel = "";
            hadBreakfast = false;
            hadLunch = false;
            hadDinner = false;
            bmiValue = 0.0;
            bmiCategory = "";

            MessageBox.Show("Form cleared successfully!", "Cleared", 
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // ========================================
        // SECTION 8: SHOW SUMMARY BUTTON
        // ========================================
        // Purpose: Display today's health summary and all saved records
        private void btnShowSummary_Click(object sender, EventArgs e)
        {
            lstSummary.Items.Clear();

            // Add header
            lstSummary.Items.Add("========== HEALTH SUMMARY ==========");
            lstSummary.Items.Add("");

            // Display current user information
            lstSummary.Items.Add("--- Current User Info ---");
            lstSummary.Items.Add($"Name: {(string.IsNullOrWhiteSpace(txtName.Text) ? "Not entered" : txtName.Text)}");
            lstSummary.Items.Add($"Age: {(string.IsNullOrWhiteSpace(txtAge.Text) ? "Not entered" : txtAge.Text)}");
            lstSummary.Items.Add($"Gender: {(cmbGender.SelectedItem == null ? "Not selected" : cmbGender.SelectedItem.ToString())}");
            lstSummary.Items.Add($"Height: {(string.IsNullOrWhiteSpace(txtHeight.Text) ? "Not entered" : txtHeight.Text + " cm")}");
            lstSummary.Items.Add($"Weight: {(string.IsNullOrWhiteSpace(txtWeight.Text) ? "Not entered" : txtWeight.Text + " kg")}");
            lstSummary.Items.Add("");

            // Display today's tracking
            lstSummary.Items.Add("--- Today's Tracking ---");
            lstSummary.Items.Add($"Water: {(string.IsNullOrWhiteSpace(txtWater.Text) ? "0" : txtWater.Text)} glasses");
            lstSummary.Items.Add($"Sleep: {(string.IsNullOrWhiteSpace(txtSleep.Text) ? "0" : txtSleep.Text)} hours");
            lstSummary.Items.Add($"Activity: {(cmbActivity.SelectedItem == null ? "None" : cmbActivity.SelectedItem.ToString())}");
            
            string meals = "";
            if (chkBreakfast.Checked) meals += "Breakfast ";
            if (chkLunch.Checked) meals += "Lunch ";
            if (chkDinner.Checked) meals += "Dinner";
            lstSummary.Items.Add($"Meals: {(string.IsNullOrWhiteSpace(meals) ? "None" : meals)}");
            lstSummary.Items.Add("");

            // Display BMI result
            lstSummary.Items.Add("--- Health Metrics ---");
            lstSummary.Items.Add(lblBMIResult.Text);
            lstSummary.Items.Add($"Health Score: {progressBar.Value}%");
            lstSummary.Items.Add("");

            // Display all saved records
            if (dailyRecords.Count > 0)
            {
                lstSummary.Items.Add("--- Saved Records ---");
                foreach (string record in dailyRecords)
                {
                    lstSummary.Items.Add(record);
                }
            }
            else
            {
                lstSummary.Items.Add("--- No Saved Records Yet ---");
                lstSummary.Items.Add("Click 'Save Daily Data' to store records.");
            }

            lstSummary.Items.Add("");
            lstSummary.Items.Add("====================================");
        }
    }
}
