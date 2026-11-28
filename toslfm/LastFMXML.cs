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
        public void Export2XML(string[] filePath, string patchXML, string tStart, string encod)
        {
            int songDuration, totSec;
            Int32 songTimeStamp;

            if (mainForm.NewFile && File.Exists(patchXML)) File.Delete(patchXML);

            if (!File.Exists(patchXML)) 
            {
                var newXML = new XmlTextWriter(patchXML, System.Text.Encoding.UTF8);
                newXML.WriteStartDocument();
                newXML.WriteStartElement("submissions version=\"1.2\" product=\"Audioscrobbler\"");
                newXML.WriteEndElement();
                newXML.Close();
            }

            var fXML = new XmlDocument();
            fXML.Load(patchXML);
            
            songTimeStamp = SongTimeStampCalc(tStart);  //start date
            totSec = 0;  //total duration
            int idx=0;
            foreach (string fileP in filePath)
            {
                if (fileP != "" || fileP != null)
                {
                    mainForm.ProgressBarUpdate(++idx, filePath.Length, 0); 

                    var mp3 = new MP3TagCont(fileP, encod);

                    //calculate duration. 192 - constant for bitrate :( 
                    // TODO: then retrieve from a file. 
                    if (!string.IsNullOrEmpty(mp3.Artist) && !string.IsNullOrEmpty(mp3.Song))
                    {
                        songDuration = Convert.ToInt16(mp3.Lenght);
                        if (songDuration == 0)   
                        {
                            songDuration = SongDurationCalc(fileP, 192);
                        }
                        totSec += songDuration;
                        //calculate timestamp
                        songTimeStamp += songDuration;

                        // 1 element, track 1
                        XmlElement subRoot = fXML.CreateElement("item");
                        //Artist  
                        Export2XML_WriteBody(fXML, @"artist", mp3.Artist, subRoot);
                        Export2XML_WriteBody(fXML, @"album", mp3.Album, subRoot);
                        Export2XML_WriteBody(fXML, @"track", mp3.Song, subRoot);
                        Export2XML_WriteBody(fXML, @"duration", Convert.ToString(songDuration), subRoot); 
                        Export2XML_WriteBody(fXML, @"timestamp", Convert.ToString(songTimeStamp), subRoot);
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
                    }

                }
            }
            fXML.Save(patchXML);
            
            // Change to last track timestamp
            DateTime newD;
            newD = Convert.ToDateTime(mainForm.TxtBoxStartFrom);
            
            mainForm.TxtBoxStartFrom = Convert.ToString(newD.AddSeconds(totSec+300));
        }

        /// Export to XML. Write mp3 tags
        private void Export2XML_WriteBody(XmlDocument x, string element, string value, XmlElement subRoot)
        {
            XmlElement appE1 = x.CreateElement(element);
            XmlText appT1 = x.CreateTextNode(value);
            appE1.AppendChild(appT1);
            subRoot.AppendChild(appE1);
            x.DocumentElement.AppendChild(subRoot);
        }

        /// Songs Duration Calculation        
        public int SongDurationCalc(string filePath, int bitrate)
        {
            var mp3 = new MP3TagCont(filePath, "");
            int sec;
            sec = Convert.ToInt32(mp3.Lenght);

            return sec;
        }

        /// Songs TimeStamp Calculation
        private Int32 SongTimeStampCalc(string sDate) 
     
        {
            // The original algorithm for obtaining the value is unknown,
            // so we rely on what is known.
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
