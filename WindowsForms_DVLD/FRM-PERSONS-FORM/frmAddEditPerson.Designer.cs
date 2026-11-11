namespace WindowsForms_DVLD
{
    partial class frmAddEditPerson
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.picFormLogo = new System.Windows.Forms.PictureBox();
            this.lblFormTitle = new System.Windows.Forms.Label();
            this.lblFormSubtitle = new System.Windows.Forms.Label();
            this.pnlHeaderAccent = new System.Windows.Forms.Panel();
            this.pnlBody = new System.Windows.Forms.Panel();
            this.pnlPersonInfo = new System.Windows.Forms.Panel();
            this.lblPersonID = new System.Windows.Forms.Label();
            this.lblPersonIDValue = new System.Windows.Forms.Label();
            this.lblName = new System.Windows.Forms.Label();
            this.lblFirstName = new System.Windows.Forms.Label();
            this.txtFirstName = new System.Windows.Forms.TextBox();
            this.lblSecondName = new System.Windows.Forms.Label();
            this.txtSecondName = new System.Windows.Forms.TextBox();
            this.lblThirdName = new System.Windows.Forms.Label();
            this.txtThirdName = new System.Windows.Forms.TextBox();
            this.lblLastName = new System.Windows.Forms.Label();
            this.txtLastName = new System.Windows.Forms.TextBox();
            this.lblNationalNo = new System.Windows.Forms.Label();
            this.txtNationalNo = new System.Windows.Forms.TextBox();
            this.lblDateOfBirth = new System.Windows.Forms.Label();
            this.dtpDateOfBirth = new System.Windows.Forms.DateTimePicker();
            this.gbGender = new System.Windows.Forms.GroupBox();
            this.rbFemale = new System.Windows.Forms.RadioButton();
            this.rbMale = new System.Windows.Forms.RadioButton();
            this.lblPhone = new System.Windows.Forms.Label();
            this.txtPhone = new System.Windows.Forms.TextBox();
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.lblCountry = new System.Windows.Forms.Label();
            this.cmbCountry = new System.Windows.Forms.ComboBox();
            this.lblAddress = new System.Windows.Forms.Label();
            this.txtAddress = new System.Windows.Forms.TextBox();
            this.pnlPhoto = new System.Windows.Forms.Panel();
            this.lblPhotoTitle = new System.Windows.Forms.Label();
            this.picPersonImage = new System.Windows.Forms.PictureBox();
            this.btnSetImage = new System.Windows.Forms.Button();
            this.btnRemoveImage = new System.Windows.Forms.Button();
            this.lblPhotoHint = new System.Windows.Forms.Label();
            this.pnlFooter = new System.Windows.Forms.Panel();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.errorProviderPerson = new System.Windows.Forms.ErrorProvider(this.components);
            this.pnlPersonalDivider1 = new System.Windows.Forms.Panel();
            this.pnlPersonalDivider2 = new System.Windows.Forms.Panel();
            this.pnlPersonalDivider3 = new System.Windows.Forms.Panel();
            this.pnlPersonalDivider4 = new System.Windows.Forms.Panel();
            this.pnlActionDivider = new System.Windows.Forms.Panel();
            this.pnlHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picFormLogo)).BeginInit();
            this.pnlBody.SuspendLayout();
            this.pnlPersonInfo.SuspendLayout();
            this.gbGender.SuspendLayout();
            this.pnlPhoto.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picPersonImage)).BeginInit();
            this.pnlFooter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProviderPerson)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.White;
            this.pnlHeader.Controls.Add(this.picFormLogo);
            this.pnlHeader.Controls.Add(this.lblFormTitle);
            this.pnlHeader.Controls.Add(this.lblFormSubtitle);
            this.pnlHeader.Controls.Add(this.pnlHeaderAccent);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1020, 108);
            this.pnlHeader.TabIndex = 0;
            // 
            // picFormLogo
            // 
            this.picFormLogo.Image = global::WindowsForms_DVLD.Properties.Resources.PeopleFrm;
            this.picFormLogo.Location = new System.Drawing.Point(24, 18);
            this.picFormLogo.Name = "picFormLogo";
            this.picFormLogo.Size = new System.Drawing.Size(70, 70);
            this.picFormLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picFormLogo.TabIndex = 0;
            this.picFormLogo.TabStop = false;
            // 
            // lblFormTitle
            // 
            this.lblFormTitle.AutoSize = true;
            this.lblFormTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 21F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFormTitle.ForeColor = System.Drawing.Color.FromArgb(20, 50, 69);
            this.lblFormTitle.Location = new System.Drawing.Point(112, 17);
            this.lblFormTitle.Name = "lblFormTitle";
            this.lblFormTitle.Size = new System.Drawing.Size(245, 41);
            this.lblFormTitle.TabIndex = 1;
            this.lblFormTitle.Text = "Add New Person";
            // 
            // lblFormSubtitle
            // 
            this.lblFormSubtitle.AutoSize = true;
            this.lblFormSubtitle.Font = new System.Drawing.Font("Segoe UI", 9.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFormSubtitle.ForeColor = System.Drawing.Color.FromArgb(102, 124, 136);
            this.lblFormSubtitle.Location = new System.Drawing.Point(116, 61);
            this.lblFormSubtitle.Name = "lblFormSubtitle";
            this.lblFormSubtitle.Size = new System.Drawing.Size(353, 21);
            this.lblFormSubtitle.TabIndex = 2;
            this.lblFormSubtitle.Text = "Enter the personal information below to continue.";
            // 
            // pnlHeaderAccent
            // 
            this.pnlHeaderAccent.BackColor = System.Drawing.Color.FromArgb(14, 143, 137);
            this.pnlHeaderAccent.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlHeaderAccent.Location = new System.Drawing.Point(0, 105);
            this.pnlHeaderAccent.Name = "pnlHeaderAccent";
            this.pnlHeaderAccent.Size = new System.Drawing.Size(1020, 3);
            this.pnlHeaderAccent.TabIndex = 3;
            // 
            // pnlBody
            // 
            this.pnlBody.BackColor = System.Drawing.Color.FromArgb(243, 248, 250);
            this.pnlBody.Controls.Add(this.pnlPersonInfo);
            this.pnlBody.Controls.Add(this.pnlPhoto);
            this.pnlBody.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlBody.Location = new System.Drawing.Point(0, 108);
            this.pnlBody.Name = "pnlBody";
            this.pnlBody.Size = new System.Drawing.Size(1020, 528);
            this.pnlBody.TabIndex = 1;
            // 
            // pnlPersonInfo
            // 
            this.pnlPersonInfo.BackColor = System.Drawing.Color.White;
            this.pnlPersonInfo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlPersonInfo.Controls.Add(this.lblPersonID);
            this.pnlPersonInfo.Controls.Add(this.lblPersonIDValue);
            this.pnlPersonInfo.Controls.Add(this.lblName);
            this.pnlPersonInfo.Controls.Add(this.lblFirstName);
            this.pnlPersonInfo.Controls.Add(this.txtFirstName);
            this.pnlPersonInfo.Controls.Add(this.lblSecondName);
            this.pnlPersonInfo.Controls.Add(this.txtSecondName);
            this.pnlPersonInfo.Controls.Add(this.lblThirdName);
            this.pnlPersonInfo.Controls.Add(this.txtThirdName);
            this.pnlPersonInfo.Controls.Add(this.lblLastName);
            this.pnlPersonInfo.Controls.Add(this.txtLastName);
            this.pnlPersonInfo.Controls.Add(this.lblNationalNo);
            this.pnlPersonInfo.Controls.Add(this.txtNationalNo);
            this.pnlPersonInfo.Controls.Add(this.lblDateOfBirth);
            this.pnlPersonInfo.Controls.Add(this.dtpDateOfBirth);
            this.pnlPersonInfo.Controls.Add(this.gbGender);
            this.pnlPersonInfo.Controls.Add(this.lblPhone);
            this.pnlPersonInfo.Controls.Add(this.txtPhone);
            this.pnlPersonInfo.Controls.Add(this.lblEmail);
            this.pnlPersonInfo.Controls.Add(this.txtEmail);
            this.pnlPersonInfo.Controls.Add(this.lblCountry);
            this.pnlPersonInfo.Controls.Add(this.cmbCountry);
            this.pnlPersonInfo.Controls.Add(this.lblAddress);
            this.pnlPersonInfo.Controls.Add(this.txtAddress);
            this.pnlPersonInfo.Controls.Add(this.pnlPersonalDivider1);
            this.pnlPersonInfo.Controls.Add(this.pnlPersonalDivider2);
            this.pnlPersonInfo.Controls.Add(this.pnlPersonalDivider3);
            this.pnlPersonInfo.Controls.Add(this.pnlPersonalDivider4);
            this.pnlPersonInfo.Location = new System.Drawing.Point(20, 18);
            this.pnlPersonInfo.Name = "pnlPersonInfo";
            this.pnlPersonInfo.Size = new System.Drawing.Size(700, 492);
            this.pnlPersonInfo.TabIndex = 0;
            // 
            // lblPersonID
            // 
            this.lblPersonID.AutoSize = true;
            this.lblPersonID.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPersonID.ForeColor = System.Drawing.Color.FromArgb(20, 50, 69);
            this.lblPersonID.Location = new System.Drawing.Point(23, 18);
            this.lblPersonID.Name = "lblPersonID";
            this.lblPersonID.Size = new System.Drawing.Size(83, 21);
            this.lblPersonID.TabIndex = 0;
            this.lblPersonID.Text = "Person ID:";
            // 
            // lblPersonIDValue
            // 
            this.lblPersonIDValue.AutoSize = true;
            this.lblPersonIDValue.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPersonIDValue.ForeColor = System.Drawing.Color.FromArgb(14, 143, 137);
            this.lblPersonIDValue.Location = new System.Drawing.Point(116, 18);
            this.lblPersonIDValue.Name = "lblPersonIDValue";
            this.lblPersonIDValue.Size = new System.Drawing.Size(40, 21);
            this.lblPersonIDValue.TabIndex = 1;
            this.lblPersonIDValue.Text = "N/A";
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblName.ForeColor = System.Drawing.Color.FromArgb(20, 50, 69);
            this.lblName.Location = new System.Drawing.Point(23, 53);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(56, 23);
            this.lblName.TabIndex = 2;
            this.lblName.Text = "Name";
            // 
            // lblFirstName
            // 
            this.lblFirstName.AutoSize = true;
            this.lblFirstName.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFirstName.ForeColor = System.Drawing.Color.FromArgb(102, 124, 136);
            this.lblFirstName.Location = new System.Drawing.Point(24, 79);
            this.lblFirstName.Name = "lblFirstName";
            this.lblFirstName.Size = new System.Drawing.Size(36, 20);
            this.lblFirstName.TabIndex = 3;
            this.lblFirstName.Text = "First";
            // 
            // txtFirstName
            // 
            this.txtFirstName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtFirstName.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtFirstName.Location = new System.Drawing.Point(27, 101);
            this.txtFirstName.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.txtFirstName.ForeColor = System.Drawing.Color.FromArgb(20, 50, 69);
            this.txtFirstName.Name = "txtFirstName";
            this.txtFirstName.Size = new System.Drawing.Size(148, 29);
            this.txtFirstName.TabIndex = 0;
            this.txtFirstName.Validating += new System.ComponentModel.CancelEventHandler(this.txtFirstName_Validating);
            // 
            // lblSecondName
            // 
            this.lblSecondName.AutoSize = true;
            this.lblSecondName.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSecondName.ForeColor = System.Drawing.Color.FromArgb(102, 124, 136);
            this.lblSecondName.Location = new System.Drawing.Point(189, 79);
            this.lblSecondName.Name = "lblSecondName";
            this.lblSecondName.Size = new System.Drawing.Size(58, 20);
            this.lblSecondName.TabIndex = 5;
            this.lblSecondName.Text = "Second";
            // 
            // txtSecondName
            // 
            this.txtSecondName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSecondName.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSecondName.Location = new System.Drawing.Point(192, 101);
            this.txtSecondName.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.txtSecondName.ForeColor = System.Drawing.Color.FromArgb(20, 50, 69);
            this.txtSecondName.Name = "txtSecondName";
            this.txtSecondName.Size = new System.Drawing.Size(148, 29);
            this.txtSecondName.TabIndex = 1;
            this.txtSecondName.Validating += new System.ComponentModel.CancelEventHandler(this.txtSecondName_Validating);
            // 
            // lblThirdName
            // 
            this.lblThirdName.AutoSize = true;
            this.lblThirdName.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblThirdName.ForeColor = System.Drawing.Color.FromArgb(102, 124, 136);
            this.lblThirdName.Location = new System.Drawing.Point(354, 79);
            this.lblThirdName.Name = "lblThirdName";
            this.lblThirdName.Size = new System.Drawing.Size(43, 20);
            this.lblThirdName.TabIndex = 7;
            this.lblThirdName.Text = "Third";
            // 
            // txtThirdName
            // 
            this.txtThirdName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtThirdName.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtThirdName.Location = new System.Drawing.Point(357, 101);
            this.txtThirdName.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.txtThirdName.ForeColor = System.Drawing.Color.FromArgb(20, 50, 69);
            this.txtThirdName.Name = "txtThirdName";
            this.txtThirdName.Size = new System.Drawing.Size(148, 29);
            this.txtThirdName.TabIndex = 2;
            // 
            // lblLastName
            // 
            this.lblLastName.AutoSize = true;
            this.lblLastName.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLastName.ForeColor = System.Drawing.Color.FromArgb(102, 124, 136);
            this.lblLastName.Location = new System.Drawing.Point(519, 79);
            this.lblLastName.Name = "lblLastName";
            this.lblLastName.Size = new System.Drawing.Size(35, 20);
            this.lblLastName.TabIndex = 9;
            this.lblLastName.Text = "Last";
            // 
            // txtLastName
            // 
            this.txtLastName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtLastName.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtLastName.Location = new System.Drawing.Point(522, 101);
            this.txtLastName.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.txtLastName.ForeColor = System.Drawing.Color.FromArgb(20, 50, 69);
            this.txtLastName.Name = "txtLastName";
            this.txtLastName.Size = new System.Drawing.Size(148, 29);
            this.txtLastName.TabIndex = 3;
            this.txtLastName.Validating += new System.ComponentModel.CancelEventHandler(this.txtLastName_Validating);
            // 
            // lblNationalNo
            // 
            this.lblNationalNo.AutoSize = true;
            this.lblNationalNo.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNationalNo.ForeColor = System.Drawing.Color.FromArgb(20, 50, 69);
            this.lblNationalNo.Location = new System.Drawing.Point(23, 160);
            this.lblNationalNo.Name = "lblNationalNo";
            this.lblNationalNo.Size = new System.Drawing.Size(93, 20);
            this.lblNationalNo.TabIndex = 11;
            this.lblNationalNo.Text = "National No";
            // 
            // txtNationalNo
            // 
            this.txtNationalNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtNationalNo.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNationalNo.Location = new System.Drawing.Point(27, 183);
            this.txtNationalNo.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.txtNationalNo.ForeColor = System.Drawing.Color.FromArgb(20, 50, 69);
            this.txtNationalNo.Name = "txtNationalNo";
            this.txtNationalNo.Size = new System.Drawing.Size(270, 29);
            this.txtNationalNo.TabIndex = 4;
            this.txtNationalNo.Validating += new System.ComponentModel.CancelEventHandler(this.txtNationalNo_Validating);
            // 
            // lblDateOfBirth
            // 
            this.lblDateOfBirth.AutoSize = true;
            this.lblDateOfBirth.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDateOfBirth.ForeColor = System.Drawing.Color.FromArgb(20, 50, 69);
            this.lblDateOfBirth.Location = new System.Drawing.Point(366, 160);
            this.lblDateOfBirth.Name = "lblDateOfBirth";
            this.lblDateOfBirth.Size = new System.Drawing.Size(96, 20);
            this.lblDateOfBirth.TabIndex = 13;
            this.lblDateOfBirth.Text = "Date of Birth";
            // 
            // dtpDateOfBirth
            // 
            this.dtpDateOfBirth.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpDateOfBirth.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDateOfBirth.Location = new System.Drawing.Point(370, 183);
            this.dtpDateOfBirth.CalendarForeColor = System.Drawing.Color.FromArgb(20, 50, 69);
            this.dtpDateOfBirth.CalendarMonthBackground = System.Drawing.Color.FromArgb(255, 255, 255);
            this.dtpDateOfBirth.Name = "dtpDateOfBirth";
            this.dtpDateOfBirth.Size = new System.Drawing.Size(300, 29);
            this.dtpDateOfBirth.TabIndex = 5;
            // 
            // gbGender
            // 
            this.gbGender.Controls.Add(this.rbFemale);
            this.gbGender.Controls.Add(this.rbMale);
            this.gbGender.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbGender.ForeColor = System.Drawing.Color.FromArgb(20, 50, 69);
            this.gbGender.Location = new System.Drawing.Point(27, 236);
            this.gbGender.Name = "gbGender";
            this.gbGender.Size = new System.Drawing.Size(270, 68);
            this.gbGender.TabIndex = 6;
            this.gbGender.TabStop = false;
            this.gbGender.Text = "Gender";
            // 
            // rbFemale
            // 
            this.rbFemale.AutoSize = true;
            this.rbFemale.Font = new System.Drawing.Font("Segoe UI", 9.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbFemale.Location = new System.Drawing.Point(136, 28);
            this.rbFemale.Name = "rbFemale";
            this.rbFemale.Size = new System.Drawing.Size(81, 25);
            this.rbFemale.TabIndex = 1;
            this.rbFemale.Text = "Female";
            this.rbFemale.UseVisualStyleBackColor = true;
            this.rbFemale.CheckedChanged += new System.EventHandler(this.rbFemale_CheckedChanged);
            // 
            // rbMale
            // 
            this.rbMale.AutoSize = true;
            this.rbMale.Checked = true;
            this.rbMale.Font = new System.Drawing.Font("Segoe UI", 9.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbMale.Location = new System.Drawing.Point(29, 28);
            this.rbMale.Name = "rbMale";
            this.rbMale.Size = new System.Drawing.Size(65, 25);
            this.rbMale.TabIndex = 0;
            this.rbMale.TabStop = true;
            this.rbMale.Text = "Male";
            this.rbMale.UseVisualStyleBackColor = true;
            this.rbMale.CheckedChanged += new System.EventHandler(this.rbMale_CheckedChanged);
            // 
            // lblPhone
            // 
            this.lblPhone.AutoSize = true;
            this.lblPhone.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPhone.ForeColor = System.Drawing.Color.FromArgb(20, 50, 69);
            this.lblPhone.Location = new System.Drawing.Point(366, 238);
            this.lblPhone.Name = "lblPhone";
            this.lblPhone.Size = new System.Drawing.Size(53, 20);
            this.lblPhone.TabIndex = 16;
            this.lblPhone.Text = "Phone";
            // 
            // txtPhone
            // 
            this.txtPhone.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPhone.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPhone.Location = new System.Drawing.Point(370, 262);
            this.txtPhone.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.txtPhone.ForeColor = System.Drawing.Color.FromArgb(20, 50, 69);
            this.txtPhone.Name = "txtPhone";
            this.txtPhone.Size = new System.Drawing.Size(300, 29);
            this.txtPhone.TabIndex = 7;
            this.txtPhone.Validating += new System.ComponentModel.CancelEventHandler(this.txtPhone_Validating);
            // 
            // lblEmail
            // 
            this.lblEmail.AutoSize = true;
            this.lblEmail.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEmail.ForeColor = System.Drawing.Color.FromArgb(20, 50, 69);
            this.lblEmail.Location = new System.Drawing.Point(23, 326);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(46, 20);
            this.lblEmail.TabIndex = 18;
            this.lblEmail.Text = "Email";
            // 
            // txtEmail
            // 
            this.txtEmail.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtEmail.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtEmail.Location = new System.Drawing.Point(27, 350);
            this.txtEmail.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.txtEmail.ForeColor = System.Drawing.Color.FromArgb(20, 50, 69);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(270, 29);
            this.txtEmail.TabIndex = 8;
            this.txtEmail.Validating += new System.ComponentModel.CancelEventHandler(this.txtEmail_Validating);
            // 
            // lblCountry
            // 
            this.lblCountry.AutoSize = true;
            this.lblCountry.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCountry.ForeColor = System.Drawing.Color.FromArgb(20, 50, 69);
            this.lblCountry.Location = new System.Drawing.Point(366, 326);
            this.lblCountry.Name = "lblCountry";
            this.lblCountry.Size = new System.Drawing.Size(65, 20);
            this.lblCountry.TabIndex = 20;
            this.lblCountry.Text = "Country";
            // 
            // cmbCountry
            // 
            this.cmbCountry.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCountry.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmbCountry.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbCountry.FormattingEnabled = true;
            this.cmbCountry.Location = new System.Drawing.Point(370, 350);
            this.cmbCountry.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.cmbCountry.ForeColor = System.Drawing.Color.FromArgb(20, 50, 69);
            this.cmbCountry.Name = "cmbCountry";
            this.cmbCountry.Size = new System.Drawing.Size(300, 29);
            this.cmbCountry.TabIndex = 9;
            // 
            // lblAddress
            // 
            this.lblAddress.AutoSize = true;
            this.lblAddress.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAddress.ForeColor = System.Drawing.Color.FromArgb(20, 50, 69);
            this.lblAddress.Location = new System.Drawing.Point(23, 408);
            this.lblAddress.Name = "lblAddress";
            this.lblAddress.Size = new System.Drawing.Size(63, 20);
            this.lblAddress.TabIndex = 22;
            this.lblAddress.Text = "Address";
            // 
            // txtAddress
            // 
            this.txtAddress.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtAddress.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAddress.Location = new System.Drawing.Point(27, 432);
            this.txtAddress.Multiline = true;
            this.txtAddress.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.txtAddress.ForeColor = System.Drawing.Color.FromArgb(20, 50, 69);
            this.txtAddress.Name = "txtAddress";
            this.txtAddress.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtAddress.Size = new System.Drawing.Size(643, 46);
            this.txtAddress.TabIndex = 10;
            this.txtAddress.Validating += new System.ComponentModel.CancelEventHandler(this.txtAddress_Validating);
            // 
            // pnlPhoto
            // 
            this.pnlPhoto.BackColor = System.Drawing.Color.White;
            this.pnlPhoto.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlPhoto.Controls.Add(this.lblPhotoTitle);
            this.pnlPhoto.Controls.Add(this.picPersonImage);
            this.pnlPhoto.Controls.Add(this.btnSetImage);
            this.pnlPhoto.Controls.Add(this.btnRemoveImage);
            this.pnlPhoto.Controls.Add(this.lblPhotoHint);
            this.pnlPhoto.Location = new System.Drawing.Point(738, 18);
            this.pnlPhoto.Name = "pnlPhoto";
            this.pnlPhoto.Size = new System.Drawing.Size(262, 492);
            this.pnlPhoto.TabIndex = 1;
            // 
            // lblPhotoTitle
            // 
            this.lblPhotoTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPhotoTitle.ForeColor = System.Drawing.Color.FromArgb(20, 50, 69);
            this.lblPhotoTitle.Location = new System.Drawing.Point(20, 18);
            this.lblPhotoTitle.Name = "lblPhotoTitle";
            this.lblPhotoTitle.Size = new System.Drawing.Size(220, 25);
            this.lblPhotoTitle.TabIndex = 0;
            this.lblPhotoTitle.Text = "Person Photo";
            this.lblPhotoTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // picPersonImage
            // 
            this.picPersonImage.BackColor = System.Drawing.Color.FromArgb(249, 252, 253);
            this.picPersonImage.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picPersonImage.Image = global::WindowsForms_DVLD.Properties.Resources.FemaleDefault;
            this.picPersonImage.Location = new System.Drawing.Point(25, 55);
            this.picPersonImage.Name = "picPersonImage";
            this.picPersonImage.Size = new System.Drawing.Size(210, 210);
            this.picPersonImage.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picPersonImage.TabIndex = 1;
            this.picPersonImage.TabStop = false;
            // 
            // btnSetImage
            // 
            this.btnSetImage.BackColor = System.Drawing.Color.FromArgb(14, 143, 137);
            this.btnSetImage.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSetImage.FlatAppearance.BorderSize = 0;
            this.btnSetImage.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSetImage.Font = new System.Drawing.Font("Segoe UI Semibold", 9.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSetImage.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.btnSetImage.Location = new System.Drawing.Point(25, 284);
            this.btnSetImage.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(9, 113, 111);
            this.btnSetImage.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(7, 96, 94);
            this.btnSetImage.Name = "btnSetImage";
            this.btnSetImage.Size = new System.Drawing.Size(210, 38);
            this.btnSetImage.TabIndex = 0;
            this.btnSetImage.Text = "Set Image";
            this.btnSetImage.UseVisualStyleBackColor = false;
            this.btnSetImage.Click += new System.EventHandler(this.btnSetImage_Click);
            // 
            // btnRemoveImage
            // 
            this.btnRemoveImage.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.btnRemoveImage.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRemoveImage.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(214, 229, 232);
            this.btnRemoveImage.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRemoveImage.Font = new System.Drawing.Font("Segoe UI Semibold", 9.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRemoveImage.ForeColor = System.Drawing.Color.FromArgb(20, 50, 69);
            this.btnRemoveImage.Location = new System.Drawing.Point(25, 331);
            this.btnRemoveImage.FlatAppearance.BorderSize = 1;
            this.btnRemoveImage.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(243, 248, 250);
            this.btnRemoveImage.Name = "btnRemoveImage";
            this.btnRemoveImage.Size = new System.Drawing.Size(210, 38);
            this.btnRemoveImage.TabIndex = 1;
            this.btnRemoveImage.Text = "Remove Image";
            this.btnRemoveImage.UseVisualStyleBackColor = false;
            this.btnRemoveImage.Click += new System.EventHandler(this.btnRemoveImage_Click);
            // 
            // lblPhotoHint
            // 
            this.lblPhotoHint.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPhotoHint.ForeColor = System.Drawing.Color.FromArgb(102, 124, 136);
            this.lblPhotoHint.Location = new System.Drawing.Point(25, 389);
            this.lblPhotoHint.Name = "lblPhotoHint";
            this.lblPhotoHint.Size = new System.Drawing.Size(210, 55);
            this.lblPhotoHint.TabIndex = 4;
            this.lblPhotoHint.Text = "Optional. A default image will be used when no photo is selected.";
            this.lblPhotoHint.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // pnlFooter
            // 
            this.pnlFooter.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.pnlFooter.Controls.Add(this.btnSave);
            this.pnlFooter.Controls.Add(this.btnClose);
            this.pnlFooter.Controls.Add(this.pnlActionDivider);
            this.pnlFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlFooter.Location = new System.Drawing.Point(0, 636);
            this.pnlFooter.Name = "pnlFooter";
            this.pnlFooter.Size = new System.Drawing.Size(1020, 64);
            this.pnlFooter.TabIndex = 2;
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(14, 143, 137);
            this.btnSave.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSave.FlatAppearance.BorderSize = 0;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Font = new System.Drawing.Font("Segoe UI Semibold", 9.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSave.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.btnSave.Location = new System.Drawing.Point(870, 12);
            this.btnSave.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(9, 113, 111);
            this.btnSave.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(7, 96, 94);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(130, 40);
            this.btnSave.TabIndex = 0;
            this.btnSave.Text = "Save";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnClose
            // 
            this.btnClose.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.btnClose.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnClose.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(214, 229, 232);
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Font = new System.Drawing.Font("Segoe UI Semibold", 9.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClose.ForeColor = System.Drawing.Color.FromArgb(20, 50, 69);
            this.btnClose.Location = new System.Drawing.Point(726, 12);
            this.btnClose.FlatAppearance.BorderSize = 1;
            this.btnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(243, 248, 250);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(130, 40);
            this.btnClose.TabIndex = 1;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // errorProviderPerson
            // 
            this.errorProviderPerson.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
            this.errorProviderPerson.ContainerControl = this;
            // 
            // FrmAddNewPerson
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
            this.BackColor = System.Drawing.Color.FromArgb(243, 248, 250);
            this.CancelButton = this.btnClose;
            this.ClientSize = new System.Drawing.Size(1020, 700);
            this.Controls.Add(this.pnlBody);
            this.Controls.Add(this.pnlFooter);
            this.Controls.Add(this.pnlHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FrmAddNewPerson";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Add / Edit Person";
            this.Load += new System.EventHandler(this.FrmAddNewPerson_Load);
            // 
            // pnlPersonalDivider1
            // 
            this.pnlPersonalDivider1.BackColor = System.Drawing.Color.FromArgb(214, 229, 232);
            this.pnlPersonalDivider1.Location = new System.Drawing.Point(23, 146);
            this.pnlPersonalDivider1.Name = "pnlPersonalDivider1";
            this.pnlPersonalDivider1.Size = new System.Drawing.Size(644, 1);
            this.pnlPersonalDivider1.TabIndex = 0;
            // 
            // pnlPersonalDivider2
            // 
            this.pnlPersonalDivider2.BackColor = System.Drawing.Color.FromArgb(214, 229, 232);
            this.pnlPersonalDivider2.Location = new System.Drawing.Point(23, 223);
            this.pnlPersonalDivider2.Name = "pnlPersonalDivider2";
            this.pnlPersonalDivider2.Size = new System.Drawing.Size(644, 1);
            this.pnlPersonalDivider2.TabIndex = 0;
            // 
            // pnlPersonalDivider3
            // 
            this.pnlPersonalDivider3.BackColor = System.Drawing.Color.FromArgb(214, 229, 232);
            this.pnlPersonalDivider3.Location = new System.Drawing.Point(23, 316);
            this.pnlPersonalDivider3.Name = "pnlPersonalDivider3";
            this.pnlPersonalDivider3.Size = new System.Drawing.Size(644, 1);
            this.pnlPersonalDivider3.TabIndex = 0;
            // 
            // pnlPersonalDivider4
            // 
            this.pnlPersonalDivider4.BackColor = System.Drawing.Color.FromArgb(214, 229, 232);
            this.pnlPersonalDivider4.Location = new System.Drawing.Point(23, 393);
            this.pnlPersonalDivider4.Name = "pnlPersonalDivider4";
            this.pnlPersonalDivider4.Size = new System.Drawing.Size(644, 1);
            this.pnlPersonalDivider4.TabIndex = 0;
            // 
            // pnlActionDivider
            // 
            this.pnlActionDivider.BackColor = System.Drawing.Color.FromArgb(214, 229, 232);
            this.pnlActionDivider.Location = new System.Drawing.Point(20, 0);
            this.pnlActionDivider.Name = "pnlActionDivider";
            this.pnlActionDivider.Size = new System.Drawing.Size(980, 1);
            this.pnlActionDivider.TabIndex = 0;
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picFormLogo)).EndInit();
            this.pnlBody.ResumeLayout(false);
            this.pnlPersonInfo.ResumeLayout(false);
            this.pnlPersonInfo.PerformLayout();
            this.gbGender.ResumeLayout(false);
            this.gbGender.PerformLayout();
            this.pnlPhoto.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picPersonImage)).EndInit();
            this.pnlFooter.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.errorProviderPerson)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlActionDivider;

        private System.Windows.Forms.Panel pnlPersonalDivider4;

        private System.Windows.Forms.Panel pnlPersonalDivider3;

        private System.Windows.Forms.Panel pnlPersonalDivider2;

        private System.Windows.Forms.Panel pnlPersonalDivider1;

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.PictureBox picFormLogo;
        private System.Windows.Forms.Label lblFormTitle;
        private System.Windows.Forms.Label lblFormSubtitle;
        private System.Windows.Forms.Panel pnlHeaderAccent;
        private System.Windows.Forms.Panel pnlBody;
        private System.Windows.Forms.Panel pnlPersonInfo;
        private System.Windows.Forms.Label lblPersonID;
        private System.Windows.Forms.Label lblPersonIDValue;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.Label lblFirstName;
        private System.Windows.Forms.TextBox txtFirstName;
        private System.Windows.Forms.Label lblSecondName;
        private System.Windows.Forms.TextBox txtSecondName;
        private System.Windows.Forms.Label lblThirdName;
        private System.Windows.Forms.TextBox txtThirdName;
        private System.Windows.Forms.Label lblLastName;
        private System.Windows.Forms.TextBox txtLastName;
        private System.Windows.Forms.Label lblNationalNo;
        private System.Windows.Forms.TextBox txtNationalNo;
        private System.Windows.Forms.Label lblDateOfBirth;
        private System.Windows.Forms.DateTimePicker dtpDateOfBirth;
        private System.Windows.Forms.GroupBox gbGender;
        private System.Windows.Forms.RadioButton rbFemale;
        private System.Windows.Forms.RadioButton rbMale;
        private System.Windows.Forms.Label lblPhone;
        private System.Windows.Forms.TextBox txtPhone;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label lblCountry;
        private System.Windows.Forms.ComboBox cmbCountry;
        private System.Windows.Forms.Label lblAddress;
        private System.Windows.Forms.TextBox txtAddress;
        private System.Windows.Forms.Panel pnlPhoto;
        private System.Windows.Forms.Label lblPhotoTitle;
        private System.Windows.Forms.PictureBox picPersonImage;
        private System.Windows.Forms.Button btnSetImage;
        private System.Windows.Forms.Button btnRemoveImage;
        private System.Windows.Forms.Label lblPhotoHint;
        private System.Windows.Forms.Panel pnlFooter;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.ErrorProvider errorProviderPerson;
    }
}
