using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
using System.Windows.Forms;

namespace toslfm
{
    class TreeDirCont
    {
        //
        //  A class for working with an element on a form (Tree view directory)
        //

        protected TreeView treeView;
        protected string selDir="";

        public TreeDirCont()
        {
        }

        public TreeDirCont(TreeView _treeView)
        {
            treeView = _treeView;           
            InitMyComp();
        }

        public string SelectedDir
        {
            get
            {
                try
                {
                    string nodePath = (treeView.SelectedNode== null) ? "" : treeView.SelectedNode.FullPath;
                    if (nodePath.StartsWith("My Computer\\My Documents") == true)
                    {
                        nodePath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + nodePath.Substring(24);
                    }
                    else
                    {
                        if (nodePath == "My Computer" || nodePath=="")
                        {
                            nodePath = "";
                        }
                        else
                        {
                            nodePath = nodePath.Substring(12);
                        }
                    }
                    nodePath = nodePath.Replace("\\\\", "\\");
                    return (nodePath);
                }
                catch
                {
                    return ("");
                }
            }
            set
            {
                // to be implemented
            }
        }
        //----------------------------------------------------------------------
        public bool Checked
        {
            get
            {
                return (Convert.ToBoolean(treeView.SelectedNode.Checked));
            }
        }
        //----------------------------------------------------------------------
        public void InitMyComp()
        {
            treeView.Nodes.Clear();
            
            var newParent = new TreeNode("My Computer", 4, 4);
            treeView.Nodes.Add(newParent);
            TreeNode parent = treeView.Nodes[0];
            
            DriveInfo[] drivesArray = DriveInfo.GetDrives();

            treeView.BeginUpdate();
            

            foreach (DriveInfo s in drivesArray)
            {
                TreeNode drive;
                switch (s.DriveType)
                {
                    case DriveType.CDRom:
                        drive = new TreeNode(s.Name, 7, 7);
                        break;
                    case DriveType.Fixed:
                        drive = new TreeNode(s.Name, 3, 3);
                        break;
                    case DriveType.Network:
                        drive = new TreeNode(s.Name, 6, 6);
                        break;
                    case DriveType.Removable:
                        drive = new TreeNode(s.Name, 5, 5);
                        break;
                    default:
                        drive = new TreeNode(s.Name, 3, 3);
                        break;
                }
                
                parent.Nodes.Add(drive);

                GetDirs(drive);
            }
            newParent = new TreeNode(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), 2, 2);
            parent.Nodes.Add(newParent);
            newParent.Text = "My Documents";
            GetDirs(newParent);

            treeView.EndUpdate();

        }
        //----------------------------------------------------------------------
        public void PopulateTreeView(string directoryValue, TreeNode parentNode)
        {
            string[] directoryArray = Directory.GetDirectories(directoryValue);

            try
            {
                if (directoryArray.Length != 0)
                {
                    foreach (string directory in directoryArray)
                    {
                        var myNode = new TreeNode(directory);

                        // add current directory node to parent node
                        parentNode.Nodes.Add(myNode);
                    }

                }
            }
            catch (UnauthorizedAccessException)
            {
                parentNode.Nodes.Add("Access denied");
            }
        }
        //----------------------------------------------------------------------
        public void GetDirs(TreeNode node)
        {
            DirectoryInfo[] diArray;

            node.Nodes.Clear();
            string fullPath="";
            fullPath = node.FullPath;
            if (fullPath.StartsWith("My Computer\\My Documents") == true)
            {
                fullPath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + fullPath.Substring(24);
            }
            else
            {
                fullPath = fullPath.Substring(12);
            }

            var di = new DirectoryInfo(fullPath);

            try
            {
                diArray = di.GetDirectories();
            }
            catch
            {
                return;
            }

            foreach (DirectoryInfo dirinfo in diArray)
            {
                var dir = new TreeNode(dirinfo.Name, 2, 2);
                node.Nodes.Add(dir);
            }
        }
        //----------------------------------------------------------------------
        public string Name()
        {
            return ("TreeView Directory container");
        }
        //----------------------------------------------------------------------
        public void ExpandPath(string lastPath)
        {
            int i = 0;
            int flag = 0;
            TreeNode tempTR = null;
            TreeNode tekTR = null;
            string dir = ExtractPath(lastPath,i);
            foreach (TreeNode tr in treeView.Nodes)
            {
                if (tr.Text == "My Computer")
                {
                    tr.Expand();
                    tekTR = tr;
                    do
                    {
                        foreach (TreeNode tr1 in tekTR.Nodes)
                        {
                            if (tr1.Text == dir)
                            {
                                GetDirs(tr1);
                                tr1.Expand();
                                treeView.SelectedNode = tr1;
                                i++;
                                dir = ExtractPath(lastPath, i);
                                flag = 1;
                                tempTR = tr1;
                            }
                        }
                        tekTR = tempTR;
                        if (flag != 1)
                        {
                            dir = "";
                            flag = 0;
                        }
                    } while (dir != "");
                }
            }
        }
        //------------------------------------------------------------
        private string ExtractPath(string path, int numb)
        {
            int tekPos = 0;
            int sledPos = 0;
            string dir = "";

            for (int i = -1; i<numb; i++ )
            {
                sledPos = path.IndexOf("\\", tekPos);
                if (i == numb - 1)
                {
                    if (sledPos != -1)
                    {
                        dir = path.Substring(tekPos, sledPos - tekPos + 1);
                    }
                    else
                    {
                        dir = path.Substring(tekPos);
                        break;
                    }
                }
                if (sledPos == -1)
                {
                    dir = "";
                    break;
                }
                tekPos = sledPos+1;
            }
            if (dir.EndsWith(":\\") != true)
            {
                if (dir.EndsWith("\\")==true)
                {
                dir = dir.Substring(0, dir.Length - 1);
                }
            }
            return (dir);
        }
    }
}
