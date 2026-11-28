using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace toslfm.Settings
{
    public class SettingsFrameList //: IEnumerable<SettingsFrame>
    {
        //
        //  класс список настроек. заносятся 2 поля name & value
        //

        public SettingsFrameList()
        {
        }

        //
        private List<SettingsFrame> sfl = new List<SettingsFrame>();

        public void Add(SettingsFrame sf)
        {
            sfl.Add(sf);
        }

        public string GetElements(string name)
        {
            string aValue = "";

            foreach (SettingsFrame st in sfl)
            {
                if (st.Name == name)
                {
                    aValue = st.Value;
                }
            }
            return (aValue);
        }

        public void SetElements()
        { }

        //  Метод доступа/сохраниения строчки настройки. Доступ по имени настройки 
        public string this[string name]
        {
            get
            {
                string aValue = "";

                foreach (SettingsFrame st in sfl)
                {
                    if (st.Name == name)
                    {
                        aValue = st.Value;
                    }
                }
                return (aValue);
            }
            set
            {
                bool ynHaveName = true;
                foreach (SettingsFrame st in sfl)
                {
                    if (st.Name == name)
                    {
                        st.Value = value;
                        ynHaveName = false;
                    }
                }
                if (ynHaveName)
                {
                    SettingsFrame sf = new SettingsFrame(name,"");
                    sfl.Add(sf);
                }
            }
        }

        //  Метод доступа/сохраниения строчки настройки. Доступ по индексу настройки (правда не понятно как его узнать)
        public string this[int ndx]
        {
            get
            {
                return (sfl[ndx].Value);
            }
            set
            {
                sfl[ndx].Value = value;
            }
        }

        public List<SettingsFrame> GetSettingList()
        {
            return (sfl);
        }

        /*IEnumerator<SettingsFrame> IEnumerable.GetEnumerator()
        {
            return new SettingsFrameListEnum(sfl);
        }*/

    }

    /*public class SettingsFrameListEnum : IEnumerator<SettingsFrame>
    {
        private List<SettingsFrame> _sfl = new List<SettingsFrame>();

        // Enumerators are positioned before the first element
        // until the first MoveNext() call.
        int position = -1;

        public SettingsFrameListEnum(List<SettingsFrame> list)
        {
            _sfl = list;
        }

        public bool MoveNext()
        {
            position++;
            return (position < _sfl.Length);
        }

        public void Reset()
        {
            position = -1;
        }

        public object Current
        {
            get
            {
                try
                {
                    return _sfl[position];
                }
                catch (IndexOutOfRangeException)
                {
                    throw new InvalidOperationException();
                }
            }
        }
    }*/
}
