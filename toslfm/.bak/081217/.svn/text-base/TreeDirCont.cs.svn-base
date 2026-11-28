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
                string nodePath = treeView.SelectedNode.FullPath;
                if (nodePath.StartsWith("My Computer\\My Documents") == true)
                {
                    nodePath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + nodePath.Substring(24);
                }
                else
                {
                    if (nodePath=="My Computer")
                    {
                        nodePath="";
                    }
                    else
                    {
                        nodePath = nodePath.Substring(12);
                    }
                }
                nodePath = nodePath.Replace("\\\\", "\\");
                return (nodePath);
            }
        }
        //----------------------------------------------------------------------
        public void InitMyComp()
        {
            treeView.Nodes.Clear();
            //treeView.Nodes.Add("My Computer");
            TreeNode newParent = new TreeNode("My Computer", 4, 4);
            treeView.Nodes.Add(newParent);
            TreeNode parent = treeView.Nodes[0];
            

            string[] drivesArray = Directory.GetLogicalDrives();

            treeView.BeginUpdate();
            

            foreach (string s in drivesArray)
            {
                TreeNode drive = new TreeNode(s, 3,3);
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
                        TreeNode myNode = new TreeNode(directory);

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

            DirectoryInfo di = new DirectoryInfo(fullPath);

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
                TreeNode dir = new TreeNode(dirinfo.Name, 2, 2);
                node.Nodes.Add(dir);
            }
        }
        //----------------------------------------------------------------------
        public string Name()
        {
            return ("TreeView Directory container");
        }
    }
}
