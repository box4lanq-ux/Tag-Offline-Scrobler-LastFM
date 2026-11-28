using System;
using System.Collections.Generic; 
using System.Linq;
using System.Text;
using System.IO;
using System.Xml;
using System.Windows.Forms;
using toslfm.Settings;
using System.Data;


namespace toslfm
{
    class SettingsFile
    {
        
        private startForm mainForm;
        
        public SettingsFile()
        {   
        }

        public SettingsFile(startForm _form)
        {
            mainForm = _form;
        }
        
        // Write last changes
        public void WriteValues(string fPath, SettingsFrameList sfl)
        {
            try
            {
                //create a file
                if (File.Exists(fPath)) File.Delete(fPath);
                if (!File.Exists(fPath))
                {

                    var fNew = new XmlTextWriter(fPath, null);
                    fNew.WriteStartDocument();
                    fNew.WriteStartElement("settings product=\" Tag Offline Scrobbler for Last.fm\"");
                    fNew.WriteEndElement();
                    fNew.WriteEndDocument();
                    fNew.Close();
                };

                //Write lines
                var fs = new XmlDocument();
                fs.Load(fPath);

                foreach(SettingsFrame sf in sfl.GetSettingList())
                {
                    XmlElement subRoot = fs.CreateElement("elements");
                    WriteBody(fs, sf.Name, sf.Value, subRoot);
                }
                fs.Save(fPath);
            }
            catch(Exception e)
            {
                MessageBox.Show("Read/Write Error \n" + fPath + ". " + e.Message);
            }

        }

        private void WriteBody(XmlDocument x, string element, string value, XmlElement subRoot)
        {
            if (element==null) return;

            XmlElement appE1 = x.CreateElement(element);
            XmlText appT1 = x.CreateTextNode(value.Trim());
            appE1.AppendChild(appT1);
            subRoot.AppendChild(appE1);
            x.DocumentElement.AppendChild(subRoot);
        }

        public SettingsFrameList ReadSettings(string rPath)
        {
            
            var sfl = new SettingsFrameList();
            try
            {
                if (!File.Exists(rPath)) return sfl;
                var sReader = new XmlTextReader(rPath);
                while(sReader.Read())
                {
                    var sf = new SettingsFrame();
                    if (sReader.NodeType == XmlNodeType.Element)
                    {
                        if (sReader.Name != "settings" && sReader.Name != "" && sReader.Name!="elements")
                        {
                            sf.Name = sReader.Name;
                            sReader.Read();
                            if (sReader.NodeType == XmlNodeType.Text)
                            {
                                sf.Value = sReader.Value;
                            }
                            sfl.Add(sf);
                        }
                    }
                    
                }
            }
            catch { MessageBox.Show("Read error /n" + rPath, mainForm.ProjName); }

            return sfl;

        }

            

    }
}
