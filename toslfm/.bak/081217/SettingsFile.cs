using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
using System.Xml;
using System.Windows.Forms;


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
        public void WriteValues(string fPath, string[] aN, string[] aV)
        {
            //create a file
            if (File.Exists(fPath)) File.Delete(fPath);  
            if (!File.Exists(fPath))
            {
                XmlTextWriter fNew = new XmlTextWriter(fPath, null);
                fNew.WriteStartDocument();
                fNew.WriteStartElement("settings product=\" Tag Offline Scrobbler for Last.fm\"");
                fNew.WriteEndElement();
                fNew.WriteEndDocument();
                fNew.Close();
            } ; 

            //Write lines
            XmlDocument fs = new XmlDocument();
            fs.Load(fPath);

            for (int i=0; i<aN.Length-1; ++i)
            {
                XmlElement subRoot = fs.CreateElement("elements");
                WriteBody(fs, aN[i], aV[i], subRoot);
            }
            fs.Save(fPath);

        }

        private void WriteBody(XmlDocument x, string element, string value, XmlElement subRoot)
        {
            if (element==null) return;

            XmlElement appE1 = x.CreateElement(element);
            XmlText appT1 = x.CreateTextNode(value);
            appE1.AppendChild(appT1);
            subRoot.AppendChild(appE1);
            x.DocumentElement.AppendChild(subRoot);
        }

        public string[] ReadSettings(string rPath, string[] item)
        {
            string[] valXML=new string[item.Length];

            if (!File.Exists(rPath)) return valXML;

            XmlTextReader sReader = new XmlTextReader(rPath);
            //sReader.Read();

            int n;
            string currName;
            while (true)
            {
                n = 99;
                sReader.MoveToElement();

                if (sReader.Name != "" && sReader.Name!="elements")
                {
                    // определение того, что стоим на нужном елементе и поиск в массиве
                    for (int i = 0; i < item.Length - 1; ++i)
                    {
                        if (sReader.Name == item[i])
                        {
                            //valXML[i] = sReader.Value; // sReader.Name;
                            n = i;
                            break;
                        }
                        if (item[i] == null) break;
                    }

                    if (n != 99)
                    {
                       sReader.Read();
                       valXML[n] = sReader.Value;
                        // листаю до следующего имени
                        currName=sReader.Name;
                        while (true) 
                        {
                            if (!sReader.Read()) break;
                            if (currName != sReader.Name) break;
                        }
                        
                        n = 99;
                    };
                }
                if (!sReader.Read()) break;
            }
            sReader.Close();
            
            return valXML;

        }

            

    }
}
