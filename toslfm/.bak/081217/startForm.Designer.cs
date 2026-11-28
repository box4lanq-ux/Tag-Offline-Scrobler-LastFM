namespace toslfm
{
    partial class startForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(startForm));
            this.DirBrowse = new System.Windows.Forms.TreeView();
            this.iconsDir = new System.Windows.Forms.ImageList(this.components);
            this.mp3ListView = new System.Windows.Forms.ListView();
            this.fileName = new System.Windows.Forms.ColumnHeader();
            this.button1 = new System.Windows.Forms.Button();
            this.txtBoxUserID = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txtBoxStartFrom = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtBoxPatch = new System.Windows.Forms.TextBox();
            this.lastfmLink = new System.Windows.Forms.LinkLabel();
            this.newFile = new System.Windows.Forms.CheckBox();
            this.saveForm = new System.Windows.Forms.CheckBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.buttonDefault = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // DirBrowse
            // 
            this.DirBrowse.CheckBoxes = true;
            this.DirBrowse.ImageIndex = 0;
            this.DirBrowse.ImageList = this.iconsDir;
            this.DirBrowse.Location = new System.Drawing.Point(21, 20);
            this.DirBrowse.Name = "DirBrowse";
            this.DirBrowse.SelectedImageIndex = 0;
            this.DirBrowse.Size = new System.Drawing.Size(223, 344);
            this.DirBrowse.TabIndex = 0;
            this.DirBrowse.AfterCheck += new System.Windows.Forms.TreeViewEventHandler(this.DirBrowse_AfterCheck);
            this.DirBrowse.BeforeExpand += new System.Windows.Forms.TreeViewCancelEventHandler(this.DirBrowse_BeforeExpand);
            this.DirBrowse.AfterSelect += new System.Windows.Forms.TreeViewEventHandler(this.DirBrowse_AfterSelect);
            // 
            // iconsDir
            // 
            this.iconsDir.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("iconsDir.ImageStream")));
            this.iconsDir.TransparentColor = System.Drawing.Color.Transparent;
            this.iconsDir.Images.SetKeyName(0, "cd.bmp");
            this.iconsDir.Images.SetKeyName(1, "CD.png");
            this.iconsDir.Images.SetKeyName(2, "Folder_Closed.png");
            this.iconsDir.Images.SetKeyName(3, "Hard_Drive.png");
            this.iconsDir.Images.SetKeyName(4, "Computer.png");
            // 
            // mp3ListView
            // 
            this.mp3ListView.CheckBoxes = true;
            this.mp3ListView.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.fileName});
            this.mp3ListView.Location = new System.Drawing.Point(260, 20);
            this.mp3ListView.MultiSelect = false;
            this.mp3ListView.Name = "mp3ListView";
            this.mp3ListView.Size = new System.Drawing.Size(205, 343);
            this.mp3ListView.Sorting = System.Windows.Forms.SortOrder.Ascending;
            this.mp3ListView.TabIndex = 1;
            this.mp3ListView.UseCompatibleStateImageBehavior = false;
            this.mp3ListView.View = System.Windows.Forms.View.Details;
            this.mp3ListView.ItemActivate += new System.EventHandler(this.mp3ListView_ItemActivate);
            this.mp3ListView.ItemChecked += new System.Windows.Forms.ItemCheckedEventHandler(this.mp3ListView_ItemChecked);
            this.mp3ListView.DoubleClick += new System.EventHandler(this.mp3ListView_DoubleClick);
            this.mp3ListView.ItemCheck += new System.Windows.Forms.ItemCheckEventHandler(this.mp3ListView_ItemCheck);
            this.mp3ListView.ColumnClick += new System.Windows.Forms.ColumnClickEventHandler(this.mp3ListView_ColumnClick);
            this.mp3ListView.Click += new System.EventHandler(this.mp3ListView_Click);
            // 
            // fileName
            // 
            this.fileName.Text = "Name";
            this.fileName.Width = 180;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(493, 42);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(74, 23);
            this.button1.TabIndex = 2;
            this.button1.Text = "Export";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // txtBoxUserID
            // 
            this.txtBoxUserID.Location = new System.Drawing.Point(551, 78);
            this.txtBoxUserID.Name = "txtBoxUserID";
            this.txtBoxUserID.Size = new System.Drawing.Size(118, 20);
            this.txtBoxUserID.TabIndex = 3;
            this.txtBoxUserID.Validated += new System.EventHandler(this.userID_Validate);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(490, 81);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(55, 13);
            this.label1.TabIndex = 4;
            this.label1.Text = "Last.fm ID";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(490, 119);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(55, 13);
            this.label2.TabIndex = 6;
            this.label2.Text = "Start From";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // txtBoxStartFrom
            // 
            this.txtBoxStartFrom.Location = new System.Drawing.Point(551, 116);
            this.txtBoxStartFrom.Name = "txtBoxStartFrom";
            this.txtBoxStartFrom.Size = new System.Drawing.Size(118, 20);
            this.txtBoxStartFrom.TabIndex = 5;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(490, 156);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(59, 13);
            this.label3.TabIndex = 8;
            this.label3.Text = "XML patch";
            // 
            // txtBoxPatch
            // 
            this.txtBoxPatch.Location = new System.Drawing.Point(551, 153);
            this.txtBoxPatch.Name = "txtBoxPatch";
            this.txtBoxPatch.Size = new System.Drawing.Size(225, 20);
            this.txtBoxPatch.TabIndex = 7;
            // 
            // lastfmLink
            // 
            this.lastfmLink.AutoSize = true;
            this.lastfmLink.Location = new System.Drawing.Point(685, 78);
            this.lastfmLink.Name = "lastfmLink";
            this.lastfmLink.Size = new System.Drawing.Size(55, 13);
            this.lastfmLink.TabIndex = 9;
            this.lastfmLink.TabStop = true;
            this.lastfmLink.Text = "linkLabel1";
            this.lastfmLink.MouseClick += new System.Windows.Forms.MouseEventHandler(this.lastfmLink_Click);
            // 
            // newFile
            // 
            this.newFile.AutoSize = true;
            this.newFile.Location = new System.Drawing.Point(494, 196);
            this.newFile.Name = "newFile";
            this.newFile.Size = new System.Drawing.Size(175, 17);
            this.newFile.TabIndex = 13;
            this.newFile.Text = "create a new export file (last.fm)";
            this.newFile.UseVisualStyleBackColor = true;
            // 
            // saveForm
            // 
            this.saveForm.AutoSize = true;
            this.saveForm.Location = new System.Drawing.Point(18, 28);
            this.saveForm.Name = "saveForm";
            this.saveForm.Size = new System.Drawing.Size(156, 17);
            this.saveForm.TabIndex = 14;
            this.saveForm.Text = "Automaticaly Save/Restore";
            this.saveForm.UseVisualStyleBackColor = true;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.buttonDefault);
            this.groupBox1.Controls.Add(this.saveForm);
            this.groupBox1.Location = new System.Drawing.Point(499, 219);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(192, 99);
            this.groupBox1.TabIndex = 15;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Form values";
            // 
            // buttonDefault
            // 
            this.buttonDefault.Location = new System.Drawing.Point(18, 60);
            this.buttonDefault.Name = "buttonDefault";
            this.buttonDefault.Size = new System.Drawing.Size(152, 27);
            this.buttonDefault.TabIndex = 15;
            this.buttonDefault.Text = "Restore Defaults";
            this.buttonDefault.UseVisualStyleBackColor = true;
            this.buttonDefault.Click += new System.EventHandler(this.buttonDefault_Click);
            // 
            // startForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(788, 409);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.newFile);
            this.Controls.Add(this.lastfmLink);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txtBoxPatch);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtBoxStartFrom);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtBoxUserID);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.mp3ListView);
            this.Controls.Add(this.DirBrowse);
            this.Name = "startForm";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.startForm_Load);
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FormClosingEvents);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TreeView DirBrowse;
        public System.Windows.Forms.ImageList iconsDir;
        private System.Windows.Forms.ListView mp3ListView;
        private System.Windows.Forms.ColumnHeader fileName;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.TextBox txtBoxUserID;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtBoxStartFrom;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtBoxPatch;
        private System.Windows.Forms.LinkLabel lastfmLink;
        private System.Windows.Forms.CheckBox newFile;
        private System.Windows.Forms.CheckBox saveForm;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button buttonDefault;


        public string TxtBoxStartFrom
        {
            set { txtBoxStartFrom.Text = value; }
            get { return txtBoxStartFrom.Text; }
        }
    
        public bool  NewFile
        {
            //get { return(newFile.Text) }
            get { return (newFile.Checked); }
        }

    }
}

