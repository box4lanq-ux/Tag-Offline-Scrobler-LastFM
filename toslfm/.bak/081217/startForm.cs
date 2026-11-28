
using System;
using System.Collections; 
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
//using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO;
using System.Xml;  // 081210 AZ
using System.Xml.Schema; // 081210 AZ
using System.Media;


namespace toslfm
{
  
    public partial class startForm : Form
    {
        public string settingsFilePatch;
        public string[] aName = new string[10];
        public string[] aValue = new string[10];
        public int elemI;

        public startForm()
        {
            InitializeComponent();

            settingsFilePatch = "c:\\toslfm.xml";
            elemI = 0;
        }

        TreeDirCont dirBrowse;
        mp3List mp3List;
        SettingsFile setFile=new SettingsFile();

        private void startForm_Load(object sender, EventArgs e)
        {
            
            dirBrowse = new TreeDirCont(DirBrowse);
           
            //--- Default values
            switch (System.Environment.MachineName)
            {
                case "ALX-0DE":
                    txtBoxUserID.Text = "Lanq";
                    txtBoxPatch.Text = "c:\\Documents and Settings\\Al\\Local Settings\\Application Data\\Last.fm\\Client\\";
                    break;

                case "AL-BBE":
                    txtBoxUserID.Text = "Lanq";
                    txtBoxPatch.Text = "d:\\Documents and Settings\\All\\Local Settings\\Application Data\\Last.fm\\Client\\";
                    break;

                case "BRUCE":
                    txtBoxUserID.Text = "WrBruce";
                    txtBoxPatch.Text = "c:\\Documents and Settings\\bruce\\Local Settings\\Application Data\\Last.fm\\Client\\";
                    break;
                default:
                    txtBoxUserID.Text = "User";
                    txtBoxPatch.Text = "c:\\";
                    break;
            }
            
            lastfmLink.Text = "http://www.last.fm/user/" + txtBoxUserID.Text;
            txtBoxStartFrom.Text = Convert.ToString(DateTime.Now);
            saveForm.Checked = true;
           
            formArr(false, true);  // заполнение массива значениями по умолчанию
            if (saveForm.Checked) formArr(true, false);  // restore previous form values from file
        }

        private void FormClosingEvents(object sender, FormClosingEventArgs e)
        {
            if (saveForm.Checked)
            {
                formArr(false, false);   //save values to file
            }
        }

        private void formArr(bool lReadValues, bool lDefault)
        {
            SettingsFile setFile = new SettingsFile(this);
            string[] aValueXML = new string[aValue.Length];

            if (lReadValues)
            {
                if (!lDefault)
                    // заполнение значений формы из файла настроек
                    aValueXML = setFile.ReadSettings(settingsFilePatch, aName);
                else
                    //defaults
                    for (int i = 0; i < aValue.Length - 1; ++i) aValueXML[i] = aValue[i];
                                
                txtBoxUserID.Text = aValueXML[0];
                txtBoxPatch.Text = aValueXML[1];
                lastfmLink.Text = aValueXML[2];
                txtBoxStartFrom.Text = aValueXML[3];
                lDefault = lDefault; //for debuger check point
            }
            
            if (!lReadValues) 
            {
                if (lDefault)   // запомниание значений по умолчанию
                {
                    // пока жесткая привязка к номеру п.п.
                    aName[0] = "txtBoxUserID";
                    aValue[0] = txtBoxUserID.Text;

                    aName[1] = "txtBoxPatch";
                    aValue[1] = txtBoxPatch.Text;

                    aName[2] = "lastfmLink";
                    aValue[2] = lastfmLink.Text;

                    aName[3] = "txtBoxStartFrom";
                    aValue[3] = txtBoxStartFrom.Text;
                } else 
                {
                    // пока жесткая привязка к номеру п.п.
                    aName[0] = "txtBoxUserID";
                    aValueXML[0] = txtBoxUserID.Text;

                    aName[1] = "txtBoxPatch";
                    aValueXML[1] = txtBoxPatch.Text;

                    aName[2] = "lastfmLink";
                    aValueXML[2] = lastfmLink.Text;

                    aName[3] = "txtBoxStartFrom";
                    aValueXML[3] = txtBoxStartFrom.Text;
                    // запись значений формы в файл настроек
                    setFile.WriteValues(settingsFilePatch, aName, aValue);                                    
                }
                    
            }
        }


        private void DirBrowse_BeforeExpand(object sender, TreeViewCancelEventArgs e)
        {
            DirBrowse.BeginUpdate();

            foreach (TreeNode node in e.Node.Nodes)
            {
                dirBrowse.GetDirs(node);
            }

            DirBrowse.EndUpdate();
        }

        private void DirBrowse_AfterSelect(object sender, TreeViewEventArgs e)
        {
            //string a = e.Node.FullPath;
            string dirRead = dirBrowse.SelectedDir;
            if (dirRead.Length != 0)
            {
                mp3List = new mp3List(mp3ListView, dirRead);
            }
        }

        private void DirBrowse_AfterCheck(object sender, TreeViewEventArgs e)
        {
            //if (DirBrowse== false)
            //{
            string dirRead = dirBrowse.SelectedDir;
            mp3List = new mp3List(mp3ListView, dirRead);
                mp3List.SelectAll(dirBrowse.SelectedDir);
            //}
        }

        private void mp3ListView_ItemCheck(object sender, ItemCheckEventArgs e)
        {
            string s = mp3List.SelectedFile;
            if (s.Length != 0)
            {
                
                MP3TagCont mp3 = new MP3TagCont(dirBrowse.SelectedDir + "\\" + s);
                s = "Artist: " + mp3.Artist;
                s += "\n\r" + "Song: " + mp3.Song;
                s += "\n\r" + "Album: " + mp3.Album;
                s += "\n\r" + "Comment: " + mp3.Comment;
                s += "\n\r" + "Genre: " + mp3.Genre;
                s += "\n\r" + "FileName: " + mp3.FileName;
                s += "\n\r" + "Path: " + mp3.FullPath;
                s += "\n\r" + "Ext: " + mp3.Extension;
                //MessageBox.Show(s);
            }

        }

        
        private void mp3ListView_ItemChecked(object sender, ItemCheckedEventArgs e)
        {
            //string s = mp3List.SelectedFile;
        }

        private void mp3ListView_Click(object sender, EventArgs e)
        {
            //string s = mp3List.SelectedFile;
        }

        private void mp3ListView_ItemActivate(object sender, EventArgs e)
        {
            //string s = mp3List.SelectedFile;
        }

        private void mp3ListView_ColumnClick(object sender, ColumnClickEventArgs e)
        {
            //string s = mp3List.SelectedFile;
        }

        private void mp3ListView_DoubleClick(object sender, EventArgs e)
        {
            //string s = mp3List.SelectedFile;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            
            if (txtBoxPatch.Text != "") 
            {
                
                LastFMXML expoXML=new LastFMXML(this);
                int indX = mp3ListView.CheckedItems.Count; 
                
                string[] fileP = new string[indX];
                indX = 0;
                foreach (ListViewItem lvi in mp3ListView.CheckedItems)
                {
                    fileP[indX] = dirBrowse.SelectedDir + "\\" + lvi.Text;
                    indX  +=1;
                }
                string paramPath;
                paramPath=txtBoxPatch.Text + txtBoxUserID.Text + @"_submissions.xml";
                
                expoXML.Export2XML(fileP, paramPath, txtBoxStartFrom.Text);

                MessageBox.Show(paramPath);
            }

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {
            //MP3TagCont[] mp = new MP3TagCont[ 2 ];
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void userID_Validate(object sender, EventArgs e)
        {
            if (txtBoxUserID.Text != "")
                lastfmLink.Text = "http://www.last.fm/user/" + txtBoxUserID.Text;
        }

        private void lastfmLink_Click(object sender, MouseEventArgs e)
        {
            // Navigate to a URL.
            System.Diagnostics.Process.Start(lastfmLink.Text);

        }

        private void buttonDefault_Click(object sender, EventArgs e)
        {
            formArr(true, true);  //default values
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            formArr(false, false);
        }

        private void buttonLoad_Click(object sender, EventArgs e)
        {
            formArr(true, false);
        }


    }
}
