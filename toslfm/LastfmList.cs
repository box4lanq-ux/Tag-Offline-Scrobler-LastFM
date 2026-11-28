using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
using System.Windows.Forms;

namespace toslfm
{
    

    class LastfmList
    {
        //
        // A class for working with a form element (a list)
        //

        ListView LastfmListForm;
        protected int lenght = 0;

        public LastfmList()
        {
        }   

        public LastfmList(ListView _list)
        {
            LastfmListForm = _list;
            initLastfmList();
        }

        public int Lenght
        {
            get
            {
                return (lenght);
            }
        }

        public void initLastfmList()
        {
            LastfmListForm.BeginUpdate();

            foreach (ListViewItem lvis in LastfmListForm.Items)
            {
                LastfmListForm.Items.Remove(lvis);
            }
            LastfmListForm.EndUpdate();

            lenght = 0;
        }

        public void addItem(string name, string path)
        {
            ListViewItem lvi = new ListViewItem(name);
            lvi.SubItems.Add(path);
            LastfmListForm.Items.Add(lvi);
            lenght += 1;
        }

        public void removeItem()
        {
            LastfmListForm.BeginUpdate();

            foreach (ListViewItem lvis in LastfmListForm.SelectedItems)
            {
                LastfmListForm.Items.Remove(lvis);
                lenght -= 1;
            }
            LastfmListForm.EndUpdate();

            
        }
    }
}
