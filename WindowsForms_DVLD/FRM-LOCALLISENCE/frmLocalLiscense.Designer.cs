namespace WindowsForms_DVLD.FRM_LOCALLISENCE
{
    partial class frmLocalLiscense
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code
        private void InitializeComponent()
        {
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.pnlHeaderIcon = new System.Windows.Forms.Panel();
            this.picHeaderIcon = new System.Windows.Forms.PictureBox();
            this.lblPageTitle = new System.Windows.Forms.Label();
            this.lblPageDescription = new System.Windows.Forms.Label();
            this.lblStepNumber = new System.Windows.Forms.Label();
            this.lblStepDescription = new System.Windows.Forms.Label();
            this.pnlHeaderAccent = new System.Windows.Forms.Panel();
            this.pnlBody = new System.Windows.Forms.Panel();
            this.TabControl1 = new System.Windows.Forms.TabControl();
            this.PersonalInfoTabPage1 = new System.Windows.Forms.TabPage();
            this.ctrlPersonDetailsWithFilter1 = new WindowsForms_DVLD.UserControls.ctrlPersonDetailsWithFilter();
            this.ApplcationInfoTabPage2 = new System.Windows.Forms.TabPage();
            this.pnlApplicationCard = new System.Windows.Forms.Panel();
            this.pnlApplicationCardHeader = new System.Windows.Forms.Panel();
            this.lblApplicationSectionTitle = new System.Windows.Forms.Label();
            this.lblApplicationSectionSubtitle = new System.Windows.Forms.Label();
            this.pnlApplicationCardAccent = new System.Windows.Forms.Panel();
            this.lblApplicationID = new System.Windows.Forms.Label();
            this.lblValueApplcationID = new System.Windows.Forms.Label();
            this.lblApplicationDate = new System.Windows.Forms.Label();
            this.lblVlaueDateApplication = new System.Windows.Forms.Label();
            this.lblLicenseClasses = new System.Windows.Forms.Label();
            this.cmbLicenseClasses = new System.Windows.Forms.ComboBox();
            this.lblApplcationFees = new System.Windows.Forms.Label();
            this.lblApplicationFeesValue = new System.Windows.Forms.Label();
            this.lblCreatedBy = new System.Windows.Forms.Label();
            this.lblCreatedByValue = new System.Windows.Forms.Label();
            this.pnlAppLine1 = new System.Windows.Forms.Panel();
            this.pnlAppLine2 = new System.Windows.Forms.Panel();
            this.pnlAppLine3 = new System.Windows.Forms.Panel();
            this.pnlAppLine4 = new System.Windows.Forms.Panel();
            this.pnlFooter = new System.Windows.Forms.Panel();
            this.lblFooterHint = new System.Windows.Forms.Label();
            this.btnClose = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.pnlFooterLine = new System.Windows.Forms.Panel();
            this.pnlHeader.SuspendLayout();
            this.pnlHeaderIcon.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picHeaderIcon)).BeginInit();
            this.pnlBody.SuspendLayout();
            this.TabControl1.SuspendLayout();
            this.PersonalInfoTabPage1.SuspendLayout();
            this.ApplcationInfoTabPage2.SuspendLayout();
            this.pnlApplicationCard.SuspendLayout();
            this.pnlApplicationCardHeader.SuspendLayout();
            this.pnlFooter.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.White;
            this.pnlHeader.Controls.Add(this.pnlHeaderIcon);
            this.pnlHeader.Controls.Add(this.lblPageTitle);
            this.pnlHeader.Controls.Add(this.lblPageDescription);
            this.pnlHeader.Controls.Add(this.lblStepNumber);
            this.pnlHeader.Controls.Add(this.lblStepDescription);
            this.pnlHeader.Controls.Add(this.pnlHeaderAccent);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1100, 98);
            this.pnlHeader.TabIndex = 0;
            // 
            // pnlHeaderIcon
            // 
            this.pnlHeaderIcon.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(244)))), ((int)(((byte)(242)))));
            this.pnlHeaderIcon.Controls.Add(this.picHeaderIcon);
            this.pnlHeaderIcon.Location = new System.Drawing.Point(28, 18);
            this.pnlHeaderIcon.Name = "pnlHeaderIcon";
            this.pnlHeaderIcon.Size = new System.Drawing.Size(60, 60);
            this.pnlHeaderIcon.TabIndex = 0;
            // 
            // picHeaderIcon
            // 
            this.picHeaderIcon.Image = global::WindowsForms_DVLD.Properties.Resources.Menu_Applications;
            this.picHeaderIcon.Location = new System.Drawing.Point(12, 12);
            this.picHeaderIcon.Name = "picHeaderIcon";
            this.picHeaderIcon.Size = new System.Drawing.Size(36, 36);
            this.picHeaderIcon.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picHeaderIcon.TabIndex = 0;
            this.picHeaderIcon.TabStop = false;
            // 
            // lblPageTitle
            // 
            this.lblPageTitle.AutoSize = true;
            this.lblPageTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 19F, System.Drawing.FontStyle.Bold);
            this.lblPageTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(50)))), ((int)(((byte)(69)))));
            this.lblPageTitle.Location = new System.Drawing.Point(106, 15);
            this.lblPageTitle.Name = "lblPageTitle";
            this.lblPageTitle.Size = new System.Drawing.Size(573, 45);
            this.lblPageTitle.TabIndex = 1;
            this.lblPageTitle.Text = "New Local Driving License Application";
            // 
            // lblPageDescription
            // 
            this.lblPageDescription.AutoSize = true;
            this.lblPageDescription.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblPageDescription.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(102)))), ((int)(((byte)(124)))), ((int)(((byte)(136)))));
            this.lblPageDescription.Location = new System.Drawing.Point(109, 65);
            this.lblPageDescription.Name = "lblPageDescription";
            this.lblPageDescription.Size = new System.Drawing.Size(312, 20);
            this.lblPageDescription.TabIndex = 2;
            this.lblPageDescription.Text = "LOCAL DRIVING LICENSE   /   New application";
            // 
            // lblStepNumber
            // 
            this.lblStepNumber.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblStepNumber.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.lblStepNumber.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(143)))), ((int)(((byte)(137)))));
            this.lblStepNumber.Location = new System.Drawing.Point(922, 27);
            this.lblStepNumber.Name = "lblStepNumber";
            this.lblStepNumber.Size = new System.Drawing.Size(153, 24);
            this.lblStepNumber.TabIndex = 3;
            this.lblStepNumber.Text = "STEP 01 / 02";
            this.lblStepNumber.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblStepDescription
            // 
            this.lblStepDescription.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblStepDescription.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblStepDescription.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(102)))), ((int)(((byte)(124)))), ((int)(((byte)(136)))));
            this.lblStepDescription.Location = new System.Drawing.Point(922, 53);
            this.lblStepDescription.Name = "lblStepDescription";
            this.lblStepDescription.Size = new System.Drawing.Size(153, 20);
            this.lblStepDescription.TabIndex = 4;
            this.lblStepDescription.Text = "Applicant details";
            this.lblStepDescription.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // pnlHeaderAccent
            // 
            this.pnlHeaderAccent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(143)))), ((int)(((byte)(137)))));
            this.pnlHeaderAccent.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlHeaderAccent.Location = new System.Drawing.Point(0, 95);
            this.pnlHeaderAccent.Name = "pnlHeaderAccent";
            this.pnlHeaderAccent.Size = new System.Drawing.Size(1100, 3);
            this.pnlHeaderAccent.TabIndex = 5;
            // 
            // pnlBody
            // 
            this.pnlBody.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(248)))), ((int)(((byte)(250)))));
            this.pnlBody.Controls.Add(this.TabControl1);
            this.pnlBody.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlBody.Location = new System.Drawing.Point(0, 98);
            this.pnlBody.Name = "pnlBody";
            this.pnlBody.Padding = new System.Windows.Forms.Padding(22, 12, 22, 12);
            this.pnlBody.Size = new System.Drawing.Size(1100, 610);
            this.pnlBody.TabIndex = 1;
            // 
            // TabControl1
            // 
            this.TabControl1.Controls.Add(this.PersonalInfoTabPage1);
            this.TabControl1.Controls.Add(this.ApplcationInfoTabPage2);
            this.TabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.TabControl1.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.TabControl1.Location = new System.Drawing.Point(22, 12);
            this.TabControl1.Name = "TabControl1";
            this.TabControl1.SelectedIndex = 0;
            this.TabControl1.Size = new System.Drawing.Size(1056, 586);
            this.TabControl1.TabIndex = 0;
            this.TabControl1.Selecting += new System.Windows.Forms.TabControlCancelEventHandler(this.TabControl1_Selecting);
            // 
            // PersonalInfoTabPage1
            // 
            this.PersonalInfoTabPage1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(248)))), ((int)(((byte)(250)))));
            this.PersonalInfoTabPage1.Controls.Add(this.ctrlPersonDetailsWithFilter1);
            this.PersonalInfoTabPage1.Location = new System.Drawing.Point(4, 32);
            this.PersonalInfoTabPage1.Name = "PersonalInfoTabPage1";
            this.PersonalInfoTabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.PersonalInfoTabPage1.Size = new System.Drawing.Size(1048, 550);
            this.PersonalInfoTabPage1.TabIndex = 0;
            this.PersonalInfoTabPage1.Text = "  Personal Info  ";
            // 
            // ctrlPersonDetailsWithFilter1
            // 
            this.ctrlPersonDetailsWithFilter1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(248)))), ((int)(((byte)(250)))));
            this.ctrlPersonDetailsWithFilter1.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.ctrlPersonDetailsWithFilter1.Location = new System.Drawing.Point(62, 26);
            this.ctrlPersonDetailsWithFilter1.Name = "ctrlPersonDetailsWithFilter1";
            this.ctrlPersonDetailsWithFilter1.Size = new System.Drawing.Size(924, 492);
            this.ctrlPersonDetailsWithFilter1.TabIndex = 0;
            // 
            // ApplcationInfoTabPage2
            // 
            this.ApplcationInfoTabPage2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(248)))), ((int)(((byte)(250)))));
            this.ApplcationInfoTabPage2.Controls.Add(this.pnlApplicationCard);
            this.ApplcationInfoTabPage2.Location = new System.Drawing.Point(4, 32);
            this.ApplcationInfoTabPage2.Name = "ApplcationInfoTabPage2";
            this.ApplcationInfoTabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.ApplcationInfoTabPage2.Size = new System.Drawing.Size(1048, 550);
            this.ApplcationInfoTabPage2.TabIndex = 1;
            this.ApplcationInfoTabPage2.Text = "  Application Info  ";
            // 
            // pnlApplicationCard
            // 
            this.pnlApplicationCard.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.pnlApplicationCard.BackColor = System.Drawing.Color.White;
            this.pnlApplicationCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlApplicationCard.Controls.Add(this.pnlApplicationCardHeader);
            this.pnlApplicationCard.Controls.Add(this.lblApplicationID);
            this.pnlApplicationCard.Controls.Add(this.lblValueApplcationID);
            this.pnlApplicationCard.Controls.Add(this.lblApplicationDate);
            this.pnlApplicationCard.Controls.Add(this.lblVlaueDateApplication);
            this.pnlApplicationCard.Controls.Add(this.lblLicenseClasses);
            this.pnlApplicationCard.Controls.Add(this.cmbLicenseClasses);
            this.pnlApplicationCard.Controls.Add(this.lblApplcationFees);
            this.pnlApplicationCard.Controls.Add(this.lblApplicationFeesValue);
            this.pnlApplicationCard.Controls.Add(this.lblCreatedBy);
            this.pnlApplicationCard.Controls.Add(this.lblCreatedByValue);
            this.pnlApplicationCard.Controls.Add(this.pnlAppLine1);
            this.pnlApplicationCard.Controls.Add(this.pnlAppLine2);
            this.pnlApplicationCard.Controls.Add(this.pnlAppLine3);
            this.pnlApplicationCard.Controls.Add(this.pnlAppLine4);
            this.pnlApplicationCard.Location = new System.Drawing.Point(52, 34);
            this.pnlApplicationCard.Name = "pnlApplicationCard";
            this.pnlApplicationCard.Size = new System.Drawing.Size(944, 475);
            this.pnlApplicationCard.TabIndex = 0;
            // 
            // pnlApplicationCardHeader
            // 
            this.pnlApplicationCardHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(50)))), ((int)(((byte)(69)))));
            this.pnlApplicationCardHeader.Controls.Add(this.lblApplicationSectionTitle);
            this.pnlApplicationCardHeader.Controls.Add(this.lblApplicationSectionSubtitle);
            this.pnlApplicationCardHeader.Controls.Add(this.pnlApplicationCardAccent);
            this.pnlApplicationCardHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlApplicationCardHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlApplicationCardHeader.Name = "pnlApplicationCardHeader";
            this.pnlApplicationCardHeader.Size = new System.Drawing.Size(942, 84);
            this.pnlApplicationCardHeader.TabIndex = 0;
            // 
            // lblApplicationSectionTitle
            // 
            this.lblApplicationSectionTitle.AutoSize = true;
            this.lblApplicationSectionTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 15F, System.Drawing.FontStyle.Bold);
            this.lblApplicationSectionTitle.ForeColor = System.Drawing.Color.White;
            this.lblApplicationSectionTitle.Location = new System.Drawing.Point(28, 13);
            this.lblApplicationSectionTitle.Name = "lblApplicationSectionTitle";
            this.lblApplicationSectionTitle.Size = new System.Drawing.Size(232, 35);
            this.lblApplicationSectionTitle.TabIndex = 0;
            this.lblApplicationSectionTitle.Text = "Application Details";
            // 
            // lblApplicationSectionSubtitle
            // 
            this.lblApplicationSectionSubtitle.AutoSize = true;
            this.lblApplicationSectionSubtitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblApplicationSectionSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(194)))), ((int)(((byte)(215)))), ((int)(((byte)(224)))));
            this.lblApplicationSectionSubtitle.Location = new System.Drawing.Point(30, 52);
            this.lblApplicationSectionSubtitle.Name = "lblApplicationSectionSubtitle";
            this.lblApplicationSectionSubtitle.Size = new System.Drawing.Size(341, 20);
            this.lblApplicationSectionSubtitle.TabIndex = 1;
            this.lblApplicationSectionSubtitle.Text = "License selection and new application information";
            // 
            // pnlApplicationCardAccent
            // 
            this.pnlApplicationCardAccent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(143)))), ((int)(((byte)(137)))));
            this.pnlApplicationCardAccent.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlApplicationCardAccent.Location = new System.Drawing.Point(0, 81);
            this.pnlApplicationCardAccent.Name = "pnlApplicationCardAccent";
            this.pnlApplicationCardAccent.Size = new System.Drawing.Size(942, 3);
            this.pnlApplicationCardAccent.TabIndex = 2;
            // 
            // lblApplicationID
            // 
            this.lblApplicationID.AutoSize = true;
            this.lblApplicationID.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.lblApplicationID.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(101)))), ((int)(((byte)(115)))));
            this.lblApplicationID.Location = new System.Drawing.Point(49, 110);
            this.lblApplicationID.Name = "lblApplicationID";
            this.lblApplicationID.Size = new System.Drawing.Size(146, 23);
            this.lblApplicationID.TabIndex = 1;
            this.lblApplicationID.Text = "D.L Application ID";
            // 
            // lblValueApplcationID
            // 
            this.lblValueApplcationID.AutoSize = true;
            this.lblValueApplcationID.Font = new System.Drawing.Font("Segoe UI Semibold", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblValueApplcationID.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(143)))), ((int)(((byte)(137)))));
            this.lblValueApplcationID.Location = new System.Drawing.Point(290, 110);
            this.lblValueApplcationID.Name = "lblValueApplcationID";
            this.lblValueApplcationID.Size = new System.Drawing.Size(36, 25);
            this.lblValueApplcationID.TabIndex = 2;
            this.lblValueApplcationID.Text = "???";
            // 
            // lblApplicationDate
            // 
            this.lblApplicationDate.AutoSize = true;
            this.lblApplicationDate.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.lblApplicationDate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(101)))), ((int)(((byte)(115)))));
            this.lblApplicationDate.Location = new System.Drawing.Point(49, 178);
            this.lblApplicationDate.Name = "lblApplicationDate";
            this.lblApplicationDate.Size = new System.Drawing.Size(137, 23);
            this.lblApplicationDate.TabIndex = 3;
            this.lblApplicationDate.Text = "Application Date";
            // 
            // lblVlaueDateApplication
            // 
            this.lblVlaueDateApplication.AutoSize = true;
            this.lblVlaueDateApplication.Font = new System.Drawing.Font("Segoe UI Semibold", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblVlaueDateApplication.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(50)))), ((int)(((byte)(69)))));
            this.lblVlaueDateApplication.Location = new System.Drawing.Point(290, 177);
            this.lblVlaueDateApplication.Name = "lblVlaueDateApplication";
            this.lblVlaueDateApplication.Size = new System.Drawing.Size(30, 25);
            this.lblVlaueDateApplication.TabIndex = 4;
            this.lblVlaueDateApplication.Text = "—";
            // 
            // lblLicenseClasses
            // 
            this.lblLicenseClasses.AutoSize = true;
            this.lblLicenseClasses.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.lblLicenseClasses.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(101)))), ((int)(((byte)(115)))));
            this.lblLicenseClasses.Location = new System.Drawing.Point(49, 242);
            this.lblLicenseClasses.Name = "lblLicenseClasses";
            this.lblLicenseClasses.Size = new System.Drawing.Size(108, 23);
            this.lblLicenseClasses.TabIndex = 5;
            this.lblLicenseClasses.Text = "License Class";
            // 
            // cmbLicenseClasses
            // 
            this.cmbLicenseClasses.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbLicenseClasses.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbLicenseClasses.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(50)))), ((int)(((byte)(69)))));
            this.cmbLicenseClasses.FormattingEnabled = true;
            this.cmbLicenseClasses.Location = new System.Drawing.Point(292, 240);
            this.cmbLicenseClasses.Name = "cmbLicenseClasses";
            this.cmbLicenseClasses.Size = new System.Drawing.Size(405, 31);
            this.cmbLicenseClasses.TabIndex = 1;
            // 
            // lblApplcationFees
            // 
            this.lblApplcationFees.AutoSize = true;
            this.lblApplcationFees.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.lblApplcationFees.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(101)))), ((int)(((byte)(115)))));
            this.lblApplcationFees.Location = new System.Drawing.Point(49, 313);
            this.lblApplcationFees.Name = "lblApplcationFees";
            this.lblApplcationFees.Size = new System.Drawing.Size(135, 23);
            this.lblApplcationFees.TabIndex = 6;
            this.lblApplcationFees.Text = "Application Fees";
            // 
            // lblApplicationFeesValue
            // 
            this.lblApplicationFeesValue.AutoSize = true;
            this.lblApplicationFeesValue.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.lblApplicationFeesValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(143)))), ((int)(((byte)(137)))));
            this.lblApplicationFeesValue.Location = new System.Drawing.Point(290, 312);
            this.lblApplicationFeesValue.Name = "lblApplicationFeesValue";
            this.lblApplicationFeesValue.Size = new System.Drawing.Size(31, 25);
            this.lblApplicationFeesValue.TabIndex = 7;
            this.lblApplicationFeesValue.Text = "—";
            // 
            // lblCreatedBy
            // 
            this.lblCreatedBy.AutoSize = true;
            this.lblCreatedBy.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.lblCreatedBy.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(101)))), ((int)(((byte)(115)))));
            this.lblCreatedBy.Location = new System.Drawing.Point(49, 379);
            this.lblCreatedBy.Name = "lblCreatedBy";
            this.lblCreatedBy.Size = new System.Drawing.Size(94, 23);
            this.lblCreatedBy.TabIndex = 8;
            this.lblCreatedBy.Text = "Created By";
            // 
            // lblCreatedByValue
            // 
            this.lblCreatedByValue.AutoSize = true;
            this.lblCreatedByValue.Font = new System.Drawing.Font("Segoe UI Semibold", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblCreatedByValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(50)))), ((int)(((byte)(69)))));
            this.lblCreatedByValue.Location = new System.Drawing.Point(290, 378);
            this.lblCreatedByValue.Name = "lblCreatedByValue";
            this.lblCreatedByValue.Size = new System.Drawing.Size(36, 25);
            this.lblCreatedByValue.TabIndex = 9;
            this.lblCreatedByValue.Text = "???";
            // 
            // pnlAppLine1
            // 
            this.pnlAppLine1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(236)))), ((int)(((byte)(240)))));
            this.pnlAppLine1.Location = new System.Drawing.Point(49, 154);
            this.pnlAppLine1.Name = "pnlAppLine1";
            this.pnlAppLine1.Size = new System.Drawing.Size(845, 1);
            this.pnlAppLine1.TabIndex = 10;
            // 
            // pnlAppLine2
            // 
            this.pnlAppLine2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(236)))), ((int)(((byte)(240)))));
            this.pnlAppLine2.Location = new System.Drawing.Point(49, 223);
            this.pnlAppLine2.Name = "pnlAppLine2";
            this.pnlAppLine2.Size = new System.Drawing.Size(845, 1);
            this.pnlAppLine2.TabIndex = 11;
            // 
            // pnlAppLine3
            // 
            this.pnlAppLine3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(236)))), ((int)(((byte)(240)))));
            this.pnlAppLine3.Location = new System.Drawing.Point(49, 291);
            this.pnlAppLine3.Name = "pnlAppLine3";
            this.pnlAppLine3.Size = new System.Drawing.Size(845, 1);
            this.pnlAppLine3.TabIndex = 12;
            // 
            // pnlAppLine4
            // 
            this.pnlAppLine4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(236)))), ((int)(((byte)(240)))));
            this.pnlAppLine4.Location = new System.Drawing.Point(49, 356);
            this.pnlAppLine4.Name = "pnlAppLine4";
            this.pnlAppLine4.Size = new System.Drawing.Size(845, 1);
            this.pnlAppLine4.TabIndex = 13;
            // 
            // pnlFooter
            // 
            this.pnlFooter.BackColor = System.Drawing.Color.White;
            this.pnlFooter.Controls.Add(this.lblFooterHint);
            this.pnlFooter.Controls.Add(this.btnClose);
            this.pnlFooter.Controls.Add(this.btnSave);
            this.pnlFooter.Controls.Add(this.pnlFooterLine);
            this.pnlFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlFooter.Location = new System.Drawing.Point(0, 708);
            this.pnlFooter.Name = "pnlFooter";
            this.pnlFooter.Size = new System.Drawing.Size(1100, 72);
            this.pnlFooter.TabIndex = 2;
            // 
            // lblFooterHint
            // 
            this.lblFooterHint.AutoSize = true;
            this.lblFooterHint.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblFooterHint.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(102)))), ((int)(((byte)(124)))), ((int)(((byte)(136)))));
            this.lblFooterHint.Location = new System.Drawing.Point(30, 27);
            this.lblFooterHint.Name = "lblFooterHint";
            this.lblFooterHint.Size = new System.Drawing.Size(411, 20);
            this.lblFooterHint.TabIndex = 0;
            this.lblFooterHint.Text = "STEP 1 OF 2    /    Select a person, then open Application Info";
            // 
            // btnClose
            // 
            this.btnClose.BackColor = System.Drawing.Color.White;
            this.btnClose.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnClose.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(229)))), ((int)(((byte)(232)))));
            this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(248)))), ((int)(((byte)(250)))));
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnClose.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(50)))), ((int)(((byte)(69)))));
            this.btnClose.Location = new System.Drawing.Point(814, 16);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(122, 40);
            this.btnClose.TabIndex = 1;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = false;
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(14)))), ((int)(((byte)(143)))), ((int)(((byte)(137)))));
            this.btnSave.FlatAppearance.BorderSize = 0;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Location = new System.Drawing.Point(950, 16);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(122, 40);
            this.btnSave.TabIndex = 2;
            this.btnSave.Text = "Save";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // pnlFooterLine
            // 
            this.pnlFooterLine.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(229)))), ((int)(((byte)(232)))));
            this.pnlFooterLine.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlFooterLine.Location = new System.Drawing.Point(0, 0);
            this.pnlFooterLine.Name = "pnlFooterLine";
            this.pnlFooterLine.Size = new System.Drawing.Size(1100, 1);
            this.pnlFooterLine.TabIndex = 3;
            // 
            // frmLocalLiscense
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(248)))), ((int)(((byte)(250)))));
            this.CancelButton = this.btnClose;
            this.ClientSize = new System.Drawing.Size(1100, 780);
            this.Controls.Add(this.pnlBody);
            this.Controls.Add(this.pnlFooter);
            this.Controls.Add(this.pnlHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmLocalLiscense";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "New Local Driving License Application";
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlHeaderIcon.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picHeaderIcon)).EndInit();
            this.pnlBody.ResumeLayout(false);
            this.TabControl1.ResumeLayout(false);
            this.PersonalInfoTabPage1.ResumeLayout(false);
            this.ApplcationInfoTabPage2.ResumeLayout(false);
            this.pnlApplicationCard.ResumeLayout(false);
            this.pnlApplicationCard.PerformLayout();
            this.pnlApplicationCardHeader.ResumeLayout(false);
            this.pnlApplicationCardHeader.PerformLayout();
            this.pnlFooter.ResumeLayout(false);
            this.pnlFooter.PerformLayout();
            this.ResumeLayout(false);

        }
        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Panel pnlHeaderIcon;
        private System.Windows.Forms.PictureBox picHeaderIcon;
        private System.Windows.Forms.Label lblPageTitle;
        private System.Windows.Forms.Label lblPageDescription;
        private System.Windows.Forms.Label lblStepNumber;
        private System.Windows.Forms.Label lblStepDescription;
        private System.Windows.Forms.Panel pnlHeaderAccent;
        private System.Windows.Forms.Panel pnlBody;
        private System.Windows.Forms.TabControl TabControl1;
        private System.Windows.Forms.TabPage PersonalInfoTabPage1;
        private System.Windows.Forms.TabPage ApplcationInfoTabPage2;
        private WindowsForms_DVLD.UserControls.ctrlPersonDetailsWithFilter ctrlPersonDetailsWithFilter1;
        private System.Windows.Forms.Panel pnlFooter;
        private System.Windows.Forms.Label lblFooterHint;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Panel pnlFooterLine;
        private System.Windows.Forms.Label lblCreatedBy;
        private System.Windows.Forms.Label lblCreatedByValue;
        private System.Windows.Forms.Label lblApplcationFees;
        private System.Windows.Forms.Label lblLicenseClasses;
        private System.Windows.Forms.Label lblApplicationDate;
        private System.Windows.Forms.Label lblApplicationID;
        private System.Windows.Forms.Label lblVlaueDateApplication;
        private System.Windows.Forms.Label lblValueApplcationID;
        private System.Windows.Forms.ComboBox cmbLicenseClasses;
        private System.Windows.Forms.Panel pnlApplicationCard;
        private System.Windows.Forms.Panel pnlApplicationCardHeader;
        private System.Windows.Forms.Panel pnlApplicationCardAccent;
        private System.Windows.Forms.Panel pnlAppLine1;
        private System.Windows.Forms.Panel pnlAppLine2;
        private System.Windows.Forms.Panel pnlAppLine3;
        private System.Windows.Forms.Panel pnlAppLine4;
        private System.Windows.Forms.Label lblApplicationSectionTitle;
        private System.Windows.Forms.Label lblApplicationSectionSubtitle;
        private System.Windows.Forms.Label lblApplicationFeesValue;
    }
}
