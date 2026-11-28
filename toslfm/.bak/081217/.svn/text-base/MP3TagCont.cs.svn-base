using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
using Id3Lib;

namespace toslfm
{
    class MP3TagCont
    {
        protected string fullPath;
        protected string fileName;
        protected string artist;
        protected string song;
        protected string album;
        protected string year;
        protected string comment;
        protected string genre;
        protected string trackNr;
        protected string extension;

        private Encoding dos = Encoding.GetEncoding(1252);
        private Encoding win = Encoding.GetEncoding(1251); 


        public MP3TagCont()
        {
            fullPath = "";
            fileName = "";
            artist = "";
            song = "";
            album = "";
            year = "";
            comment = "";
            genre = "";
            trackNr = "";
            extension = "";
        }

        public MP3TagCont(string fileMP3)
        {
            FrameModel fm = readID3Tag(fileMP3);
            if (fm != null)
            {
                foreach (FrameBase frameBase in fm.Frames)
                {
                    switch (frameBase.Tag)
                    {
                        case "TIT2":
                            {
                                song = frameBase.ToString();
                                song = win.GetString(dos.GetBytes(song));
                                break;
                            }
                        case "TPE1":
                            {
                                artist = frameBase.ToString();
                                artist = win.GetString(dos.GetBytes(artist));
                                break;
                            }
                        case "TALB":
                            {
                                album = frameBase.ToString();
                                album = win.GetString(dos.GetBytes(album));
                                break;
                            }
                        case "TYER":
                            {
                                year = frameBase.ToString();
                                break;
                            }
                        /*case "TCOM":
                            {
                                this._textBoxComposer.Text = frameBase.ToString();
                                this._textBoxComposer.Tag = frameBase;
                                break;
                            }*/
                        case "TCON":
                            {
                                genre = frameBase.ToString();
                                break;
                            }
                        case "TRCK":
                            {
                                trackNr = frameBase.ToString();
                                break;
                            }
                        /*case "USLT":
                            {
                                FrameFullText lcFrame = (FrameFullText)(frameBase);
                                this._textBoxLyrics.Text = lcFrame.Text;
                                //TODO: add --> lcFrame.Language;
                                this._textBoxLyrics.Tag = frameBase;
                                break;
                            }*/
                        case "COMM":
                            {
                                FrameFullText lcFrame = (FrameFullText)(frameBase);
                                comment = lcFrame.Text;
                                //TODO: add --> lcFrame.Language;
                                //this._textBoxComments.Tag = frameBase;
                                break;
                            }
                        /*case "APIC":
                            {
                                FramePicture picFrame = (FramePicture)frameBase;
                                if (picFrame.PictureData != null)
                                {
                                    Stream stream = new MemoryStream(picFrame.PictureData, false);
                                    this._artPictureBox.Image = Image.FromStream(stream);
                                    this._artPictureBox.Tag = frameBase;
                                }
                                break;
                            }*/
                    }
                }
                fullPath = fileMP3;

                int y = 0;
                y = fullPath.LastIndexOf("\\");
                fileName = fullPath.Substring(y + 1);
                y = fileName.LastIndexOf(".");
                fileName = fileName.Substring(0, y);

                y = fullPath.LastIndexOf(".");
                extension = fullPath.Substring(y + 1);
            }
        }
        //----------------------------------------------------------------------
        public string Song
        {
            get { return (song); }
        }
        //----------------------------------------------------------------------
        public string Artist
        {
            get { return (artist); }
        }
        //----------------------------------------------------------------------
        public string Album
        {
            get { return (album); }
        }
        //----------------------------------------------------------------------
        public string Comment
        {
            get { return (comment); }
        }
        //----------------------------------------------------------------------
        public string FullPath
        {
            get { return (fullPath); }
        }
        //----------------------------------------------------------------------
        public string Genre
        {
            get { return (genre); }
        }
        //----------------------------------------------------------------------
        public string TrackNr
        {
            get { return (trackNr); }
        }
        //----------------------------------------------------------------------
        public string Year
        {
            get { return (year); }
        }
        //----------------------------------------------------------------------
        public string FileName
        {
            get
            {
                return (fileName);
            }
        }
        //----------------------------------------------------------------------
        public string Extension
        {
            get { return (extension); }
        }
        //----------------------------------------------------------------------

        protected virtual FrameModel readID3Tag(string file)
        {   // анализ файла на id3tag
            // надо: добавить перекодировку на русский, там где не unicode
            FileStream stream = File.Open(file, FileMode.Open, FileAccess.Read, FileShare.Read);
			FrameModel tagModel = null;
			try
			{
                tagModel = FrameManager.Deserialize(stream);
			}
			catch(Exception)
			{
				try
				{
					ID3v1 id3v1 = new ID3v1();
					id3v1.Deserialize(stream);
					tagModel = id3v1.TagModel;
				}
				catch
                {
                    return (null);
                }
			}
			finally
			{
				stream.Close();
			}
            return (tagModel);
        }
    }
}
