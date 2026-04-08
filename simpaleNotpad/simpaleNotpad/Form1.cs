using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TrayNotify;

namespace simpaleNotpad
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        float zoomSize = 12f; // default font size

        private void saveFileDialog1_FileOk(object sender, CancelEventArgs e)
        {

        }

        private void saveAllsdzrfesdfredsdfghngfawfsdflkjuhgtfdrasZxToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {
        
        }

        private void newToolStripMenuItem_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
        }

        private void openToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenFileDialog open = new OpenFileDialog();

            if (open.ShowDialog() == DialogResult.OK)
            {
                textBox1.Text = System.IO.File.ReadAllText(open.FileName);
            }
        }

        private void saveToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveFileDialog save = new SaveFileDialog();

            if (save.ShowDialog() == DialogResult.OK)
            {
                System.IO.File.WriteAllText(save.FileName, textBox1.Text);
            }
        }

        private void axitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void pastToolStripMenuItem_Click(object sender, EventArgs e)
        {
            textBox1.Cut();
        }

        private void selectallToolStripMenuItem_Click(object sender, EventArgs e)
        {
            textBox1.Copy();
        }

        private void pastToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            textBox1.Paste();
        }

        private void saveAsToolStripMenuItem_Click(object sender, EventArgs e)
       
        {
            SaveFileDialog save = new SaveFileDialog();
            save.Filter = "Text Files (*.txt)|*.txt";

            if (save.ShowDialog() == DialogResult.OK)
            {
                System.IO.File.WriteAllText(save.FileName, textBox1.Text);
            }
        }

        private void fontToolStripMenuItem_Click(object sender, EventArgs e)
        
        {
            if (fontDialog1.ShowDialog() == DialogResult.OK)
            {
                textBox1.Font = fontDialog1.Font;
            }
        
        }

        private void textColorToolStripMenuItem_Click(object sender, EventArgs e)
        
        {
            if (colorDialog1.ShowDialog() == DialogResult.OK)
            {
                textBox1.ForeColor = colorDialog1.Color;
            }
        }

        private void copyToolStripMenuItem_Click(object sender, EventArgs e)
        
        {
            if (textBox1.CanUndo)
            {
                textBox1.Undo();
            }
        }
      
        private void selectAllToolStripMenuItem1_Click(object sender, EventArgs e)
      
        {
            textBox1.SelectAll();
        }

        private void aboutToolStripMenuItem_Click(object sender, EventArgs e)
            
        {
            MessageBox.Show("Simple Notepad App\nCreated in C# Windows Forms\nBy You 👍",
                            "About",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
        
        }

        private void bacgrToolStripMenuItem_Click(object sender, EventArgs e)
        
        {
            if (colorDialog1.ShowDialog() == DialogResult.OK)
            {
                textBox1.BackColor = colorDialog1.Color;
            }
        }

        private void statusBarToolStripMenuItem_Click(object sender, EventArgs e)
        
        {
            statusStrip1.Visible = !statusStrip1.Visible;
            statusBarToolStripMenuItem.Checked = statusStrip1.Visible;
        }

        private void wordWrapToolStripMenuItem_Click(object sender, EventArgs e)
        
        {
            statusStrip1.Visible = !statusStrip1.Visible;
            statusBarToolStripMenuItem.Checked = statusStrip1.Visible;
        }

        private void zoomToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void zoomInToolStripMenuItem_Click(object sender, EventArgs e)

        {
            zoomSize += 2;
            textBox1.Font = new Font(textBox1.Font.FontFamily, zoomSize);
        }

        private void zoomOutToolStripMenuItem_Click(object sender, EventArgs e)
       
        {
            if (zoomSize > 6)
            {
                zoomSize -= 2;
                textBox1.Font = new Font(textBox1.Font.FontFamily, zoomSize);
            }
        }

        private void resetZoomToolStripMenuItem_Click(object sender, EventArgs e)
       
        {
            zoomSize = 12f;
            textBox1.Font = new Font(textBox1.Font.FontFamily, zoomSize);
        }

        private void printToolStripMenuItem_Click(object sender, EventArgs e)
        
        {
            PrintDialog printDialog = new PrintDialog();
            printDialog.Document = printDocument1;

            if (printDialog.ShowDialog() == DialogResult.OK)
            {
                printDocument1.Print();
            }
        
    }

        private void closeTabToolStripMenuItem_Click(object sender, EventArgs e)
        
        {

        }

        private void closeTabToolStripMenuItem_Click_1(object sender, EventArgs e)
       
        {
           
        }

        private void closeWindowToolStripMenuItem_Click(object sender, EventArgs e)
        
        {
            if (MessageBox.Show("Do you want to close Notepad?",
                                "Close Window",
                                MessageBoxButtons.YesNo,
                                MessageBoxIcon.Question) == DialogResult.Yes)
            {
                this.Close(); // Xiraya Form1 (Notepad oo dhan)
            }
        
    }

        private void toolStrip2_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }
    }
    
    
    
}
