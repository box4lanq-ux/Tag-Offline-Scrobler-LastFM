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
        ListView mp3ListForm;
        protected int lenght = 0;

        public mp3List()
        {
        }

        public mp3List(ListView _mp3ListForm, string curDir)
        {
            mp3ListForm = _mp3ListForm;
            InitMP3List(curDir);
        }
        //----------------------------------------------------------------------
        public int Lenght
        {    // количество элементов в списке - пока не знаю зачем
            get
            {
                return (lenght);
            }
        }
        //----------------------------------------------------------------------
        private int InitMP3List(string direct)
        {
            mp3ListForm.BeginUpdate();

            // сначала удаляем все предыдущие элементы в списке
            foreach (ListViewItem lvis in mp3ListForm.Items)
            {
                mp3ListForm.Items.Remove(lvis);
            }

            // добавляем новые
            FileInfo[] fileArray;
            int fileCount=0;

            DirectoryInfo di = new DirectoryInfo(direct);
            try
            {
                fileArray=di.GetFiles("*.mp3");
            }
            catch
            {
                return(-1);
            }

            foreach(FileInfo fi in fileArray)
            {
                ListViewItem lvi = new ListViewItem(fi.Name);
                lvi.SubItems.Add(fi.Name);
                mp3ListForm.Items.Add(lvi);

                fileCount=+1;
            }
            mp3ListForm.EndUpdate();

            this.lenght = fileCount;    // может будет неправильно - может будут накопленные файлы
            return(fileCount);
        }
        //----------------------------------------------------------------------
        public virtual void SelectAll(string direct)
        {   // выделяем все элементы в списке
            foreach(ListViewItem lvi in mp3ListForm.Items)
            {
                lvi.Checked = true;
            }
        }
        //----------------------------------------------------------------------
        public virtual string SelectedFile
        {   // получаем элемент, на котором стоит курсор
            get
            {
                ListView.SelectedIndexCollection indexes = this.mp3ListForm.SelectedIndices;
                string nameSelected = "";
                foreach (int index in indexes)
                {
                    nameSelected= this.mp3ListForm.Items[index].SubItems[1].Text;
                }
                return (nameSelected);
                //return (mp3ListForm);
            }
        }
    }
}
