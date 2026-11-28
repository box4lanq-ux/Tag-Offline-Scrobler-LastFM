using System;
using System.ComponentModel;
using System.Windows.Forms;
using System.IO;
using System.Diagnostics;
using Microsoft.Win32;
using toslfm.Settings;

namespace toslfm
{
  
    public partial class startForm : Form
    {
        public string ProjName;
        public string Version;
        public string settingsFilePatch;
        public SettingsFrameList listSettings = new SettingsFrameList();
        LastfmList lastFMlist=new LastfmList();
        public string ExportTimePrevious;
        public int TotalDuration;

        
        
        public startForm()   
        {       
            ProjName="Tag Offline Scrobbler for Last.FM";
            Version="20100907.1";
        
            InitializeComponent();                

        }

        TreeDirCont dirBrowse;
        mp3List mp3List;
        SettingsFile setFile=new SettingsFile();

        private void startForm_Load(object sender, EventArgs e)
        {

            UseWaitCursor = true;
            dirBrowse = new TreeDirCont(DirBrowse);
        
            ExportTimeTextBox.Text = Convert.ToString(DateTime.Now.Date.AddHours(2));
            saveForm.Checked = true;

            ///
            /// Determine the user's Windows environment and construct the expected path to Last.fm on the disk;
            /// if that path does not exist, default to the root of the C: drive.
            string homeDir = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData).ToString() + @"\Last.fm";

            if (!Directory.Exists(homeDir)) homeDir = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles).ToString();
            Directory.SetCurrentDirectory(homeDir);
            
            settingsFilePatch = homeDir+@"\toslfm.xml";
            txtSettingsPath.Text = settingsFilePatch;

            if (Directory.Exists(homeDir + @"\Client"))
            {
                txtBoxPatch.Text = homeDir + @"\Client";                
            }
            else MessageBox.Show("Not found: \n" + homeDir + @"\Client", ProjName);
            
            // end. get settings file path start

            
            CreateArray();
            
            LoadSavedVal();
            
            
            lastFMlist = new LastfmList(ResultToXml);

            //others elements
            progrBar.Visible = false; 
            UseWaitCursor = false;

            VersionLabel.Text = Version;
            newFile.Checked = YnCreateNew.Checked;
            lastfmLink.Text = "http://www.last.fm/user/" + txtBoxUserID.Text;
            
            ///проверкa на запущенный Last.FM
            #region Check_LastFM_Scrobbler
            int nFound;
            nFound = 0;

            foreach (Process thisproc in Process.GetProcessesByName("LastFM"))
            {
                nFound++;
            }

            if (nFound > 0)
            {
                if (MessageBox.Show("Last.FM Scrobbler is running. Close this process ?"
                    , ProjName, MessageBoxButtons.YesNo, MessageBoxIcon.Question
                    , MessageBoxDefaultButton.Button1) == DialogResult.Yes)
                {
                    LastFmKill();

                };
            }
            #endregion

            //--statusLabel
            this.tabPage1.Controls.Add(stLabel);
            stLabel.AutoSize = true;
            stLabel.Location = new System.Drawing.Point(9, 467);
            stLabel.Name = "stLabel";
            stLabel.Size = new System.Drawing.Size(41, 13);
            stLabel.TabIndex = 53;
            stLabel.Text = "";

            //-- subDirs CheckBox
            this.tabPage1.Controls.Add(subdirCheckBox);
            subdirCheckBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            subdirCheckBox.AutoSize = true;
            subdirCheckBox.Location = new System.Drawing.Point(7, 445);
            subdirCheckBox.Name = "subdirCheckBox";
            subdirCheckBox.Size = new System.Drawing.Size(185, 17);
            subdirCheckBox.TabIndex = 52;
            subdirCheckBox.Text = "Include subdirectories";
            subdirCheckBox.UseVisualStyleBackColor = true;
            subdirCheckBox.Checked = true;
        }

        static Label stLabel=new Label();
        static CheckBox subdirCheckBox=new CheckBox();

        private void FormClosingEvents(object sender, FormClosingEventArgs e)
        {
            if (saveForm.Checked)
            {
                UseWaitCursor = true;
                CreateArray();
                setFile.WriteValues(settingsFilePatch, listSettings);
                UseWaitCursor = false;
            }
        }

        //Create array
        private void CreateArray()
        {
            listSettings["txtBoxUserID"]=txtBoxUserID.Text;
            listSettings["txtBoxPatch"] = txtBoxPatch.Text;
            listSettings["lastfmLink"] = lastfmLink.Text;
            listSettings["txtBoxStartFrom"] = ExportTimeTextBox.Text;
            listSettings["saveForm.Checked"] = Convert.ToString(saveForm.Checked);
            listSettings["txtLastPath"] = dirBrowse.SelectedDir;
            listSettings["cmbStartTime"] = cmbStartTime.Text;
            listSettings["txtStandartTime"] = txtStandartTime.Text;
            listSettings["cmbLanguage"] = cmbLanguage.Text;
            listSettings["YnCreateNew"] = Convert.ToString(YnCreateNew.Checked);
            listSettings["YnGoToLastDir"] = Convert.ToString(YnGoToLastDir.Checked);
            listSettings["ExportCleanCheckBox"] = Convert.ToString(ExportCleanCheckBox.Checked);
            listSettings["LastExportTime"] = LastExportTime.Text;  // it is changed after clicking Export
        }

        private void InitFormValues(SettingsFrameList listSettings)
        {
            YnGoToLastDir.Checked = Convert.ToBoolean(listSettings["YnGoToLastDir"]!="" ? listSettings["YnGoToLastDir"] : "False");
            txtBoxUserID.Text = listSettings["txtBoxUserID"];
            txtBoxPatch.Text = listSettings["txtBoxPatch"];
            lastfmLink.Text = listSettings["lastfmLink"];
            cmbStartTime.Text = listSettings["cmbStartTime"];
            txtStandartTime.Text = listSettings["txtStandartTime"];
            if (txtStandartTime.Text == "") txtStandartTime.Text = "00:00";
            if (cmbStartTime.Text == "today, current time")
            {
                ExportTimeTextBox.Text = Convert.ToString(DateTime.Now);
            }
            else if (cmbStartTime.Text == "today, standart time")
            {
                var dt = new DateTime();
                dt = DateTime.Now;
                try  
                {
                    if (tabPage2.Text.Length != 0)
                    {
                        string hour = txtStandartTime.Text.Substring(0, 2);
                        string min = txtStandartTime.Text.Substring(3);
                        dt = new DateTime(dt.Year, dt.Month, dt.Day, int.Parse(hour), int.Parse(min), 0);
                    }
                    else
                    {
                        dt = new DateTime(dt.Year, dt.Month, dt.Day, 0, 0, 0);
                    }

                    ExportTimeTextBox.Text = Convert.ToString(dt);
                }
                catch
                { }

            }
            else
            {
                ExportTimeTextBox.Text = listSettings["txtBoxStartFrom"];
            }
            saveForm.Checked = Convert.ToBoolean(listSettings["saveForm.Checked"]);
            if (listSettings["YnGoToLastDir"] == "True")
            {
                dirBrowse.ExpandPath(listSettings["txtLastPath"]);
            }
            txtSettingsPath.Text = settingsFilePatch;
            
            cmbLanguage.Text = listSettings["cmbLanguage"];
            YnCreateNew.Checked = Convert.ToBoolean(listSettings["YnCreateNew"]!="" ? listSettings["YnCreateNew"] : "False");
            newFile.Checked = Convert.ToBoolean(listSettings["YnCreateNew"] != "" ? listSettings["YnCreateNew"] : "False");
            ExportCleanCheckBox.Checked = Convert.ToBoolean(listSettings["ExportCleanCheckBox"] != "" ? listSettings["ExportCleanCheckBox"] : "False");
            ExportTimeDefaultTime.Text = txtStandartTime.Text;
            ExportTimePrevious=ExportTimeTextBox.Text;
            if (listSettings["LastExportTime"] == "") LastExportTime.Visible = false;
            else LastExportTime.Text = listSettings["LastExportTime"];

            
        }
        private void LoadSavedVal()
        {
            //read from file
            listSettings = setFile.ReadSettings(settingsFilePatch);

            if (listSettings.GetElements("saveForm.Checked") == "True") { InitFormValues(listSettings); } 

        }

        private void DirBrowse_BeforeExpand(object sender, TreeViewCancelEventArgs e)
        {
            DirBrowse.BeginUpdate();

            foreach (TreeNode node in e.Node.Nodes)
            {
                try
                {
                    dirBrowse.GetDirs(node);
                }
                catch
                {
                    MessageBox.Show("Access denied to: \n" + node.FullPath, ProjName);
                }
            }

            DirBrowse.EndUpdate();
        }

        private void DirBrowse_AfterSelect(object sender, TreeViewEventArgs e)
        {
            string dirRead = dirBrowse.SelectedDir;
            if (dirRead.Length != 0)
            {
                foreach (ListViewItem lvis in mp3ListView.Items)
                {
                    mp3ListView.Items.Remove(lvis);
                }
                mp3List = new mp3List(mp3ListView, dirRead,true);
                mp3ListView.CheckBoxes=true;
            }
        }

        private bool _manualMode = true;
        private void DirBrowse_AfterCheck(object sender, TreeViewEventArgs e)
        {
            string dirRead = dirBrowse.SelectedDir;
            foreach (ListViewItem lvis in mp3ListView.Items)
            {
                mp3ListView.Items.Remove(lvis);
            }

            mp3List = new mp3List(mp3ListView, dirRead,true);


            // only check files with valid tags
            _manualMode = false;
            for (int i = 0; i < mp3ListView.Items.Count; i++)
            {
                mp3ListView.Items[i].Checked = mp3CanBeChecked(mp3ListView.Items[i].Text);
                
            }
            _manualMode = true;
            
        }

        private void mp3ListView_ItemChecked(object sender, ItemCheckedEventArgs e)
        {
            // to be implemented
        }

        private bool mp3CanBeChecked(string mp)
        {

            var mp3 = new MP3TagCont(mp, listSettings["cmbLanguage"]);
            if(string.IsNullOrEmpty(mp3.Song) || string.IsNullOrEmpty(mp3.Artist)) return false;
            return true;
        }

        private void mp3ListView_ItemCheck(object sender, ItemCheckEventArgs e)
        {
            // to be implemented
        }




        private void mp3ListView_Click(object sender, EventArgs e)
        {
            // to be implemented
        }

        private void mp3ListView_ItemActivate(object sender, EventArgs e)
        {
            // to be implemented
        }

        private void mp3ListView_ColumnClick(object sender, ColumnClickEventArgs e)
        {
            // to be implemented
        }

        private void mp3ListView_DoubleClick(object sender, EventArgs e)
        {
            // to be implemented
        }

     
        public void ProgressBarUpdate(int curr, int max, int part)
        {
            int val;
            val = curr * (100 - part) / max;
            progrBar.Value = val;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Application.Exit(); 
        }

        private void NowButton_Click(object sender, EventArgs e)
        {
            //Default Time Button
            try
            {
                var dt = new DateTime();
                dt = Convert.ToDateTime(ExportTimeTextBox.Text);
                string hour = txtStandartTime.Text.Substring(0, 2);
                string min = txtStandartTime.Text.Substring(3);

                dt = new DateTime(dt.Year, dt.Month, dt.Day, int.Parse(hour), int.Parse(min), 0);
                ExportTimeTextBox.Text = Convert.ToString(dt);
                ExportTimeTextBox.Focus();
            }
            catch
            {
                MessageBox.Show("Invalid Date or Time!", ProjName, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
           
         
        }

        private void StartLastFM_Click(object sender, EventArgs e)
        {
            //get programm path
            string exePath;
            string progPath64 = Environment.GetEnvironmentVariable("ProgramFiles(x86)");
            string progPath = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles);
            if (!string.IsNullOrEmpty(progPath64))
                exePath = progPath64 + "\\Last.fm\\LastFM.exe"; // default value
            else
                exePath = progPath + "\\Last.fm\\LastFM.exe";
            try
            {
                RegistryKey pKey = Registry.LocalMachine;
                pKey = pKey.OpenSubKey(@"SOFTWARE\Last.fm\Client", true);
                exePath = pKey.GetValue(@"Path").ToString();
            }
            catch { }

            //Start application
            try
            {
                Process MyProc = new Process();
                MyProc.StartInfo.FileName = exePath;
                MyProc.Start();
            }
            catch { MessageBox.Show("Unable to open: \n" + exePath, ProjName); }

        }

        private void EndLastFM_Click(object sender, EventArgs e)
        {
            LastFmKill();
        }

        private void CurrentVersion_Click(object sender, EventArgs e)
        {
            // to be implemented
        }

        private void PutMP3_Click(object sender, EventArgs e)
        {
            progrBar.Visible = true; 
            UseWaitCursor = true;
            int totSec; 
            totSec = 0;
            var expoXML = new LastFMXML(this);

            if (txtBoxPatch.Text != "")
            {
                int indX = mp3ListView.CheckedItems.Count;

                ResultToXml.BeginUpdate();

                foreach (ListViewItem lvi in mp3ListView.CheckedItems)
                {
                    lastFMlist.addItem(lvi.Text, dirBrowse.SelectedDir);
                    lvi.Checked = false;

                    totSec += expoXML.SongDurationCalc(lvi.Text, 192);
                    
                }

                ResultToXml.EndUpdate();
                ExportTimeLabelRefresh(totSec);
                
                progrBar.Visible = false;  
                UseWaitCursor = false; 
   
            }
        }

        private void ClearMP3_Click(object sender, EventArgs e)
        {
            lastFMlist.removeItem();
        }

        private void ExportOneList_Click(object sender, EventArgs e)
        {
    
            
            // проверка на пустой список для експорта
            if (lastFMlist.Lenght != 0)
            {
                progrBar.Visible = true;
                UseWaitCursor = true; 
                if (txtBoxPatch.Text != "")
                {

                    var expoXML = new LastFMXML(this);
                    int indX = lastFMlist.Lenght;

                    string[] fileP = new string[indX];
                    indX = 0;
                    foreach (ListViewItem lvi in ResultToXml.Items)
                    {                    
                        fileP[indX] = lvi.Text;
                        indX += 1;
                        ProgressBarUpdate(indX, fileP.Length, 50); 
                    }
                    string paramPath;
                    paramPath = txtBoxPatch.Text + @"\" + txtBoxUserID.Text + @"_submissions.xml";

                    expoXML.Export2XML(fileP, paramPath, ExportTimeTextBox.Text, listSettings["cmbLanguage"]);

                    progrBar.Visible = false;
                    UseWaitCursor = false;
                    if (ExportCleanCheckBox.Checked) lastFMlist.initLastfmList();

                    LastExportTime.Text = ExportTimeTextBox.Text;

                    MessageBox.Show(paramPath, ProjName);
                }
            }
        }

        

        private void LastFmKill()
        {
            try
            {
                // kill all processes with a given name:
                foreach (Process thisproc in Process.GetProcessesByName("LastFM"))
                {
                    // If you can’t just close it, then kill it!
                    if (!thisproc.CloseMainWindow())
                    {
                        thisproc.Kill();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), ProjName);
            }
        }

        private void startForm_Shown(object sender, EventArgs e)
        {
            ActiveForm.Text = ProjName;
            DirBrowse.Focus();
        }
        
        private void txtStandartTime_Validating(object sender, CancelEventArgs e)
        {
            try
            {
                var td = DateTime.Parse(txtStandartTime.Text);
                ExportTimeDefaultTime.Text = txtStandartTime.Text;
            }
            catch
            {
                MessageBox.Show("Invalid time !", ProjName, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearAllMP3Button_Click(object sender, EventArgs e)
        {
            lastFMlist.initLastfmList();
        }

        private void datePlus_MouseUp(object sender, MouseEventArgs m)
        {
            int h = 0;
            if (m.Button == MouseButtons.Right) h = 1;
            if (m.Button == MouseButtons.Left) h = -1;
            ExportTimeTextBox.Text =
                Convert.ToString(Convert.ToDateTime(ExportTimeTextBox.Text).AddHours(h));
        }

        private void ExportTimeTextBox_Validating(object sender, CancelEventArgs e)
        {

            try
            {
                var dt = new DateTime();
                dt = Convert.ToDateTime(ExportTimeTextBox.Text);
                ExportTimePrevious = ExportTimeTextBox.Text;
                
            }
            catch
            {

                DialogResult b = MessageBox.Show("Invalid Date!" +
                                                 "\n Press Enter for return to Previous value."
                                                 , ProjName, MessageBoxButtons.OKCancel, MessageBoxIcon.Error);
                if (b == DialogResult.Cancel) ExportTimeTextBox.Text = ExportTimePrevious;
                else ExportTimeTextBox.Focus(); 
                    
            }

        }

        private void ExportTimeCurrentButton_Click(object sender, EventArgs e)
        {
            ExportTimeTextBox.Text = Convert.ToString(DateTime.Now);
            ExportTimeTextBox.Focus();
        }

        
        public int ExportTimeLabelRefresh(int Duration)
        {
            DateTime de, ds;
            int nH, nM, nS;
            

            try
            {
                TotalDuration += Duration;
                if (TotalDuration != 0)
                {
                    nH = TotalDuration % (60 * 60);
                    nM = (TotalDuration - nH * 60 * 60) % 60;
                    nS = TotalDuration - nH * 60 * 60 - nM * 60;

                    ExpEstStart.Text = "Time Start: " + ExportTimeTextBox.Text;
                    ds = Convert.ToDateTime(ExportTimeTextBox.Text);
                    de = ds.AddSeconds(TotalDuration);
                    ExpEstEnd.Text = "Time End:  " + Convert.ToString(de);
                    ExpEstDuration.Text = "Total Duration: " + Convert.ToString(de-ds);

                    if (de > DateTime.Now)
                    {
                        ExpEstEnd.ForeColor = System.Drawing.Color.Red;
                        ExportOneList.Enabled = false;
                    }
                    else
                    {
                        ExpEstEnd.ForeColor = System.Drawing.Color.Black;
                        ExportOneList.Enabled = true;
                    }

                    ExpEstDuration.Visible = true;
                    ExpEstEnd.Visible = true;
                    ExpEstStart.Visible = true;
                }
                else
                {
                    ExpEstDuration.Visible = false;
                    ExpEstEnd.Visible = false;
                    ExpEstStart.Visible = false;
                }

            }
            catch { MessageBox.Show("Unknown error during end time calculation", ProjName, MessageBoxButtons.OK, MessageBoxIcon.Error); }
            return 0;
        }

        private void ExportTimeTextBox_TextChanged(object sender, EventArgs e)
        {
            ExportTimeLabelRefresh(0);
        }

        private void ExportTimeCalcButton_Click(object sender, EventArgs e)
        {
            if (TotalDuration != 0)
                ExportTimeTextBox.Text = Convert.ToString(DateTime.Now.AddSeconds(-1*TotalDuration - 600));
            ExportTimeTextBox.Focus();
        }

        private void richTextBox2_TextChanged(object sender, EventArgs e)
        {
            // to be implemented
        }

        private void ResultToXml_SelectedIndexChanged(object sender, EventArgs e)
        {
            // to be implemented
        }

        private void cmbStartTime_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtStandartTime.Enabled = cmbStartTime.Text == "today, standart time";
        }

        static public void SetStatusLabel(string val)
        {
            stLabel.Text = val;
        }
        static public bool IncludeSubDirs
        {

            get
            {
                return subdirCheckBox.Checked;
            }
            set { subdirCheckBox.Checked = value; }

        }

  
    }
}
