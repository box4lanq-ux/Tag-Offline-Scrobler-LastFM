using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace toslfm.Settings
{
    public class SettingsFrame
    {
        //
        //  класс записи строки настройки
        //

        public SettingsFrame()
        {
        }

        public SettingsFrame(string _name, string _value)
        {
            aName = _name;
            aValue = _value;
        }

        private string aName="";
        private string aValue="";
         
        public string Name
        {
            set
            {
                aName = value;
            }
            get
            {
                return (aName);
            }
        }

        public string Value
        {
            set
            {
                aValue = value;
            }
            get
            {
                return (aValue);
            }
        }

    }
}
