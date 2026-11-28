using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
using System.Windows.Forms;

namespace toslfm
{
    class mp3List
    {
        private ListView mp3ListForm; 
        protected int lenght = 0;
        protected string fPath="";

        public mp3List()
        {   
        }

        
        //----------------------------------------------------------------------
        public int Lenght
        {    // number of elements in the list
            get
            {
                return (lenght);
            }
        }
        //----------------------------------------------------------------------
        public string Path
        {
            get { return (fPath); }
        }
        //----------------------------------------------------------------------
        public void mp3ListOld(ListView _mp3ListForm, string curDir)
        {
            mp3ListForm = _mp3ListForm;

            string[] dirs = Directory.GetDirectories(curDir);

            // first, we remove all previous elements from the list
            foreach (ListViewItem lvis in mp3ListForm.Items)
            {
                mp3ListForm.Items.Remove(lvis);
            }

            foreach (var dir in dirs)
            {
                InitMP3List(dir);
            }            
        }

        public mp3List(ListView ListForm, string curDir, bool isFirst)
        {
            mp3ListForm = ListForm;
            DirsRead(mp3ListForm, curDir, isFirst);
        }

        private void DirsRead(ListView mp3ListForm, string curDir, bool isFirst)
        {
            
            startForm.SetStatusLabel("Processing " + curDir);
            

            InitMP3List(curDir);
            //count1.
            //TODO: show count in MP3 list
            if (startForm.IncludeSubDirs)
            {
                string[] dirs = Directory.GetDirectories(curDir);
                foreach (var dir in dirs)
                {  
                    DirsRead(mp3ListForm, dir, false);
                }
            }
            startForm.SetStatusLabel("");
        }
        //------------------------------
        private int InitMP3List(string direct)
        {
            // adding new ones
            FileInfo[] fileArray;
            int fileCount=0;

            try
            {
                DirectoryInfo di = new DirectoryInfo(direct);
                fileArray=di.GetFiles("*.mp3");
            }
            catch
            {
               return(-1);
            }

            foreach(FileInfo fi in fileArray)
            {
                ListViewItem lvi = new ListViewItem(fi.Name);
                lvi.SubItems.Add(direct+"\\"+ fi.Name);
                mp3ListForm.Items.Add(direct + "\\" + fi.Name);
                
                fileCount+=1;
            }
            

            this.lenght = fileCount;    // It might not be quite right — there could be accumulated files.
            this.fPath = direct;
            return(fileCount);
        }
        //----------------------------------------------------------------------
        public virtual void SelectAll(string direct, bool YN)
        {   // select all items in the list
            foreach (ListViewItem lvi in mp3ListForm.Items)
            {
                lvi.Checked = YN;
            }
        }
        //----------------------------------------------------------------------
        public virtual string SelectedFile
        {   // we get the element on which the cursor is positioned
            get
            {
                ListView.SelectedIndexCollection indexes = this.mp3ListForm.SelectedIndices;
                string nameSelected = "";
                foreach (int index in indexes)
                {
                    nameSelected= this.mp3ListForm.Items[index].SubItems[1].Text;
                }
                return (nameSelected);
            }
        }
    }
}
