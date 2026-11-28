using System;
using System.Collections.Generic;
//using System.Linq;
using System.Text;
using System.Xml;  // 081210 AZ
using System.Xml.Schema; // 081210 AZ
using System.Media;
using System.IO;
using System.Windows.Forms;

namespace toslfm
{
    class LastFMXML
    {
        private startForm mainForm;

        public LastFMXML()
        {
        }

        public LastFMXML(startForm _form)
        {
            mainForm = _form;
        }


        /// Export to XML. Main function. Create xml file.
        /// 081210 AZ: create function
        public void Export2XML(string[] filePath, string patchXML, string tStart)
        {
            int songDuration, totSec;
            Int32 songTimeStamp;

            //bool lAppend;
            //lAppend = true;
            
            if (mainForm.NewFile && File.Exists(patchXML)) File.Delete(patchXML);

            if (!File.Exists(patchXML))  // | !lAppend)
            {
                XmlTextWriter newXML = new XmlTextWriter(patchXML, System.Text.Encoding.UTF8);
                newXML.WriteStartDocument();
                newXML.WriteStartElement("submissions version=\"1.2\" product=\"Audioscrobbler\"");
                newXML.WriteEndElement();
                newXML.Close();
            }


            XmlDocument fXML = new XmlDocument();
            fXML.Load(patchXML);
            //XmlElement subRoot = fXML.CreateElement("item");

            songTimeStamp = SongTimeStampCalc(tStart);  //, 0, 0);  //start date
            totSec = 0;  //total duration
            foreach (string fileP in filePath)
            {
                if (fileP != "" || fileP != null)
                {

                    MP3TagCont mp3 = new MP3TagCont(fileP);

                    //calculate duration. 192 - constant for bitrate :( 
                    // потом получать из файла. 
                    songDuration = SongDurationCalc(fileP, 192);
                    totSec += songDuration;
                    //calculate timestamp
                    songTimeStamp += songDuration;

                   // 1 element, track 1
                    XmlElement subRoot = fXML.CreateElement("item");
                    //Artist
                    Export2XML_WriteBody(fXML, @"artist", mp3.Artist, subRoot);
                    Export2XML_WriteBody(fXML, @"album", mp3.Album, subRoot);
                    Export2XML_WriteBody(fXML, @"track", mp3.Song, subRoot);
                    Export2XML_WriteBody(fXML, @"duration", Convert.ToString(songDuration), subRoot); //!
                    Export2XML_WriteBody(fXML, @"timestamp", Convert.ToString(songTimeStamp), subRoot); //!
                    Export2XML_WriteBody(fXML, @"playcount", "0", subRoot);
                    Export2XML_WriteBody(fXML, @"filename", @"", subRoot);
                    Export2XML_WriteBody(fXML, @"uniqueID", @"", subRoot);
                    Export2XML_WriteBody(fXML, @"source", "1", subRoot);
                    Export2XML_WriteBody(fXML, @"authorisationKey", "", subRoot);
                    Export2XML_WriteBody(fXML, @"userActionFlags", "8", subRoot);
                    Export2XML_WriteBody(fXML, @"path", mp3.FullPath, subRoot);
                    Export2XML_WriteBody(fXML, @"fpId", "", subRoot);
                    Export2XML_WriteBody(fXML, @"mbId", "", subRoot);
                    Export2XML_WriteBody(fXML, @"playerId", "wa2", subRoot);
                    Export2XML_WriteBody(fXML, @"mediaDeviceId", "", subRoot);

                    /*
                    XmlElement appE1 = fXML.CreateElement("artist");
                    XmlText appT1 = fXML.CreateTextNode(mp31.Artist);
                    appE1.AppendChild(appT1);
                    subRoot.AppendChild(appE1);
                    fXML.DocumentElement.AppendChild(subRoot);
                     */ 
                }
            }
            fXML.Save(patchXML);
            
            // Change to last track timestamp
            DateTime newD;
            newD = Convert.ToDateTime(mainForm.TxtBoxStartFrom);
            
            mainForm.TxtBoxStartFrom = Convert.ToString(newD.AddSeconds(totSec+300));
        }

        /*  old version
         * /// Export to XML. Main function. Create xml file.
        /// 081210 AZ: create function
        public void Export2XML(string[] filePath, string patchXML, string tStart)
        {
            int songDuration;
            Int32 songTimeStamp;

            // потом lAppend заполнять из формы
            bool lAppend;
            lAppend = true;

            if (!File.Exists(patchXML)) lAppend=false;

            if (lAppend)
            {

                XmlDocument fXML = new XmlDocument();
                fXML.Load(patchXML);
                XmlElement subRoot = fXML.CreateElement("item");

                // ... track 1
                MP3TagCont mp31 = new MP3TagCont(filePath[1]);

                // 1 element, track 1
                //Artist
                XmlElement appE1 = fXML.CreateElement("artist");
                XmlText appT1 = fXML.CreateTextNode(mp31.Artist);
                appE1.AppendChild(appT1);
                subRoot.AppendChild(appE1);
                fXML.DocumentElement.AppendChild(subRoot);

                // ... others elements

                fXML.Save(patchXML);
            }
            else
            {
                //Create XML file
                XmlTextWriter fXML = new XmlTextWriter(patchXML, System.Text.Encoding.UTF8);

                fXML.Formatting = Formatting.Indented;
                fXML.WriteStartDocument();
                fXML.WriteStartElement("submissions version=\"1.2\" product=\"Audioscrobbler\""); //1

                songTimeStamp = SongTimeStampCalc(tStart);  //, 0, 0);  //start date
                foreach (string fileP in filePath)
                {
                    if (fileP != "" || fileP != null)
                    {

                        MP3TagCont mp31 = new MP3TagCont(fileP);

                        //calculate duration. 192 - constant for bitrate :( 
                        // потом получать из файла. 
                        songDuration = SongDurationCalc(fileP, 256);

                        //calculate timestamp
                        songTimeStamp += songDuration;

                        //track 01
                        fXML.WriteStartElement("item");
                        Export2XML_WriteBody(fXML, @"artist", mp31.Artist);
                        Export2XML_WriteBody(fXML, @"album", mp31.Album);
                        Export2XML_WriteBody(fXML, @"track", mp31.Song);
                        Export2XML_WriteBody(fXML, @"duration", Convert.ToString(songDuration)); //!
                        Export2XML_WriteBody(fXML, @"timestamp", Convert.ToString(songTimeStamp)); //!
                        Export2XML_WriteBody(fXML, @"playcount", "0");
                        Export2XML_WriteBody(fXML, @"filename", @"");
                        Export2XML_WriteBody(fXML, @"uniqueID", @"");
                        Export2XML_WriteBody(fXML, @"source", "1");
                        Export2XML_WriteBody(fXML, @"authorisationKey", "");
                        Export2XML_WriteBody(fXML, @"userActionFlags", "8");
                        Export2XML_WriteBody(fXML, @"path", mp31.FullPath);
                        Export2XML_WriteBody(fXML, @"fpId", "");
                        Export2XML_WriteBody(fXML, @"mbId", "");
                        Export2XML_WriteBody(fXML, @"playerId", "wa2");
                        Export2XML_WriteBody(fXML, @"mediaDeviceId", "");
                        fXML.WriteEndElement(); //item
                    }
                }
                
                fXML.WriteEndDocument();
                //fXML.Flush();
                fXML.Close();
            }
            // txtE.Text = "test";
            mainForm.TxtE = "test";
        }
         
         */
        /// Export to XML. Write mp3 tags
        /// 081210 AZ: create function
        private void Export2XML_WriteBody(XmlDocument x, string element, string value, XmlElement subRoot)
        {
            //Export2XML_WriteBody(fXML, @"artist", mp3.Artist, subRoot);
            XmlElement appE1 = x.CreateElement(element);
            XmlText appT1 = x.CreateTextNode(value);
            appE1.AppendChild(appT1);
            subRoot.AppendChild(appE1);
            x.DocumentElement.AppendChild(subRoot);
        }

        /* old version
        private void Export2XML_WriteBody(XmlTextWriter x, string element, string value)
        {
            x.WriteStartElement(element);
            x.WriteString(value);
            x.WriteEndElement();
        }
         */
        /// Songs Duration Calculation
        /// 081210 AZ
        private int SongDurationCalc(string filePath, int bitrate)
        {
            //Duration = File Size / Bitrate * 8
            int sec;
            FileInfo f = new FileInfo(filePath);
            sec = Convert.ToInt32(f.Length/bitrate/1000*8);  // / 1000000);
            
            /*
            string s;
            s = "L " + Convert.ToString(f.Length) +
              "\n\r" + "b: " + Convert.ToString(bitrate) +
              "\n\r" + "result: " + Convert.ToString(sec);
            MessageBox.Show(s);
            */
            return sec;
        }

        /// Songs TimeStamp Calculation
        /// 081012 AZ
        private Int32 SongTimeStampCalc(string sDate) 
        //, Int32 prevStamp, int duration)
        {
            // неизвестен оригинальный алгоритм получения значения, 
            // поэтому опираемся на известное.
            /* 081212
            Int32 eStamp = 1228891489; //10.12.2008 08:44
            DateTime eDate = Convert.ToDateTime("10.12.2008 08:44");
            //Int32 calcStamp;
            
            //start track (timestamp for startDate)
            //if (sDate != "")
            //{
                DateTime calcDate;
                calcDate = Convert.ToDateTime(sDate);
                TimeSpan tSpan = new TimeSpan(calcDate.Ticks - eDate.Ticks); 
                return eStamp + tSpan.Seconds;

            //}
            
            //return 0;
             */
            Int32 eStamp = 1228891489; //10.12.2008 08:44 (sec)
            DateTime eDate = Convert.ToDateTime("10.12.2008 08:44");

            DateTime calcDate;
            calcDate = Convert.ToDateTime(sDate);
            TimeSpan tSpan = new TimeSpan(calcDate.Ticks - eDate.Ticks);

            long calcStamp;
            calcStamp = eStamp + tSpan.Days * 24 * 60 * 60 + tSpan.Hours * 60 * 60 + tSpan.Minutes * 60 + tSpan.Seconds;

            
            return (int)calcStamp;
        }
               
    }
}
