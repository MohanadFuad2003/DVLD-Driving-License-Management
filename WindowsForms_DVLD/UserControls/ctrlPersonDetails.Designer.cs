namespace WindowsForms_DVLD.UserControls
{
    partial class ctrlPersonDetails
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

        #region Component Designer generated code

        private void InitializeComponent()
        {
            this.pnlCard = new System.Windows.Forms.Panel();
            this.pnlPhoto = new System.Windows.Forms.Panel();
            this.picPersonImage = new System.Windows.Forms.PictureBox();
            this.lblPhotoTitle = new System.Windows.Forms.Label();
            this.pnlDivider = new System.Windows.Forms.Panel();
            this.lblCountryValue = new System.Windows.Forms.Label();
            this.lblCountryCaption = new System.Windows.Forms.Label();
            this.lblPhoneValue = new System.Windows.Forms.Label();
            this.lblPhoneCaption = new System.Windows.Forms.Label();
            this.lblDateOfBirthValue = new System.Windows.Forms.Label();
            this.lblDateOfBirthCaption = new System.Windows.Forms.Label();
            this.lblAddressValue = new System.Windows.Forms.Label();
            this.lblAddressCaption = new System.Windows.Forms.Label();
            this.lblEmailValue = new System.Windows.Forms.Label();
            this.lblEmailCaption = new System.Windows.Forms.Label();
            this.lblGenderValue = new System.Windows.Forms.Label();
            this.lblGenderCaption = new System.Windows.Forms.Label();
            this.lblNationalNoValue = new System.Windows.Forms.Label();
            this.lblNationalNoCaption = new System.Windows.Forms.Label();
            this.lblNameValue = new System.Windows.Forms.Label();
            this.lblNameCaption = new System.Windows.Forms.Label();
            this.lblPersonIDValue = new System.Windows.Forms.Label();
            this.lblPersonIDCaption = new System.Windows.Forms.Label();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lnkEditPersonInfo = new System.Windows.Forms.LinkLabel();
            this.lblSectionSubtitle = new System.Windows.Forms.Label();
            this.lblSectionTitle = new System.Windows.Forms.Label();
            this.picHeaderIcon = new System.Windows.Forms.PictureBox();
            this.pnlHeaderAccent = new System.Windows.Forms.Panel();
            this.pnlPersonInfoRow128 = new System.Windows.Forms.Panel();
            this.pnlPersonInfoRow166 = new System.Windows.Forms.Panel();
            this.pnlPersonInfoRow204 = new System.Windows.Forms.Panel();
            this.pnlPersonInfoRow242 = new System.Windows.Forms.Panel();
            this.pnlPersonInfoRow280 = new System.Windows.Forms.Panel();
            this.pnlCard.SuspendLayout();
            this.pnlPhoto.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picPersonImage)).BeginInit();
            this.pnlHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picHeaderIcon)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlCard
            // 
            this.pnlCard.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlCard.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.pnlCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlCard.Controls.Add(this.pnlPhoto);
            this.pnlCard.Controls.Add(this.pnlDivider);
            this.pnlCard.Controls.Add(this.lblCountryValue);
            this.pnlCard.Controls.Add(this.lblCountryCaption);
            this.pnlCard.Controls.Add(this.lblPhoneValue);
            this.pnlCard.Controls.Add(this.lblPhoneCaption);
            this.pnlCard.Controls.Add(this.lblDateOfBirthValue);
            this.pnlCard.Controls.Add(this.lblDateOfBirthCaption);
            this.pnlCard.Controls.Add(this.lblAddressValue);
            this.pnlCard.Controls.Add(this.lblAddressCaption);
            this.pnlCard.Controls.Add(this.lblEmailValue);
            this.pnlCard.Controls.Add(this.lblEmailCaption);
            this.pnlCard.Controls.Add(this.lblGenderValue);
            this.pnlCard.Controls.Add(this.lblGenderCaption);
            this.pnlCard.Controls.Add(this.lblNationalNoValue);
            this.pnlCard.Controls.Add(this.lblNationalNoCaption);
            this.pnlCard.Controls.Add(this.lblNameValue);
            this.pnlCard.Controls.Add(this.lblNameCaption);
            this.pnlCard.Controls.Add(this.lblPersonIDValue);
            this.pnlCard.Controls.Add(this.lblPersonIDCaption);
            this.pnlCard.Controls.Add(this.pnlHeader);
            this.pnlCard.Controls.Add(this.pnlPersonInfoRow128);
            this.pnlCard.Controls.Add(this.pnlPersonInfoRow166);
            this.pnlCard.Controls.Add(this.pnlPersonInfoRow204);
            this.pnlCard.Controls.Add(this.pnlPersonInfoRow242);
            this.pnlCard.Controls.Add(this.pnlPersonInfoRow280);
            this.pnlCard.Location = new System.Drawing.Point(12, 12);
            this.pnlCard.Name = "pnlCard";
            this.pnlCard.Size = new System.Drawing.Size(876, 326);
            this.pnlCard.TabIndex = 0;
            // 
            // pnlPhoto
            // 
            this.pnlPhoto.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlPhoto.BackColor = System.Drawing.Color.FromArgb(243, 248, 250);
            this.pnlPhoto.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlPhoto.Controls.Add(this.picPersonImage);
            this.pnlPhoto.Controls.Add(this.lblPhotoTitle);
            this.pnlPhoto.Location = new System.Drawing.Point(688, 99);
            this.pnlPhoto.Name = "pnlPhoto";
            this.pnlPhoto.Size = new System.Drawing.Size(168, 205);
            this.pnlPhoto.TabIndex = 20;
            // 
            // picPersonImage
            // 
            this.picPersonImage.BackColor = System.Drawing.Color.White;
            this.picPersonImage.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picPersonImage.Image = global::WindowsForms_DVLD.Properties.Resources.MaleDefault;
            this.picPersonImage.Location = new System.Drawing.Point(11, 38);
            this.picPersonImage.Name = "picPersonImage";
            this.picPersonImage.Size = new System.Drawing.Size(144, 153);
            this.picPersonImage.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picPersonImage.TabIndex = 1;
            this.picPersonImage.TabStop = false;
            // 
            // lblPhotoTitle
            // 
            this.lblPhotoTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblPhotoTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 8.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPhotoTitle.ForeColor = System.Drawing.Color.FromArgb(102, 124, 136);
            this.lblPhotoTitle.Location = new System.Drawing.Point(0, 0);
            this.lblPhotoTitle.Name = "lblPhotoTitle";
            this.lblPhotoTitle.Size = new System.Drawing.Size(166, 30);
            this.lblPhotoTitle.TabIndex = 0;
            this.lblPhotoTitle.Text = "Personal Photo";
            this.lblPhotoTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlDivider
            // 
            this.pnlDivider.BackColor = System.Drawing.Color.FromArgb(214, 229, 232);
            this.pnlDivider.Location = new System.Drawing.Point(468, 101);
            this.pnlDivider.Name = "pnlDivider";
            this.pnlDivider.Size = new System.Drawing.Size(1, 154);
            this.pnlDivider.TabIndex = 19;
            // 
            // lblCountryValue
            // 
            this.lblCountryValue.AutoEllipsis = true;
            this.lblCountryValue.Font = new System.Drawing.Font("Segoe UI", 9.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCountryValue.ForeColor = System.Drawing.Color.FromArgb(51, 74, 88);
            this.lblCountryValue.Location = new System.Drawing.Point(592, 213);
            this.lblCountryValue.Name = "lblCountryValue";
            this.lblCountryValue.Size = new System.Drawing.Size(82, 21);
            this.lblCountryValue.TabIndex = 18;
            this.lblCountryValue.Text = "N/A";
            // 
            // lblCountryCaption
            // 
            this.lblCountryCaption.AutoSize = true;
            this.lblCountryCaption.Font = new System.Drawing.Font("Segoe UI Semibold", 9.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCountryCaption.ForeColor = System.Drawing.Color.FromArgb(20, 50, 69);
            this.lblCountryCaption.Location = new System.Drawing.Point(488, 213);
            this.lblCountryCaption.Name = "lblCountryCaption";
            this.lblCountryCaption.Size = new System.Drawing.Size(73, 21);
            this.lblCountryCaption.TabIndex = 17;
            this.lblCountryCaption.Text = "Country:";
            // 
            // lblPhoneValue
            // 
            this.lblPhoneValue.AutoEllipsis = true;
            this.lblPhoneValue.Font = new System.Drawing.Font("Segoe UI", 9.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPhoneValue.ForeColor = System.Drawing.Color.FromArgb(51, 74, 88);
            this.lblPhoneValue.Location = new System.Drawing.Point(592, 175);
            this.lblPhoneValue.Name = "lblPhoneValue";
            this.lblPhoneValue.Size = new System.Drawing.Size(82, 21);
            this.lblPhoneValue.TabIndex = 16;
            this.lblPhoneValue.Text = "N/A";
            // 
            // lblPhoneCaption
            // 
            this.lblPhoneCaption.AutoSize = true;
            this.lblPhoneCaption.Font = new System.Drawing.Font("Segoe UI Semibold", 9.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPhoneCaption.ForeColor = System.Drawing.Color.FromArgb(20, 50, 69);
            this.lblPhoneCaption.Location = new System.Drawing.Point(488, 175);
            this.lblPhoneCaption.Name = "lblPhoneCaption";
            this.lblPhoneCaption.Size = new System.Drawing.Size(60, 21);
            this.lblPhoneCaption.TabIndex = 15;
            this.lblPhoneCaption.Text = "Phone:";
            // 
            // lblDateOfBirthValue
            // 
            this.lblDateOfBirthValue.AutoEllipsis = true;
            this.lblDateOfBirthValue.Font = new System.Drawing.Font("Segoe UI", 9.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDateOfBirthValue.ForeColor = System.Drawing.Color.FromArgb(51, 74, 88);
            this.lblDateOfBirthValue.Location = new System.Drawing.Point(592, 137);
            this.lblDateOfBirthValue.Name = "lblDateOfBirthValue";
            this.lblDateOfBirthValue.Size = new System.Drawing.Size(82, 21);
            this.lblDateOfBirthValue.TabIndex = 14;
            this.lblDateOfBirthValue.Text = "N/A";
            // 
            // lblDateOfBirthCaption
            // 
            this.lblDateOfBirthCaption.AutoSize = true;
            this.lblDateOfBirthCaption.Font = new System.Drawing.Font("Segoe UI Semibold", 9.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDateOfBirthCaption.ForeColor = System.Drawing.Color.FromArgb(20, 50, 69);
            this.lblDateOfBirthCaption.Location = new System.Drawing.Point(488, 137);
            this.lblDateOfBirthCaption.Name = "lblDateOfBirthCaption";
            this.lblDateOfBirthCaption.Size = new System.Drawing.Size(109, 21);
            this.lblDateOfBirthCaption.TabIndex = 13;
            this.lblDateOfBirthCaption.Text = "Date Of Birth:";
            // 
            // lblAddressValue
            // 
            this.lblAddressValue.AutoEllipsis = true;
            this.lblAddressValue.Font = new System.Drawing.Font("Segoe UI", 9.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAddressValue.ForeColor = System.Drawing.Color.FromArgb(51, 74, 88);
            this.lblAddressValue.Location = new System.Drawing.Point(132, 289);
            this.lblAddressValue.Name = "lblAddressValue";
            this.lblAddressValue.Size = new System.Drawing.Size(522, 22);
            this.lblAddressValue.TabIndex = 12;
            this.lblAddressValue.Text = "N/A";
            // 
            // lblAddressCaption
            // 
            this.lblAddressCaption.AutoSize = true;
            this.lblAddressCaption.Font = new System.Drawing.Font("Segoe UI Semibold", 9.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAddressCaption.ForeColor = System.Drawing.Color.FromArgb(20, 50, 69);
            this.lblAddressCaption.Location = new System.Drawing.Point(24, 289);
            this.lblAddressCaption.Name = "lblAddressCaption";
            this.lblAddressCaption.Size = new System.Drawing.Size(74, 21);
            this.lblAddressCaption.TabIndex = 11;
            this.lblAddressCaption.Text = "Address:";
            // 
            // lblEmailValue
            // 
            this.lblEmailValue.AutoEllipsis = true;
            this.lblEmailValue.Font = new System.Drawing.Font("Segoe UI", 9.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEmailValue.ForeColor = System.Drawing.Color.FromArgb(51, 74, 88);
            this.lblEmailValue.Location = new System.Drawing.Point(132, 251);
            this.lblEmailValue.Name = "lblEmailValue";
            this.lblEmailValue.Size = new System.Drawing.Size(320, 22);
            this.lblEmailValue.TabIndex = 10;
            this.lblEmailValue.Text = "N/A";
            // 
            // lblEmailCaption
            // 
            this.lblEmailCaption.AutoSize = true;
            this.lblEmailCaption.Font = new System.Drawing.Font("Segoe UI Semibold", 9.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEmailCaption.ForeColor = System.Drawing.Color.FromArgb(20, 50, 69);
            this.lblEmailCaption.Location = new System.Drawing.Point(24, 251);
            this.lblEmailCaption.Name = "lblEmailCaption";
            this.lblEmailCaption.Size = new System.Drawing.Size(52, 21);
            this.lblEmailCaption.TabIndex = 9;
            this.lblEmailCaption.Text = "Email:";
            // 
            // lblGenderValue
            // 
            this.lblGenderValue.AutoSize = true;
            this.lblGenderValue.Font = new System.Drawing.Font("Segoe UI", 9.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblGenderValue.ForeColor = System.Drawing.Color.FromArgb(51, 74, 88);
            this.lblGenderValue.Location = new System.Drawing.Point(132, 213);
            this.lblGenderValue.Name = "lblGenderValue";
            this.lblGenderValue.Size = new System.Drawing.Size(38, 21);
            this.lblGenderValue.TabIndex = 8;
            this.lblGenderValue.Text = "N/A";
            // 
            // lblGenderCaption
            // 
            this.lblGenderCaption.AutoSize = true;
            this.lblGenderCaption.Font = new System.Drawing.Font("Segoe UI Semibold", 9.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblGenderCaption.ForeColor = System.Drawing.Color.FromArgb(20, 50, 69);
            this.lblGenderCaption.Location = new System.Drawing.Point(24, 213);
            this.lblGenderCaption.Name = "lblGenderCaption";
            this.lblGenderCaption.Size = new System.Drawing.Size(69, 21);
            this.lblGenderCaption.TabIndex = 7;
            this.lblGenderCaption.Text = "Gender:";
            // 
            // lblNationalNoValue
            // 
            this.lblNationalNoValue.AutoEllipsis = true;
            this.lblNationalNoValue.Font = new System.Drawing.Font("Segoe UI", 9.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNationalNoValue.ForeColor = System.Drawing.Color.FromArgb(51, 74, 88);
            this.lblNationalNoValue.Location = new System.Drawing.Point(132, 175);
            this.lblNationalNoValue.Name = "lblNationalNoValue";
            this.lblNationalNoValue.Size = new System.Drawing.Size(320, 21);
            this.lblNationalNoValue.TabIndex = 6;
            this.lblNationalNoValue.Text = "N/A";
            // 
            // lblNationalNoCaption
            // 
            this.lblNationalNoCaption.AutoSize = true;
            this.lblNationalNoCaption.Font = new System.Drawing.Font("Segoe UI Semibold", 9.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNationalNoCaption.ForeColor = System.Drawing.Color.FromArgb(20, 50, 69);
            this.lblNationalNoCaption.Location = new System.Drawing.Point(24, 175);
            this.lblNationalNoCaption.Name = "lblNationalNoCaption";
            this.lblNationalNoCaption.Size = new System.Drawing.Size(101, 21);
            this.lblNationalNoCaption.TabIndex = 5;
            this.lblNationalNoCaption.Text = "National No:";
            // 
            // lblNameValue
            // 
            this.lblNameValue.AutoEllipsis = true;
            this.lblNameValue.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNameValue.ForeColor = System.Drawing.Color.FromArgb(14, 143, 137);
            this.lblNameValue.Location = new System.Drawing.Point(132, 137);
            this.lblNameValue.Name = "lblNameValue";
            this.lblNameValue.Size = new System.Drawing.Size(320, 22);
            this.lblNameValue.TabIndex = 4;
            this.lblNameValue.Text = "N/A";
            // 
            // lblNameCaption
            // 
            this.lblNameCaption.AutoSize = true;
            this.lblNameCaption.Font = new System.Drawing.Font("Segoe UI Semibold", 9.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNameCaption.ForeColor = System.Drawing.Color.FromArgb(20, 50, 69);
            this.lblNameCaption.Location = new System.Drawing.Point(24, 137);
            this.lblNameCaption.Name = "lblNameCaption";
            this.lblNameCaption.Size = new System.Drawing.Size(57, 21);
            this.lblNameCaption.TabIndex = 3;
            this.lblNameCaption.Text = "Name:";
            // 
            // lblPersonIDValue
            // 
            this.lblPersonIDValue.AutoSize = true;
            this.lblPersonIDValue.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPersonIDValue.ForeColor = System.Drawing.Color.FromArgb(14, 143, 137);
            this.lblPersonIDValue.Location = new System.Drawing.Point(132, 99);
            this.lblPersonIDValue.Name = "lblPersonIDValue";
            this.lblPersonIDValue.Size = new System.Drawing.Size(40, 21);
            this.lblPersonIDValue.TabIndex = 2;
            this.lblPersonIDValue.Text = "N/A";
            // 
            // lblPersonIDCaption
            // 
            this.lblPersonIDCaption.AutoSize = true;
            this.lblPersonIDCaption.Font = new System.Drawing.Font("Segoe UI Semibold", 9.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPersonIDCaption.ForeColor = System.Drawing.Color.FromArgb(20, 50, 69);
            this.lblPersonIDCaption.Location = new System.Drawing.Point(24, 99);
            this.lblPersonIDCaption.Name = "lblPersonIDCaption";
            this.lblPersonIDCaption.Size = new System.Drawing.Size(83, 21);
            this.lblPersonIDCaption.TabIndex = 1;
            this.lblPersonIDCaption.Text = "Person ID:";
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(20, 50, 69);
            this.pnlHeader.Controls.Add(this.lnkEditPersonInfo);
            this.pnlHeader.Controls.Add(this.lblSectionSubtitle);
            this.pnlHeader.Controls.Add(this.lblSectionTitle);
            this.pnlHeader.Controls.Add(this.picHeaderIcon);
            this.pnlHeader.Controls.Add(this.pnlHeaderAccent);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(874, 78);
            this.pnlHeader.TabIndex = 0;
            // 
            // lnkEditPersonInfo
            // 
            this.lnkEditPersonInfo.ActiveLinkColor = System.Drawing.Color.FromArgb(8, 101, 100);
            this.lnkEditPersonInfo.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lnkEditPersonInfo.AutoSize = true;
            this.lnkEditPersonInfo.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lnkEditPersonInfo.LinkColor = System.Drawing.Color.FromArgb(190, 240, 231);
            this.lnkEditPersonInfo.Location = new System.Drawing.Point(739, 27);
            this.lnkEditPersonInfo.ForeColor = System.Drawing.Color.FromArgb(190, 240, 231);
            this.lnkEditPersonInfo.Name = "lnkEditPersonInfo";
            this.lnkEditPersonInfo.Size = new System.Drawing.Size(116, 20);
            this.lnkEditPersonInfo.TabIndex = 3;
            this.lnkEditPersonInfo.TabStop = true;
            this.lnkEditPersonInfo.Text = "Edit Person Info";
            this.lnkEditPersonInfo.VisitedLinkColor = System.Drawing.Color.FromArgb(190, 240, 231);
            this.lnkEditPersonInfo.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lnkEditPersonInfo_LinkClicked);
            // 
            // lblSectionSubtitle
            // 
            this.lblSectionSubtitle.AutoSize = true;
            this.lblSectionSubtitle.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSectionSubtitle.ForeColor = System.Drawing.Color.FromArgb(196, 221, 228);
            this.lblSectionSubtitle.Location = new System.Drawing.Point(78, 43);
            this.lblSectionSubtitle.Name = "lblSectionSubtitle";
            this.lblSectionSubtitle.Size = new System.Drawing.Size(291, 20);
            this.lblSectionSubtitle.TabIndex = 2;
            this.lblSectionSubtitle.Text = "Personal and contact information overview";
            // 
            // lblSectionTitle
            // 
            this.lblSectionTitle.AutoSize = true;
            this.lblSectionTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 13.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSectionTitle.ForeColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.lblSectionTitle.Location = new System.Drawing.Point(75, 11);
            this.lblSectionTitle.Name = "lblSectionTitle";
            this.lblSectionTitle.Size = new System.Drawing.Size(204, 30);
            this.lblSectionTitle.TabIndex = 1;
            this.lblSectionTitle.Text = "Person Information";
            // 
            // picHeaderIcon
            // 
            this.picHeaderIcon.Image = global::WindowsForms_DVLD.Properties.Resources.ShowDetailsIconPerson;
            this.picHeaderIcon.Location = new System.Drawing.Point(18, 14);
            this.picHeaderIcon.Name = "picHeaderIcon";
            this.picHeaderIcon.Size = new System.Drawing.Size(44, 44);
            this.picHeaderIcon.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picHeaderIcon.TabIndex = 0;
            this.picHeaderIcon.TabStop = false;
            // 
            // pnlHeaderAccent
            // 
            this.pnlHeaderAccent.BackColor = System.Drawing.Color.FromArgb(14, 143, 137);
            this.pnlHeaderAccent.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlHeaderAccent.Location = new System.Drawing.Point(0, 75);
            this.pnlHeaderAccent.Name = "pnlHeaderAccent";
            this.pnlHeaderAccent.Size = new System.Drawing.Size(874, 3);
            this.pnlHeaderAccent.TabIndex = 4;
            // 
            // 
            // pnlPersonInfoRow128
            // 
            this.pnlPersonInfoRow128.BackColor = System.Drawing.Color.FromArgb(214, 229, 232);
            this.pnlPersonInfoRow128.Location = new System.Drawing.Point(24, 128);
            this.pnlPersonInfoRow128.Name = "pnlPersonInfoRow128";
            this.pnlPersonInfoRow128.Size = new System.Drawing.Size(642, 1);
            this.pnlPersonInfoRow128.TabIndex = 0;
            // 
            // pnlPersonInfoRow166
            // 
            this.pnlPersonInfoRow166.BackColor = System.Drawing.Color.FromArgb(214, 229, 232);
            this.pnlPersonInfoRow166.Location = new System.Drawing.Point(24, 166);
            this.pnlPersonInfoRow166.Name = "pnlPersonInfoRow166";
            this.pnlPersonInfoRow166.Size = new System.Drawing.Size(642, 1);
            this.pnlPersonInfoRow166.TabIndex = 0;
            // 
            // pnlPersonInfoRow204
            // 
            this.pnlPersonInfoRow204.BackColor = System.Drawing.Color.FromArgb(214, 229, 232);
            this.pnlPersonInfoRow204.Location = new System.Drawing.Point(24, 204);
            this.pnlPersonInfoRow204.Name = "pnlPersonInfoRow204";
            this.pnlPersonInfoRow204.Size = new System.Drawing.Size(642, 1);
            this.pnlPersonInfoRow204.TabIndex = 0;
            // 
            // pnlPersonInfoRow242
            // 
            this.pnlPersonInfoRow242.BackColor = System.Drawing.Color.FromArgb(214, 229, 232);
            this.pnlPersonInfoRow242.Location = new System.Drawing.Point(24, 242);
            this.pnlPersonInfoRow242.Name = "pnlPersonInfoRow242";
            this.pnlPersonInfoRow242.Size = new System.Drawing.Size(642, 1);
            this.pnlPersonInfoRow242.TabIndex = 0;
            // 
            // pnlPersonInfoRow280
            // 
            this.pnlPersonInfoRow280.BackColor = System.Drawing.Color.FromArgb(214, 229, 232);
            this.pnlPersonInfoRow280.Location = new System.Drawing.Point(24, 280);
            this.pnlPersonInfoRow280.Name = "pnlPersonInfoRow280";
            this.pnlPersonInfoRow280.Size = new System.Drawing.Size(642, 1);
            this.pnlPersonInfoRow280.TabIndex = 0;
            // ctrlPersonDetails
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(243, 248, 250);
            this.Controls.Add(this.pnlCard);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Name = "ctrlPersonDetails";
            this.Size = new System.Drawing.Size(900, 350);
            this.pnlCard.ResumeLayout(false);
            this.pnlCard.PerformLayout();
            this.pnlPhoto.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picPersonImage)).EndInit();
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picHeaderIcon)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlPersonInfoRow280;

        private System.Windows.Forms.Panel pnlPersonInfoRow242;

        private System.Windows.Forms.Panel pnlPersonInfoRow204;

        private System.Windows.Forms.Panel pnlPersonInfoRow166;

        private System.Windows.Forms.Panel pnlPersonInfoRow128;

        private System.Windows.Forms.Panel pnlCard;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Panel pnlHeaderAccent;
        private System.Windows.Forms.PictureBox picHeaderIcon;
        private System.Windows.Forms.Label lblSectionTitle;
        private System.Windows.Forms.Label lblSectionSubtitle;
        private System.Windows.Forms.LinkLabel lnkEditPersonInfo;
        private System.Windows.Forms.Label lblPersonIDCaption;
        private System.Windows.Forms.Label lblPersonIDValue;
        private System.Windows.Forms.Label lblNameCaption;
        private System.Windows.Forms.Label lblNameValue;
        private System.Windows.Forms.Label lblNationalNoCaption;
        private System.Windows.Forms.Label lblNationalNoValue;
        private System.Windows.Forms.Label lblGenderCaption;
        private System.Windows.Forms.Label lblGenderValue;
        private System.Windows.Forms.Label lblEmailCaption;
        private System.Windows.Forms.Label lblEmailValue;
        private System.Windows.Forms.Label lblAddressCaption;
        private System.Windows.Forms.Label lblAddressValue;
        private System.Windows.Forms.Label lblDateOfBirthCaption;
        private System.Windows.Forms.Label lblDateOfBirthValue;
        private System.Windows.Forms.Label lblPhoneCaption;
        private System.Windows.Forms.Label lblPhoneValue;
        private System.Windows.Forms.Label lblCountryCaption;
        private System.Windows.Forms.Label lblCountryValue;
        private System.Windows.Forms.Panel pnlDivider;
        private System.Windows.Forms.Panel pnlPhoto;
        private System.Windows.Forms.Label lblPhotoTitle;
        private System.Windows.Forms.PictureBox picPersonImage;
    }
}
