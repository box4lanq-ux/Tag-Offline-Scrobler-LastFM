using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
using System.Windows.Forms;
using Id3Lib;
using Mp3Lib;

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
        protected double _lenght=0;
        private int encodNonUni = 0;

        private Encoding dos = Encoding.GetEncoding(1252);
        private Encoding win;

        public MP3TagCont(string _nonUni)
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

        public MP3TagCont(string fileMp3Path, string _nonUni)
        {
            // protection against empty fields (non-Unicode language)
            try
            {
                encodNonUni = int.Parse(_nonUni.Substring(_nonUni.Length - 4, 4));
            }
            catch
            {
                encodNonUni = 1252;
            }
            //  for transcoding from ASCII to UNICODE
            win = Encoding.GetEncoding(encodNonUni);

            Mp3File mp3file = null;
            TagHandler th = null;
            try
            {
                mp3file = new Mp3File(fileMp3Path);
                th = new TagHandler(mp3file.TagModel);
            }
            catch(Exception e)
            {
                MessageBox.Show("Error with file " + fileMp3Path + ".\n" + e.Message);
            }
            

            if (th != null)
            {
                
                song = th.Song;
                artist = th.Artist;
                album = th.Album;
                year = th.Year;
                comment = th.Comment;
                trackNr = th.Track;
                _lenght = mp3file.Audio.Duration;
                              
                fullPath = fileMp3Path;

                int y = fullPath.LastIndexOf("\\");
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
        public double Lenght
        {
            get
            { return _lenght; }
        }


        protected virtual FrameModel readID3Tag(string file)
        {   // analyzing a file for ID3 tags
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
